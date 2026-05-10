using coursework_26.Interfaces;
using coursework_26.Models;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.Input;
namespace coursework_26.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    public GameManager GameManager { get; }

    public ObservableCollection<TileViewModel> Tiles { get; }

    public MainWindowViewModel()
    {
        GameManager = new GameManager();
        Tiles = new ObservableCollection<TileViewModel>();

        GenerateNewBoard();
    }

    [RelayCommand]
    private void GenerateNewBoard()
    {
        PuzzleState newState = GameManager.CreateNewGame();
        UpdateUI(newState);
    }

    private void UpdateUI(PuzzleState state)
    {
        Tiles.Clear();
        foreach (var tileValue in state.numericView)
        {
            Tiles.Add(new TileViewModel(tileValue));
        }
    }

    public void MoveTile(TileViewModel clickedTile)
    {
        if (clickedTile.isEmpty) return;

        if (GameManager.TryMove(clickedTile.Value))
        {
            UpdateUI(GameManager.CurrentState);
        }
    }
    public async Task VisualizePath(List<PuzzleState> path)
    {
        foreach (PuzzleState state in path)
        {
            UpdateUI(state);
            await Task.Delay(200);
        }

        this.GameManager.LoadNewState(path[^1]);
    }

    public void RefreshBoard()
    {
        UpdateUI(GameManager.CurrentState);
    }
}
