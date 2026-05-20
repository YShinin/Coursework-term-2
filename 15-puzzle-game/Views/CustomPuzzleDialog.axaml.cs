using Avalonia.Controls;
using Avalonia.Interactivity;
using coursework_26.Models;
using System;

namespace coursework_26.Views;

public partial class CustomPuzzleDialog : Window
{
    private readonly GameManager? _gameManager;

    public CustomPuzzleDialog()
    {
        InitializeComponent();
    }

    public CustomPuzzleDialog(GameManager gameManager) : this()
    {
        _gameManager = gameManager;
    }

    private void Apply_Click(object? sender, RoutedEventArgs e)
    {
        if (_gameManager == null) return;

        ErrorTextBlock.Text = "";
        string input = InputTextBox.Text ?? string.Empty;
        string[] parts = input.Split(new[] { ' ', ',', '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries);

        if (parts.Length != 16)
        {
            ErrorTextBlock.Text = "There must be 16 numbers.";
            return;
        }

        byte[] newBoard = new byte[16];
        for (int i = 0; i < parts.Length; i++)
        {
            if (!int.TryParse(parts[i], out int number))
            {
                ErrorTextBlock.Text = $"<{parts[i]}> is not an integer value.";
                return;
            }
            newBoard[i] = (byte)number;
        }

        if (_gameManager.TryLoadCustomState(newBoard, out string errorMessage))
        {
            Close(true);
        }
        else
        {
            ErrorTextBlock.Text = errorMessage;
        }
    }

    private void Cancel_Click(object? sender, RoutedEventArgs e)
    {
        Close(false);
    }
}