using coursework_26.Interfaces;
using coursework_26.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.Input;
using System.Diagnostics;
namespace coursework_26.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    private readonly GameManager _gameManager;

    // ObservableCollection автоматически обновляет интерфейс при добавлении/удалении элементов.
    // Сюда XAML будет смотреть, чтобы отрисовать квадратики с цифрами.
    public ObservableCollection<TileViewModel> Tiles { get; }

    public MainWindowViewModel()
    {
        _gameManager = new GameManager();
        Tiles = new ObservableCollection<TileViewModel>();

        // Можно сразу при запуске сгенерировать поле
        GenerateNewBoard();
    }

    // Этот метод мы потом привяжем к кнопке "Новая игра" в XAML
    public void GenerateNewBoard()
    {
        // Предполагаем, что GameManager умеет выдавать новое состояние
        PuzzleState newState = _gameManager.CreateNewGame();
        UpdateUI(newState);
    }

    // Метод для переноса цифр из логики в коллекцию для интерфейса
    private void UpdateUI(PuzzleState state)
    {
        Tiles.Clear();
        // Предполагается, что в PuzzleState есть публичное свойство Board (например, int[] Board)
        foreach (var tileValue in state.numericView)
        {
            Tiles.Add(new TileViewModel(tileValue));
        }
    }

    public void MoveTile(TileViewModel clickedTile)
    {
        if (clickedTile.isEmpty) return;

        if (_gameManager.TryMove(clickedTile.Value))
        {
            UpdateUI(_gameManager.CurrentState);
        }
    }

    [RelayCommand]
    private async Task StartAStarSolver()
    {
        Console.WriteLine("A* started");
        await this.StartISolver(new AStarSolver(new ManhattanDistance()));
        Console.WriteLine("A* finished");
    }

    [RelayCommand]
    private async Task StartIDAStarSolver()
    {
        Console.WriteLine("IDA* started");
        await this.StartISolver(new IDAStarSolver(new ManhattanDistance()));
        Console.WriteLine("IDA* finished");
    }
    private async Task StartISolver(ISolver solver)
    {
        Stopwatch stopwatch = Stopwatch.StartNew();

        List<PuzzleState>? solutionPath = await Task.Run(() => solver.Solve(_gameManager.CurrentState));

        stopwatch.Stop();

        if (solutionPath is not null)
        {
            Console.WriteLine($"Алгоритм нашел путь. Количество шагов: {solutionPath.Count}");
            Console.WriteLine($"Passed time - {stopwatch.Elapsed.ToString(@"mm\:ss\.fff")}");
            foreach (PuzzleState state in solutionPath)
            {
                UpdateUI(state);
                await Task.Delay(300);
            }
        }
        else
        {
            Console.WriteLine("Алгоритм вернул null (решение не найдено).");
        }
    }
}
