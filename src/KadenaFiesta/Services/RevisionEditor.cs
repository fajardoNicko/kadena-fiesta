using KadenaFiesta.Domain;
using KadenaFiesta.Structures;

namespace KadenaFiesta.Services;

public static class InsertWhere
{
    public const string Start = "start";
    public const string After = "after";
    public const string End = "end";
}

public sealed class RevisionWorkspace
{
    public required int UserId { get; init; }
    public required int TopicId { get; init; }
    public required SlideList Slides { get; set; }
    public int Selected { get; set; }
    public int? BasedOnPresentationId { get; set; }
    public string SourceLabel { get; set; } = "Original";
    public bool Dirty { get; set; }
    public PresentationInfo? LastSaved { get; set; }
    public SnapshotStack Undo { get; } = new(RevisionEditor.HistoryLimit);
    public SnapshotStack Redo { get; } = new(RevisionEditor.HistoryLimit);
    public object Sync { get; } = new();

    public EditSnapshot Snapshot() => new()
    {
        Slides = Slides.DeepCopy(),
        Selected = Selected,
        SourceLabel = SourceLabel,
        BasedOnPresentationId = BasedOnPresentationId,
    };

    public void Restore(EditSnapshot snapshot)
    {
        Slides = snapshot.Slides;
        Selected = snapshot.Slides.Count == 0 ? 0 : Math.Clamp(snapshot.Selected, 0, snapshot.Slides.Count - 1);
        SourceLabel = snapshot.SourceLabel;
        BasedOnPresentationId = snapshot.BasedOnPresentationId;
        Dirty = true;
    }
}

public sealed class WorkspaceStore
{
    private readonly Dictionary<string, RevisionWorkspace> _items = new();
    private readonly object _sync = new();

    private static string Key(int userId, int topicId) => $"{userId}:{topicId}";

    public RevisionWorkspace? Get(int userId, int topicId)
    {
        lock (_sync) return _items.TryGetValue(Key(userId, topicId), out var w) ? w : null;
    }

    public RevisionWorkspace Put(RevisionWorkspace workspace)
    {
        lock (_sync) _items[Key(workspace.UserId, workspace.TopicId)] = workspace;
        return workspace;
    }

    public bool Remove(int userId, int topicId)
    {
        lock (_sync) return _items.Remove(Key(userId, topicId));
    }
}

public sealed class RevisionEditor
{
    public const int HistoryLimit = 30;
    private readonly PresentationService _presentations;
    private readonly WorkspaceStore _store;

    public RevisionEditor(PresentationService presentations, WorkspaceStore store)
    {
        _presentations = presentations;
        _store = store;
    }

    public RevisionWorkspace? Get(Actor actor, int topicId) => _store.Get(actor.UserId, topicId);

    public RevisionWorkspace StartFromOriginal(Actor actor, int topicId)
    {
        var original = _presentations.GetOriginal(topicId)
            ?? throw new KadenaException("The admin has not created the original yet, so there is nothing to copy.");
        return _store.Put(new RevisionWorkspace
        {
            UserId = actor.UserId,
            TopicId = topicId,
            Slides = _presentations.CopyOriginal(topicId),
            BasedOnPresentationId = original.Info.Id,
            SourceLabel = "Original",
        });
    }

    public RevisionWorkspace OpenVersion(Actor actor, int topicId, int presentationId)
    {
        var deck = _presentations.LoadPresentation(presentationId);
        if (deck == null || deck.Info.TopicId != topicId || deck.Info.VersionType != VersionTypes.Revised)
            throw new KadenaException("That saved version could not be found for this topic.");
        if (deck.Info.SavedBy != actor.UserId && !actor.IsAdmin)
            throw new RoleException("You can only open your own revised versions.");
        return _store.Put(new RevisionWorkspace
        {
            UserId = actor.UserId,
            TopicId = topicId,
            Slides = deck.Slides.DeepCopy(),
            BasedOnPresentationId = deck.Info.Id,
            SourceLabel = deck.Info.Label,
        });
    }

    public void Discard(Actor actor, int topicId) => _store.Remove(actor.UserId, topicId);

    public int Add(Actor actor, int topicId, string where, int selected, Slide slide)
    {
        PresentationService.ValidateSlide(slide);
        return Mutate(actor, topicId, w =>
        {
            if (w.Slides.Count >= PresentationService.MaxSlides)
                throw new KadenaException($"A presentation can hold at most {PresentationService.MaxSlides} slides.");
            var anchor = w.Slides.NodeAt(selected);
            SlideNode node = where switch
            {
                InsertWhere.Start => w.Slides.AddFirst(slide),
                InsertWhere.After when anchor != null => w.Slides.InsertAfter(anchor, slide),
                _ => w.Slides.AddLast(slide),
            };
            return w.Slides.IndexOf(node);
        });
    }

    public int Edit(Actor actor, int topicId, int index, Slide slide)
    {
        PresentationService.ValidateSlide(slide);
        return Mutate(actor, topicId, w =>
        {
            var node = w.Slides.NodeAt(index) ?? throw new KadenaException("That slide no longer exists. Please pick it again from the chain.");
            w.Slides.Edit(node, slide);
            return index;
        });
    }

    public int Delete(Actor actor, int topicId, int index) => Mutate(actor, topicId, w =>
    {
        var node = w.Slides.NodeAt(index) ?? throw new KadenaException("That slide no longer exists. Please pick it again from the chain.");
        var neighbour = node.Next ?? node.Prev;
        w.Slides.Remove(node);
        return neighbour == null ? 0 : w.Slides.IndexOf(neighbour);
    });

    public int Move(Actor actor, int topicId, int index, bool left) => Mutate(actor, topicId, w =>
    {
        var node = w.Slides.NodeAt(index) ?? throw new KadenaException("That slide no longer exists. Please pick it again from the chain.");
        bool moved = left ? w.Slides.MoveLeft(node) : w.Slides.MoveRight(node);
        if (!moved) throw new KadenaException(left ? "That slide is already first in the chain." : "That slide is already last in the chain.");
        return w.Slides.IndexOf(node);
    });

    public int ResetToOriginal(Actor actor, int topicId) => Mutate(actor, topicId, w =>
    {
        var original = _presentations.GetOriginal(topicId)
            ?? throw new KadenaException("The admin has not created the original yet, so there is nothing to reset to.");
        w.Slides = _presentations.CopyOriginal(topicId);
        w.BasedOnPresentationId = original.Info.Id;
        w.SourceLabel = "Original";
        return 0;
    });

    public int UndoLast(Actor actor, int topicId)
    {
        var w = Require(actor, topicId);
        lock (w.Sync)
        {
            if (w.Undo.IsEmpty) throw new KadenaException("Nothing to undo yet.");
            w.Redo.Push(new EditSnapshot { Slides = w.Slides, Selected = w.Selected, SourceLabel = w.SourceLabel, BasedOnPresentationId = w.BasedOnPresentationId });
            w.Restore(w.Undo.Pop());
            return w.Selected;
        }
    }

    public int RedoLast(Actor actor, int topicId)
    {
        var w = Require(actor, topicId);
        lock (w.Sync)
        {
            if (w.Redo.IsEmpty) throw new KadenaException("Nothing to redo.");
            w.Undo.Push(new EditSnapshot { Slides = w.Slides, Selected = w.Selected, SourceLabel = w.SourceLabel, BasedOnPresentationId = w.BasedOnPresentationId });
            w.Restore(w.Redo.Pop());
            return w.Selected;
        }
    }

    public PresentationInfo Save(Actor actor, int topicId)
    {
        var w = Require(actor, topicId);
        lock (w.Sync)
        {
            var info = _presentations.SaveRevision(actor, topicId, w.Slides, w.BasedOnPresentationId);
            w.Dirty = false;
            w.LastSaved = info;
            w.BasedOnPresentationId = info.Id;
            w.SourceLabel = info.Label;
            return info;
        }
    }

    private RevisionWorkspace Require(Actor actor, int topicId) =>
        _store.Get(actor.UserId, topicId) ?? throw new KadenaException("Create a revised copy first, then you can edit it.");

    private int Mutate(Actor actor, int topicId, Func<RevisionWorkspace, int> change)
    {
        var w = Require(actor, topicId);
        lock (w.Sync)
        {
            var before = w.Snapshot();
            int selected = change(w);
            w.Undo.Push(before);
            w.Redo.Clear();
            w.Dirty = true;
            w.Selected = w.Slides.Count == 0 ? 0 : Math.Clamp(selected, 0, w.Slides.Count - 1);
            return w.Selected;
        }
    }
}
