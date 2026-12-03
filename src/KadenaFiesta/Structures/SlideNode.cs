using KadenaFiesta.Domain;

namespace KadenaFiesta.Structures;

public sealed class SlideNode
{
    public Slide Data { get; internal set; }
    public SlideNode? Next { get; internal set; }
    public SlideNode? Prev { get; internal set; }
    internal SlideList? Owner { get; set; }

    internal SlideNode(Slide data, SlideList owner)
    {
        Data = data;
        Owner = owner;
    }
}
