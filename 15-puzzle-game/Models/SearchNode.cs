using coursework_26.Models;

namespace coursework_26;

public class SearchNode
{
    public PuzzleState State { get; }
    public SearchNode? Parent { get; }
    public int G { get; }
    public int H { get; }
    public int F => G + H;

    public SearchNode(PuzzleState state, SearchNode? parent, int g, int h)
    {
        this.State = state;
        this.Parent = parent;
        this.G = g;
        this.H = h;
    }
}
