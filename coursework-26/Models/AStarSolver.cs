using System.Collections.Generic;
using coursework_26.Interfaces;

namespace coursework_26.Models;

class AStarSolver : ISolver
{
    private readonly IHeuristic _heuristic;
    public AStarSolver(IHeuristic heuristic)
    {
        this._heuristic = heuristic;
    }
    public List<PuzzleState>? Solve(PuzzleState initialState)
    {
        PriorityQueue<SearchNode, int> openSet = new PriorityQueue<SearchNode, int>();
        HashSet<PuzzleState> closedSet = new HashSet<PuzzleState>();

        int startH = _heuristic.Calculate(initialState);
        SearchNode startNode = new SearchNode(initialState, null, 0, startH);

        openSet.Enqueue(startNode, startNode.F);

        while (openSet.Count > 0)
        {
            SearchNode currentNode = openSet.Dequeue();

            if (currentNode.State.isGoal())
            {
                return ReversePath(currentNode);
            }

            if (!closedSet.Add(currentNode.State))
            {
                continue;
            }

            foreach (PuzzleState neightborState in currentNode.State.GetNeighbors())
            {
                if (closedSet.Contains(neightborState))
                {
                    continue;
                }

                int g = currentNode.G + 1;
                int h = _heuristic.Calculate(neightborState);

                SearchNode neighborNode = new SearchNode(neightborState, currentNode, g, h);
                openSet.Enqueue(neighborNode, neighborNode.F);
            }
        }

        return null;
    }

    private List<PuzzleState> ReversePath(SearchNode endNode)
    {
        List<PuzzleState> result = new List<PuzzleState>();
        SearchNode currentNode = endNode;

        while (currentNode.Parent is not null)
        {
            result.Add(currentNode.State);
            currentNode = currentNode.Parent;
        }

        result.Reverse();
        return result;
    }
}