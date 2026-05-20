using System.Collections.Generic;
using coursework_26.Models;

namespace coursework_26.Interfaces;

public interface ISolver
{
    public List<PuzzleState>? Solve(PuzzleState initialState);
}
