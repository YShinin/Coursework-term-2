namespace coursework_26.ViewModels;

public class TileViewModel
{
    public byte Value { get; }
    public string displayText => Value == 0 ? "" : Value.ToString();
    public bool isEmpty => Value == 0;

    public TileViewModel(byte Value)
    {
        this.Value = Value;
    }
}
