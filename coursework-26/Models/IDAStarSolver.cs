using coursework_26.Models;
using coursework_26.Interfaces;
using Avalonia.Controls;
using System.Collections.Generic;
using Avalonia.OpenGL;
using System.ComponentModel.DataAnnotations;

class IDAStarSolver : ISolver
{
    private readonly IHeuristic _heuristic;
    private int FOUND = -1;
    public IDAStarSolver(IHeuristic heuristic)
    {
        this._heuristic = heuristic;
    }

    public List<PuzzleState>? Solve(PuzzleState initialState)
    {
        int threshold = _heuristic.Calculate(initialState);

        List<PuzzleState> path = new List<PuzzleState> { initialState };

        while (true)
        {
            int temp = Search(path, 0, threshold);

            if (temp == FOUND)
            {
                return path;
            }

            if (temp == int.MaxValue)
            {
                return null;
            }

            threshold = temp;
        }
    }

    private int Search(List<PuzzleState> path, int g, int threshold)
    {
        PuzzleState node = path[^1];

        int f = g + _heuristic.Calculate(node);

        if (f > threshold)
        {
            return f;
        }

        if (node.isGoal())
        {
            return FOUND;
        }

        int min = int.MaxValue;

        foreach (PuzzleState neighborNode in node.GetNeighbors())
        {
            if (path.Contains(neighborNode))
            {
                continue;
            }

            path.Add(neighborNode);

            int temp = Search(path, g + 1, threshold);

            if (temp == FOUND)
            {
                return FOUND;
            }

            if (temp < min)
            {
                min = temp;
            }

            path.RemoveAt(path.Count - 1);
        }

        return min;
    }
}