using Avalonia.Controls;
using Avalonia.Interactivity;
using coursework_26.ViewModels;
using System.Collections.Generic;
using coursework_26.Models;

namespace coursework_26.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }
    private async void OpenPuzzleLoadDialog_Click(object? sender, RoutedEventArgs e)
    {
        if (DataContext is MainWindowViewModel vm)
        {
            var dialog = new CustomPuzzleDialog(vm.GameManager);

            bool result = await dialog.ShowDialog<bool>(this);

            if (result)
            {
                vm.RefreshBoard();
            }
        }
    }
    private async void OpenSolverDialog_Click(object? sender, RoutedEventArgs e)
    {
        if (DataContext is MainWindowViewModel vm)
        {
            var dialog = new SolverDialog(vm.GameManager.CurrentState);

            var solutionPath = await dialog.ShowDialog<List<PuzzleState>?>(this);

            if (solutionPath != null)
            {
                await vm.VisualizePath(solutionPath);
            }
        }
    }
}