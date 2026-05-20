# 15-Puzzle Solver

![C#](https://img.shields.io/badge/c%23-%23239120.svg?style=for-the-badge&logo=csharp&logoColor=white)
![.NET](https://img.shields.io/badge/.NET_8.0-5C2D91?style=for-the-badge&logo=.net&logoColor=white)
![Avalonia UI](https://img.shields.io/badge/Avalonia_UI-844FBA?style=for-the-badge&logo=avalonia&logoColor=white)

An intelligent cross-platform desktop application designed to find the optimal solution for the classic 15-Puzzle game using advanced heuristic search algorithms. Built with C# and Avalonia UI.



<p align="center">
  <img align="center" width="400" height="400" alt="Demo" src="https://github.com/user-attachments/assets/bb9a6285-076f-4292-a230-f0e742aa1a89" />
</p>


---

## Features

* **Smart Board Generation:** Automatically generates random, mathematically solvable starting configurations.
* **Custom Input & Validation:** Allows manual input of custom board states. The system includes strict validation to check for duplicates, syntax errors, and mathematical solvability via parity of inversions before running the algorithms.
* **Step-by-Step Visualization:** Watch the algorithm solve the puzzle right on your screen with smooth, animated tile movements.
* **Export Solutions:** Save the complete, step-by-step path to a formatted `.txt` file for further analysis.

---

## Under the Hood: Algorithms & Heuristics

Finding the optimal path in a 15-puzzle involves navigating a massive state space. This application implements two pathfinding algorithms to tackle this:

### 1. Algorithms
* **A-Star** A best-first search algorithm that finds the shortest path. While fast for medium-difficulty boards, it has an exponential space complexity of $O(b^d)$ and can consume up to 10 GB of RAM on extremely complex configurations due to storing all generated nodes.
* **Iterative Deepening A-Star:** The optimal choice for this problem. It combines the heuristic power of A* with the memory efficiency of Depth-First Search. With a linear space complexity of $O(d)$, it solves the hardest configurations while consuming only a few megabytes of memory.

### 2. The Heuristic: Manhattan Distance + Linear Conflict
To drastically reduce the number of explored nodes, both algorithms rely on a powerful admissible heuristic:
* **Manhattan Distance:** Calculates the baseline grid distance of each tile from its target position.
* **Linear Conflict:** Adds a penalty if two tiles are in their correct row/column but inverted relative to their goal positions, requiring them to bypass each other.

The total heuristic cost is calculated as:
$$h_{total} = h_{MD} + 2 \cdot C$$ 
*(Where C is the total number of linear conflict pairs)*.

---


## Getting Started

1. **Install Prerequisites:** Ensure you have the [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) installed on your machine.
2. **Clone the Repository:**
   ```bash
   git clone https://github.com/YShinin/15-puzzle-game.git
   cd 15-puzzle-game/15-puzzle-game
   dotnet run
   ```

---

## Showcase

<table>
  <tr>
    <td valign="top" width="33%">
      <img src="https://github.com/user-attachments/assets/4b81c9c0-69f7-4b62-8607-93af8c96b616" alt="Main Game Board" />
      <br>
      <div align="center">Main Game Board</div>
    </td>
    <td valign="top" width="33%">
      <img src="https://github.com/user-attachments/assets/1461fac2-8a8f-44f7-9eaa-a8c7a7ff6d68" alt="Custom Position Input" />
      <br>
      <div align="center">Algorithm Selection</div>
    </td>
    <td valign="top" width="33%">
      <img src="https://github.com/user-attachments/assets/275415af-7c59-4f24-961c-785e8764ed79" alt="Algorithm Selection" />
      <br>
      <div align="center">Custom Position Input</div>
    </td>
  </tr>
</table>
