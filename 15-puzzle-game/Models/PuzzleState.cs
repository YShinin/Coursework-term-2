using System;
using System.Collections.Generic;
using Avalonia.Markup.Xaml.Converters;
using coursework_26.Enumerators;

namespace coursework_26.Models;

public class PuzzleState
{
    // byte can contain 0-255 values
    public byte[] numericView { get; private set; }
    public byte blankItemIdx { get; set; }
    public PuzzleState? parentState { get; }
    public MoveDirection? lastMove { get; }

    public PuzzleState(PuzzleState parentState, MoveDirection lastMove)
    {
        this.numericView = (byte[])parentState.numericView.Clone();
        this.blankItemIdx = parentState.blankItemIdx;
        this.parentState = parentState;
        this.lastMove = lastMove;
    }

    public PuzzleState(byte[] numericView, byte blankItemIdx)
    {
        this.numericView = numericView;
        this.blankItemIdx = blankItemIdx;
        parentState = null;
        lastMove = null;
    }

    public List<PuzzleState> GetNeighbors()
    {
        List<PuzzleState> resultingList = new List<PuzzleState>();

        if (blankItemIdx - 4 >= 0)
        {
            PuzzleState movedUp = new PuzzleState(this, MoveDirection.Up);

            movedUp.numericView[blankItemIdx] = this.numericView[blankItemIdx - 4];
            movedUp.numericView[blankItemIdx - 4] = 0;
            movedUp.blankItemIdx = (byte)(this.blankItemIdx - 4);

            resultingList.Add(movedUp);
        }

        if (blankItemIdx + 4 <= 15)
        {
            PuzzleState movedDown = new PuzzleState(this, MoveDirection.Down);

            movedDown.numericView[blankItemIdx] = this.numericView[blankItemIdx + 4];
            movedDown.numericView[blankItemIdx + 4] = 0;
            movedDown.blankItemIdx = (byte)(this.blankItemIdx + 4);

            resultingList.Add(movedDown);
        }

        if (blankItemIdx % 4 != 0)
        {
            PuzzleState movedLeft = new PuzzleState(this, MoveDirection.Left);

            movedLeft.numericView[blankItemIdx] = this.numericView[blankItemIdx - 1];
            movedLeft.numericView[blankItemIdx - 1] = 0;
            movedLeft.blankItemIdx = (byte)(this.blankItemIdx - 1);

            resultingList.Add(movedLeft);
        }

        if (blankItemIdx % 4 != 3)
        {
            PuzzleState movedRight = new PuzzleState(this, MoveDirection.Right);

            movedRight.numericView[blankItemIdx] = this.numericView[blankItemIdx + 1];
            movedRight.numericView[blankItemIdx + 1] = 0;
            movedRight.blankItemIdx = (byte)(this.blankItemIdx + 1);

            resultingList.Add(movedRight);
        }

        return resultingList;
    }

    public bool isGoal()
    {
        for (byte i = 0; i < numericView.Length - 1; i++)
        {
            if (numericView[i] != i + 1)
            {
                return false;
            }
        }

        return true;
    }

    // override object.Equals
    public override bool Equals(object obj)
    {

        if (obj == null || obj is not PuzzleState other)
        {
            return false;
        }

        for (int i = 0; i < 16; i++)
        {
            if (this.numericView[i] != other.numericView[i])
            {
                return false;
            }
        }

        return true;
    }

    // override object.GetHashCode
    public override int GetHashCode()
    {
        unchecked
        {
            int hash = 17;
            for (int i = 0; i < 16; i++)
            {
                hash = hash * 31 + this.numericView[i];
            }

            return hash;
        }
    }
}