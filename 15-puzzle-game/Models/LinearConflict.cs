using System;
using coursework_26.Interfaces;
using coursework_26.Models;

namespace coursework_26;

public class LinearConflict : IHeuristic
{
    public int Calculate(PuzzleState state)
    {
        int manhattan = 0;
        int linearConflict = 0;

        for (int i = 0; i < state.numericView.Length; i++)
        {
            int value = state.numericView[i];

            if (value == 0)
            {
                continue;
            }

            int targetX = (value - 1) % 4;
            int targetY = (value - 1) / 4;

            int currX = i % 4;
            int currY = i / 4;

            manhattan += Math.Abs(targetX - currX) + Math.Abs(targetY - currY);

            if (targetY == currY)
            {
                for (int j = currX + 1; j < 4; j++)
                {
                    int nextIdx = currY * 4 + j;
                    int nextValue = state.numericView[nextIdx];

                    if (nextValue != 0)
                    {
                        int nextTargetY = (nextValue - 1) / 4;
                        int nextTargetX = (nextValue - 1) % 4;

                        if (nextTargetY == currY && nextTargetX < targetX)
                        {
                            linearConflict += 2;
                        }
                    }
                }
            }

            if (targetX == currX)
            {
                for (int j = currY + 1; j < 4; j++)
                {
                    int nextIdx = j * 4 + currX;
                    int nextValue = state.numericView[nextIdx];

                    if (nextValue != 0)
                    {
                        int nextTargetY = (nextValue - 1) / 4;
                        int nextTargetX = (nextValue - 1) % 4;

                        if (nextTargetX == currX && nextTargetY < targetY)
                        {
                            linearConflict += 2;
                        }
                    }
                }
            }
        }

        return manhattan + linearConflict;
    }
}
