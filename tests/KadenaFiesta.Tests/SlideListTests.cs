using KadenaFiesta.Domain;
using KadenaFiesta.Structures;

namespace KadenaFiesta.Tests;

public static class ListAssert
{
    public static void Integrity(SlideList list)
    {
        if (list.Count == 0)
        {
            Assert.Null(list.Head);
            Assert.Null(list.Tail);
            return;
        }
        Assert.NotNull(list.Head);
        Assert.NotNull(list.Tail);
        Assert.Null(list.Head!.Prev);
        Assert.Null(list.Tail!.Next);
        int walked = 0;
        for (var node = list.Head; node != null; node = node.Next)
        {
            if (node.Next != null) Assert.Same(node, node.Next.Prev);
            else Assert.Same(list.Tail, node);
            walked++;
            Assert.True(walked <= list.Count, "forward walk longer than Count");
        }
        Assert.Equal(list.Count, walked);
        int back = 0;
        for (var node = list.Tail; node != null; node = node.Prev) back++;
        Assert.Equal(list.Count, back);
        Assert.Null(list.FindIntegrityProblem());
    }

    public static void Titles(SlideList list, params string[] expected)
    {
        Assert.Equal(expected, list.TraverseForward().Select(s => s.Title).ToArray());
        Assert.Equal(expected.Reverse().ToArray(), list.TraverseBackward().Select(s => s.Title).ToArray());
        Integrity(list);
    }
}

public sealed class SlideListTests
{
    private static Slide S(string title, string body = "") => new() { Title = title, BodyText = body };

    private static SlideList Build(params string[] titles)
    {
        var list = new SlideList();
        foreach (var t in titles) list.AddLast(S(t));
        return list;
    }

    [Fact]
    public void Empty_list_has_no_head_tail_and_zero_count()
    {
        var list = new SlideList();
        Assert.True(list.IsEmpty);
        Assert.Empty(list.TraverseForward());
        Assert.Empty(list.TraverseBackward());
        Assert.Null(list.NodeAt(0));
        ListAssert.Integrity(list);
    }

    [Fact]
    public void Forward_and_backward_traversal_follow_next_and_prev()
    {
        var list = Build("A", "B", "C", "D");
        Assert.Equal(new[] { "A", "B", "C", "D" }, list.TraverseForward().Select(s => s.Title));
        Assert.Equal(new[] { "D", "C", "B", "A" }, list.TraverseBackward().Select(s => s.Title));
        Assert.Equal("A", list.Head!.Data.Title);
        Assert.Equal("D", list.Tail!.Data.Title);
        Assert.Equal(4, list.Count);
        ListAssert.Integrity(list);
    }

    [Fact]
    public void AddFirst_inserts_at_the_beginning()
    {
        var list = Build("B", "C");
        var node = list.AddFirst(S("A"));
        Assert.Same(list.Head, node);
        Assert.Null(node.Prev);
        Assert.Equal("B", node.Next!.Data.Title);
        ListAssert.Titles(list, "A", "B", "C");
    }

    [Fact]
    public void AddFirst_on_empty_list_sets_head_and_tail()
    {
        var list = new SlideList();
        var node = list.AddFirst(S("Only"));
        Assert.Same(list.Head, node);
        Assert.Same(list.Tail, node);
        ListAssert.Titles(list, "Only");
    }

    [Fact]
    public void InsertAfter_middle_node_fixes_both_neighbours()
    {
        var list = Build("A", "C");
        var a = list.Head!;
        var b = list.InsertAfter(a, S("B"));
        Assert.Same(a, b.Prev);
        Assert.Same(list.Tail, b.Next);
        Assert.Same(b, a.Next);
        Assert.Same(b, list.Tail!.Prev);
        ListAssert.Titles(list, "A", "B", "C");
    }

    [Fact]
    public void InsertAfter_tail_appends_and_moves_tail()
    {
        var list = Build("A", "B");
        var c = list.InsertAfter(list.Tail!, S("C"));
        Assert.Same(list.Tail, c);
        ListAssert.Titles(list, "A", "B", "C");
    }

    [Fact]
    public void AddLast_inserts_at_the_end()
    {
        var list = Build("A");
        list.AddLast(S("B"));
        list.AddLast(S("C"));
        ListAssert.Titles(list, "A", "B", "C");
    }

    [Fact]
    public void InsertBefore_head_and_middle()
    {
        var list = Build("B", "D");
        list.InsertBefore(list.Head!, S("A"));
        list.InsertBefore(list.Tail!, S("C"));
        ListAssert.Titles(list, "A", "B", "C", "D");
    }

    [Fact]
    public void Remove_beginning_moves_head()
    {
        var list = Build("A", "B", "C");
        var removed = list.Remove(list.Head!);
        Assert.Equal("A", removed.Title);
        Assert.Equal("B", list.Head!.Data.Title);
        ListAssert.Titles(list, "B", "C");
    }

    [Fact]
    public void Remove_middle_joins_neighbours()
    {
        var list = Build("A", "B", "C");
        var b = list.Head!.Next!;
        list.Remove(b);
        Assert.Same(list.Tail, list.Head!.Next);
        Assert.Same(list.Head, list.Tail!.Prev);
        Assert.Null(b.Next);
        Assert.Null(b.Prev);
        ListAssert.Titles(list, "A", "C");
    }

    [Fact]
    public void Remove_end_moves_tail()
    {
        var list = Build("A", "B", "C");
        list.Remove(list.Tail!);
        Assert.Equal("B", list.Tail!.Data.Title);
        ListAssert.Titles(list, "A", "B");
    }

    [Fact]
    public void Remove_only_node_empties_list()
    {
        var list = Build("Solo");
        list.Remove(list.Head!);
        Assert.Equal(0, list.Count);
        Assert.Null(list.Head);
        Assert.Null(list.Tail);
        ListAssert.Integrity(list);
        list.AddLast(S("Again"));
        ListAssert.Titles(list, "Again");
    }

    [Fact]
    public void Removed_node_cannot_be_used_again()
    {
        var list = Build("A", "B");
        var a = list.Head!;
        list.Remove(a);
        Assert.Throws<ArgumentException>(() => list.Remove(a));
        Assert.Throws<ArgumentException>(() => list.InsertAfter(a, S("X")));
        ListAssert.Titles(list, "B");
    }

    [Fact]
    public void Nodes_from_another_list_are_rejected()
    {
        var one = Build("A");
        var two = Build("B");
        Assert.Throws<ArgumentException>(() => one.Remove(two.Head!));
        Assert.Throws<ArgumentException>(() => one.Edit(two.Head!, S("X")));
        ListAssert.Titles(one, "A");
        ListAssert.Titles(two, "B");
    }

    [Fact]
    public void Edit_changes_data_but_not_pointers()
    {
        var list = Build("A", "B", "C");
        var b = list.Head!.Next!;
        var prev = b.Prev;
        var next = b.Next;
        list.Edit(b, new Slide { Title = "Bee", BodyText = "buzz", Layout = SlideLayouts.Title, ImagePath = "/img/x.png" });
        Assert.Same(prev, b.Prev);
        Assert.Same(next, b.Next);
        Assert.Equal("buzz", b.Data.BodyText);
        Assert.Equal(SlideLayouts.Title, b.Data.Layout);
        ListAssert.Titles(list, "A", "Bee", "C");
    }

    [Fact]
    public void MoveLeft_and_MoveRight_relink_pointers()
    {
        var list = Build("A", "B", "C", "D");
        var c = list.NodeAt(2)!;
        Assert.True(list.MoveLeft(c));
        ListAssert.Titles(list, "A", "C", "B", "D");
        Assert.True(list.MoveLeft(c));
        ListAssert.Titles(list, "C", "A", "B", "D");
        Assert.Same(list.Head, c);
        Assert.False(list.MoveLeft(c));
        Assert.True(list.MoveRight(c));
        Assert.True(list.MoveRight(c));
        Assert.True(list.MoveRight(c));
        ListAssert.Titles(list, "A", "B", "D", "C");
        Assert.Same(list.Tail, c);
        Assert.False(list.MoveRight(c));
    }

    [Fact]
    public void Move_in_two_node_list_swaps_head_and_tail()
    {
        var list = Build("A", "B");
        var b = list.Tail!;
        Assert.True(list.MoveLeft(b));
        Assert.Same(list.Head, b);
        ListAssert.Titles(list, "B", "A");
    }

    [Fact]
    public void Move_on_single_node_is_a_no_op()
    {
        var list = Build("A");
        Assert.False(list.MoveLeft(list.Head!));
        Assert.False(list.MoveRight(list.Head!));
        ListAssert.Titles(list, "A");
    }

    [Fact]
    public void NodeAt_and_IndexOf_walk_from_either_end()
    {
        var list = Build("A", "B", "C", "D", "E");
        for (int i = 0; i < 5; i++)
        {
            var node = list.NodeAt(i)!;
            Assert.Equal(((char)('A' + i)).ToString(), node.Data.Title);
            Assert.Equal(i, list.IndexOf(node));
        }
        Assert.Null(list.NodeAt(-1));
        Assert.Null(list.NodeAt(5));
        Assert.Equal(-1, list.IndexOf(Build("Z").Head!));
    }

    [Fact]
    public void DeepCopy_creates_new_nodes_and_new_slide_objects()
    {
        var original = Build("A", "B", "C");
        var copy = original.DeepCopy();
        Assert.Equal(original.Count, copy.Count);
        var o = original.Head;
        var c = copy.Head;
        while (o != null)
        {
            Assert.NotSame(o, c);
            Assert.NotSame(o.Data, c!.Data);
            Assert.True(o.Data.SameContentAs(c.Data));
            o = o.Next;
            c = c.Next;
        }
        Assert.Null(c);
        ListAssert.Integrity(copy);
    }

    [Fact]
    public void Editing_deleting_reordering_copy_never_changes_original()
    {
        var original = Build("Title", "History", "Highlights", "Sources");
        var snapshot = original.TraverseForward().Select(s => s.Clone()).ToArray();
        var originalNodes = original.Nodes();

        var copy = original.DeepCopy();
        copy.Edit(copy.Head!, new Slide { Title = "Changed", BodyText = "new body" });
        copy.Head!.Data.Title = "Mutated directly";
        copy.Remove(copy.NodeAt(1)!);
        copy.MoveLeft(copy.Tail!);
        copy.AddFirst(S("Intro"));
        copy.InsertAfter(copy.Head!, S("Agenda"));
        copy.AddLast(S("Thanks"));

        ListAssert.Titles(original, "Title", "History", "Highlights", "Sources");
        var now = original.TraverseForward();
        for (int i = 0; i < snapshot.Length; i++) Assert.True(snapshot[i].SameContentAs(now[i]));
        Assert.Equal(originalNodes, original.Nodes());
        ListAssert.Titles(copy, "Intro", "Agenda", "Mutated directly", "Sources", "Highlights", "Thanks");
    }

    [Fact]
    public void Editing_original_never_changes_an_existing_copy()
    {
        var original = Build("A", "B");
        var copy = original.DeepCopy();
        original.Edit(original.Head!, S("A2"));
        original.Remove(original.Tail!);
        ListAssert.Titles(copy, "A", "B");
    }

    [Fact]
    public void DeepCopy_of_empty_list_is_empty_and_independent()
    {
        var original = new SlideList();
        var copy = original.DeepCopy();
        copy.AddLast(S("X"));
        Assert.Equal(0, original.Count);
        ListAssert.Titles(copy, "X");
    }

    [Fact]
    public void Clear_detaches_every_node()
    {
        var list = Build("A", "B", "C");
        var nodes = list.Nodes();
        list.Clear();
        ListAssert.Integrity(list);
        foreach (var n in nodes)
        {
            Assert.Null(n.Next);
            Assert.Null(n.Prev);
        }
        Assert.Throws<ArgumentException>(() => list.Remove(nodes[0]));
    }

    [Fact]
    public void Long_sequence_of_mixed_operations_keeps_pointers_consistent()
    {
        var list = new SlideList();
        var rnd = new Random(2026);
        var mirror = new List<string>();
        for (int step = 0; step < 400; step++)
        {
            int op = rnd.Next(6);
            string title = "S" + step;
            if (list.Count == 0 || op == 0) { list.AddFirst(S(title)); mirror.Insert(0, title); }
            else if (op == 1) { list.AddLast(S(title)); mirror.Add(title); }
            else if (op == 2) { int i = rnd.Next(list.Count); list.InsertAfter(list.NodeAt(i)!, S(title)); mirror.Insert(i + 1, title); }
            else if (op == 3) { int i = rnd.Next(list.Count); list.Remove(list.NodeAt(i)!); mirror.RemoveAt(i); }
            else if (op == 4) { int i = rnd.Next(list.Count); if (list.MoveLeft(list.NodeAt(i)!)) (mirror[i - 1], mirror[i]) = (mirror[i], mirror[i - 1]); }
            else { int i = rnd.Next(list.Count); if (list.MoveRight(list.NodeAt(i)!)) (mirror[i + 1], mirror[i]) = (mirror[i], mirror[i + 1]); }
            ListAssert.Integrity(list);
        }
        ListAssert.Titles(list, mirror.ToArray());
    }
}
