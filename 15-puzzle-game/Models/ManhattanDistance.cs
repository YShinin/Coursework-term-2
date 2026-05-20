using System;
using coursework_26.Interfaces;
namespace coursework_26.Models;

public class ManhattanDistance : IHeuristic
{
    public int Calculate(PuzzleState state)
    {
        int result = 0;

        for (int i = 0; i < state.numericView.Length; i++)
        {
            if (state.numericView[i] != 0)
            {
                int currX = i % 4 + 1;
                int targetX = state.numericView[i];
                int targetY = 1;

                while (targetX > 4)
                {
                    targetX -= 4;
                    targetY++;
                }

                int currY = 1;
                int j = i;

                while (j > 0)
                {
                    j -= 4;
                    currY++;
                }

                result += Math.Abs(currX - targetX) + Math.Abs(currY - targetY);
            }
        }

        return result;
    }
}
