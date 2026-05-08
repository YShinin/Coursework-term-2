using System;
using System.Collections.Generic;
using System.Linq;

namespace coursework_26.Models;

public class GameManager
{
    public PuzzleState CurrentState { get; private set; }
    public PuzzleState CreateNewGame()
    {
        byte[] array;
        do
        {
            array = Enumerable.Range(0, 16).Select(i => (byte)i).ToArray();
            Random.Shared.Shuffle(array);

            CurrentState = new PuzzleState(array, (byte)Array.IndexOf(array, (byte)0));
        } while (!IsSolvable(CurrentState));

        return CurrentState;
    }

    public bool IsSolvable(PuzzleState board)
    {
        int inversionsCount = this.GetInversionCount(board);

        // blank is placed on the odd row from the bottom 
        if ((board.blankItemIdx > 3 && board.blankItemIdx < 8) || board.blankItemIdx > 11)
        {
            // AND invCount is even
            if (inversionsCount % 2 == 0)
            {
                return true;
            }
        }
        // blank is placed on the even row from the bottom
        else
        {
            // AND invCount is odd
            if (inversionsCount % 2 != 0)
            {
                return true;
            }
        }

        return false;
    }

    private int GetInversionCount(PuzzleState board)
    {
        int invCounter = 0;

        for (int i = 0; i < board.numericView.Length; i++)
        {
            for (int j = i + 1; j < board.numericView.Length; j++)
            {
                if (board.numericView[i] != 0 && board.numericView[j] != 0 && board.numericView[i] > board.numericView[j])
                {
                    invCounter++;
                }
            }
        }

        return invCounter;
    }

    public bool TryMove(byte tileValue)
    {
        int tileIdx = Array.IndexOf(CurrentState.numericView, tileValue);
        int blankIdx = CurrentState.blankItemIdx;

        if (Math.Abs(tileIdx - blankIdx) == 4 || (Math.Abs(tileIdx % 4 - blankIdx % 4) == 1 && Math.Abs(tileIdx - blankIdx) == 1))
        {
            PuzzleState newState = new PuzzleState(CurrentState.numericView, CurrentState.blankItemIdx);

            newState.numericView[tileIdx] = 0;
            newState.numericView[blankIdx] = tileValue;
            newState.blankItemIdx = (byte)tileIdx;

            CurrentState = newState;
            return true;
        }

        return false;
    }

public bool TryLoadCustomState(byte[] newBoard, out string errorMessage)
    {
        errorMessage = string.Empty;

        // 1. Проверка длины
        if (newBoard.Length != 16)
        {
            errorMessage = "Должно быть ровно 16 чисел.";
            return false;
        }

        // 2. Проверка диапазона и уникальности
        var seen = new HashSet<int>();
        foreach (int num in newBoard)
        {
            if (num < 0 || num > 15)
            {
                errorMessage = $"Число {num} вне диапазона (от 0 до 15).";
                return false;
            }
            if (!seen.Add(num))
            {
                errorMessage = $"Обнаружен дубликат числа {num}.";
                return false;
            }
        }
        
        PuzzleState newState = new PuzzleState(newBoard, (byte)Array.IndexOf(newBoard, (byte)0));

        // 3. Проверка математической решаемости
        if (!IsSolvable(newState))
        {
            errorMessage = "Эта комбинация математически нерешаема.";
            return false;
        }

        // Если всё отлично — применяем состояние
        CurrentState = newState;
        return true;
    }
}
