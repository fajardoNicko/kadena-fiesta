namespace KadenaFiesta.Structures;

public sealed class EditSnapshot
{
    public required SlideList Slides { get; init; }
    public int Selected { get; init; }
    public string SourceLabel { get; init; } = "";
    public int? BasedOnPresentationId { get; init; }
}

public sealed class SnapshotStack
{
    private sealed class StackNode
    {
        public required EditSnapshot Value { get; init; }
        public StackNode? Below { get; set; }
    }

    private StackNode? _top;
    public int Count { get; private set; }
    public int Capacity { get; }
    public bool IsEmpty => _top == null;

    public SnapshotStack(int capacity = 30)
    {
        if (capacity < 1) throw new ArgumentOutOfRangeException(nameof(capacity));
        Capacity = capacity;
    }

    public void Push(EditSnapshot snapshot)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        _top = new StackNode { Value = snapshot, Below = _top };
        Count++;
        if (Count > Capacity) DropBottom();
    }

    public EditSnapshot Pop()
    {
        if (_top == null) throw new InvalidOperationException("Nothing to pop: the stack is empty.");
        var value = _top.Value;
        _top = _top.Below;
        Count--;
        return value;
    }

    public EditSnapshot Peek()
    {
        if (_top == null) throw new InvalidOperationException("Nothing to peek: the stack is empty.");
        return _top.Value;
    }

    public void Clear()
    {
        _top = null;
        Count = 0;
    }

    private void DropBottom()
    {
        var cur = _top!;
        while (cur.Below!.Below != null) cur = cur.Below;
        cur.Below = null;
        Count--;
    }
}
