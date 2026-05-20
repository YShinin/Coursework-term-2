using coursework_26.Models;

namespace coursework_26.Interfaces;

public interface IHeuristic
{
    public int Calculate(PuzzleState state);
}
