using KadenaFiesta.Domain;

namespace KadenaFiesta.Structures;

public sealed class SlideList
{
    public SlideNode? Head { get; private set; }
    public SlideNode? Tail { get; private set; }
    public int Count { get; private set; }
    public bool IsEmpty => Count == 0;

    public SlideNode AddFirst(Slide data)
    {
        var node = new SlideNode(Require(data), this);
        if (Head == null)
        {
            Head = Tail = node;
        }
        else
        {
            node.Next = Head;
            Head.Prev = node;
            Head = node;
        }
        Count++;
        return node;
    }

    public SlideNode AddLast(Slide data)
    {
        var node = new SlideNode(Require(data), this);
        if (Tail == null)
        {
            Head = Tail = node;
        }
        else
        {
            node.Prev = Tail;
            Tail.Next = node;
            Tail = node;
        }
        Count++;
        return node;
    }

    public SlideNode InsertAfter(SlideNode node, Slide data)
    {
        EnsureOwned(node);
        if (node == Tail) return AddLast(data);
        var fresh = new SlideNode(Require(data), this)
        {
            Prev = node,
            Next = node.Next,
        };
        node.Next!.Prev = fresh;
        node.Next = fresh;
        Count++;
        return fresh;
    }

    public SlideNode InsertBefore(SlideNode node, Slide data)
    {
        EnsureOwned(node);
        if (node == Head) return AddFirst(data);
        return InsertAfter(node.Prev!, data);
    }

    public Slide Remove(SlideNode node)
    {
        EnsureOwned(node);
        if (node.Prev != null) node.Prev.Next = node.Next; else Head = node.Next;
        if (node.Next != null) node.Next.Prev = node.Prev; else Tail = node.Prev;
        node.Next = null;
        node.Prev = null;
        node.Owner = null;
        Count--;
        return node.Data;
    }

    public void Edit(SlideNode node, Slide newData)
    {
        EnsureOwned(node);
        Require(newData);
        node.Data.Title = newData.Title;
        node.Data.BodyText = newData.BodyText;
        node.Data.ImagePath = newData.ImagePath;
        node.Data.ImageCredit = newData.ImageCredit;
        node.Data.Layout = newData.Layout;
    }

    public bool MoveLeft(SlideNode node)
    {
        EnsureOwned(node);
        var left = node.Prev;
        if (left == null) return false;
        var before = left.Prev;
        var after = node.Next;

        if (before != null) before.Next = node; else Head = node;
        node.Prev = before;
        node.Next = left;
        left.Prev = node;
        left.Next = after;
        if (after != null) after.Prev = left; else Tail = left;
        return true;
    }

    public bool MoveRight(SlideNode node)
    {
        EnsureOwned(node);
        if (node.Next == null) return false;
        return MoveLeft(node.Next);
    }

    public Slide[] TraverseForward()
    {
        var result = new Slide[Count];
        int i = 0;
        for (var cur = Head; cur != null; cur = cur.Next) result[i++] = cur.Data;
        return result;
    }

    public Slide[] TraverseBackward()
    {
        var result = new Slide[Count];
        int i = 0;
        for (var cur = Tail; cur != null; cur = cur.Prev) result[i++] = cur.Data;
        return result;
    }

    public SlideNode[] Nodes()
    {
        var result = new SlideNode[Count];
        int i = 0;
        for (var cur = Head; cur != null; cur = cur.Next) result[i++] = cur;
        return result;
    }

    public SlideNode? NodeAt(int index)
    {
        if (index < 0 || index >= Count) return null;
        if (index <= Count / 2)
        {
            var cur = Head;
            for (int i = 0; i < index; i++) cur = cur!.Next;
            return cur;
        }
        var back = Tail;
        for (int i = Count - 1; i > index; i--) back = back!.Prev;
        return back;
    }

    public int IndexOf(SlideNode node)
    {
        int i = 0;
        for (var cur = Head; cur != null; cur = cur.Next, i++)
            if (cur == node) return i;
        return -1;
    }

    public SlideList DeepCopy()
    {
        var copy = new SlideList();
        for (var cur = Head; cur != null; cur = cur.Next) copy.AddLast(cur.Data.Clone());
        return copy;
    }

    public void Clear()
    {
        var cur = Head;
        while (cur != null)
        {
            var next = cur.Next;
            cur.Next = null;
            cur.Prev = null;
            cur.Owner = null;
            cur = next;
        }
        Head = Tail = null;
        Count = 0;
    }

    public string? FindIntegrityProblem()
    {
        if (Head == null || Tail == null)
            return Head == null && Tail == null && Count == 0 ? null : "Head, Tail and Count disagree on an empty list.";
        if (Head.Prev != null) return "Head.Prev must be null.";
        if (Tail.Next != null) return "Tail.Next must be null.";
        int walked = 0;
        SlideNode? last = null;
        for (var cur = Head; cur != null; cur = cur.Next)
        {
            if (cur.Prev != last) return $"Node {walked} has a Prev pointer that does not point back to node {walked - 1}.";
            if (cur.Owner != this) return $"Node {walked} belongs to another list.";
            last = cur;
            if (++walked > Count) return "Forward walk is longer than Count (possible cycle).";
        }
        if (last != Tail) return "Forward walk did not end at Tail.";
        if (walked != Count) return $"Count is {Count} but the forward walk found {walked} nodes.";
        return null;
    }

    private void EnsureOwned(SlideNode node)
    {
        ArgumentNullException.ThrowIfNull(node);
        if (node.Owner != this) throw new ArgumentException("That slide node is not part of this list.", nameof(node));
    }

    private static Slide Require(Slide data)
    {
        ArgumentNullException.ThrowIfNull(data);
        return data;
    }
}
