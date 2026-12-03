using KadenaFiesta.Data;
using KadenaFiesta.Domain;
using KadenaFiesta.Structures;

namespace KadenaFiesta.Services;

public sealed partial class PresentationService
{
    public static void RequireAdmin(Actor? actor)
    {
        if (actor == null || !actor.IsAdmin)
            throw new RoleException("Only the admin can change the Original presentation. Make a revised copy instead.");
    }

    public Deck CreateOriginal(Actor actor, int topicId)
    {
        RequireAdmin(actor);
        var topic = FindTopic(topicId) ?? throw new KadenaException("That topic does not exist.");
        lock (_sync)
        {
            if (_originals.ContainsKey(topicId)) throw new KadenaException($"{topic.Name} already has an Original presentation.");
            var list = new SlideList();
            list.AddLast(new Slide { Layout = SlideLayouts.Title, Title = topic.Name, BodyText = $"{topic.Location} · {topic.DateText}" });
            var now = Stamp();
            using var conn = _db.Open();
            using var tx = conn.BeginTransaction();
            long id = KadenaDb.Scalar<long>(conn, tx,
                """
                INSERT INTO presentations (topic_id, version_type, version_no, title, saved_by, saved_at, based_on_presentation_id, source_note, created_at, updated_at)
                VALUES ($t, 'ORIGINAL', 1, $title, $u, $now, NULL, $note, $now, $now); SELECT last_insert_rowid();
                """,
                ("$t", topicId), ("$title", topic.Name), ("$u", actor.UserId), ("$now", now), ("$note", Seed.PendingVerification));
            SlideStore.Write(conn, tx, id, list, now);
            tx.Commit();
            var deck = new Deck { Info = QueryInfos(conn, null, "p.presentation_id = $id", ("$id", id)).Single(), Slides = list };
            _originals[topicId] = deck;
            return deck;
        }
    }

    public int AddOriginalSlide(Actor actor, int topicId, string where, int selected, Slide slide)
    {
        RequireAdmin(actor);
        ValidateSlide(slide);
        return MutateOriginal(actor, topicId, list =>
        {
            if (list.Count >= MaxSlides) throw new KadenaException($"A presentation can hold at most {MaxSlides} slides.");
            var anchor = list.NodeAt(selected);
            var node = where switch
            {
                InsertWhere.Start => list.AddFirst(slide),
                InsertWhere.After when anchor != null => list.InsertAfter(anchor, slide),
                _ => list.AddLast(slide),
            };
            return list.IndexOf(node);
        });
    }

    public int EditOriginalSlide(Actor actor, int topicId, int index, Slide slide)
    {
        RequireAdmin(actor);
        ValidateSlide(slide);
        return MutateOriginal(actor, topicId, list =>
        {
            list.Edit(list.NodeAt(index) ?? throw new KadenaException("That slide no longer exists."), slide);
            return index;
        });
    }

    public int DeleteOriginalSlide(Actor actor, int topicId, int index)
    {
        RequireAdmin(actor);
        return MutateOriginal(actor, topicId, list =>
        {
            var node = list.NodeAt(index) ?? throw new KadenaException("That slide no longer exists.");
            if (list.Count == 1) throw new KadenaException("The Original needs at least one slide. Edit this slide instead of deleting it.");
            var neighbour = node.Next ?? node.Prev!;
            list.Remove(node);
            return list.IndexOf(neighbour);
        });
    }

    public int MoveOriginalSlide(Actor actor, int topicId, int index, bool left)
    {
        RequireAdmin(actor);
        return MutateOriginal(actor, topicId, list =>
        {
            var node = list.NodeAt(index) ?? throw new KadenaException("That slide no longer exists.");
            if (!(left ? list.MoveLeft(node) : list.MoveRight(node)))
                throw new KadenaException(left ? "That slide is already first in the chain." : "That slide is already last in the chain.");
            return list.IndexOf(node);
        });
    }

    private int MutateOriginal(Actor actor, int topicId, Func<SlideList, int> change)
    {
        lock (_sync)
        {
            if (!_originals.TryGetValue(topicId, out var deck))
                throw new KadenaException("Create the Original presentation first.");
            var next = deck.Slides.DeepCopy();
            int selected = change(next);
            var problem = next.FindIntegrityProblem();
            if (problem != null) throw new InvalidOperationException("Slide chain is broken: " + problem);
            var now = Stamp();
            using var conn = _db.Open();
            using var tx = conn.BeginTransaction();
            KadenaDb.Exec(conn, tx, "UPDATE presentations SET saved_by = $u, saved_at = $now, updated_at = $now, title = $title, seed_version = NULL WHERE presentation_id = $id",
                ("$u", actor.UserId), ("$now", now), ("$title", next.Head?.Data.Title ?? deck.Info.Title), ("$id", deck.Info.Id));
            SlideStore.Write(conn, tx, deck.Info.Id, next, now);
            tx.Commit();
            _originals[topicId] = new Deck { Info = QueryInfos(conn, null, "p.presentation_id = $id", ("$id", deck.Info.Id)).Single(), Slides = next };
            return next.Count == 0 ? 0 : Math.Clamp(selected, 0, next.Count - 1);
        }
    }
}
