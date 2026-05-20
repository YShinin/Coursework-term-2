using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using coursework_26.Interfaces;
using coursework_26.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;

namespace coursework_26.Views;

public partial class SolverDialog : Window
{
    private readonly PuzzleState _initialState;
    private List<PuzzleState>? _solutionPath;

    public SolverDialog() { InitializeComponent(); }

    public SolverDialog(PuzzleState initialState) : this()
    {
        _initialState = initialState;
    }

    private void Cancel_Click(object? sender, RoutedEventArgs e)
    {
        Close(null);
    }

    private async void Run_Click(object? sender, RoutedEventArgs e)
    {
        ResultsPanel.IsVisible = false;
        ResultsSeparator.IsVisible = false;
        ControlButtonsPanel.IsEnabled = false;
        LoadingText.IsVisible = true;

        ISolver solver = RbAStar.IsChecked == true
            ? new AStarSolver(new LinearConflict())
            : new IDAStarSolver(new LinearConflict());

        var stopwatch = Stopwatch.StartNew();

        _solutionPath = await Task.Run(() => solver.Solve(_initialState));

        stopwatch.Stop();

        LoadingText.IsVisible = false;
        ControlButtonsPanel.IsEnabled = true;

        if (_solutionPath != null)
        {
            TimeText.Text = $"Passed time: {stopwatch.Elapsed.ToString(@"mm\:ss\.fff")}";
            StepsText.Text = $"Steps count: {_solutionPath.Count - 1}";
            ResultsPanel.IsVisible = true;
            ResultsSeparator.IsVisible = true;
        }
        else
        {
            TimeText.Text = "Couldn`t find the solution";
            StepsText.Text = "";
            ResultsPanel.IsVisible = true;
            ResultsSeparator.IsVisible = true;
            ResultsPanel.Children[3].IsVisible = false;
            ResultsPanel.Children[4].IsVisible = false;
        }
    }

    private async void SaveToFile_Click(object? sender, RoutedEventArgs e)
    {
        if (_solutionPath == null) return;

        var topLevel = TopLevel.GetTopLevel(this);
        var file = await topLevel!.StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
        {
            Title = "Save solution path",
            DefaultExtension = "txt",
            SuggestedFileName = "PuzzleSolution.txt",
            FileTypeChoices = new[] { new FilePickerFileType("Text files") { Patterns = new[] { "*.txt" } } }
        });

        if (file != null)
        {
            await using var stream = await file.OpenWriteAsync();
            using var writer = new StreamWriter(stream);

            await writer.WriteLineAsync($"Solution path. Steps in total: {_solutionPath.Count - 1}\n");

            for (int i = 0; i < _solutionPath.Count; i++)
            {
                await writer.WriteLineAsync($"Step {i}:");
                for (int row = 0; row < 4; row++)
                {
                    await writer.WriteLineAsync(
                        $"{_solutionPath[i].numericView[row * 4]}\t" +
                        $"{_solutionPath[i].numericView[row * 4 + 1]}\t" +
                        $"{_solutionPath[i].numericView[row * 4 + 2]}\t" +
                        $"{_solutionPath[i].numericView[row * 4 + 3]}");
                }
                await writer.WriteLineAsync();
            }
        }
    }

    private void Visualize_Click(object? sender, RoutedEventArgs e)
    {
        Close(_solutionPath);
    }
}