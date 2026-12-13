using Godot;
using System;
using System.Text;

public class MazeGenerator
{
	public const int Width = 15;
	public const int Height = 15;

	private readonly int[,] grid = new int[Width, Height];

	public Vector2I StartPos { get; } = new Vector2I(1, 1);
	public Vector2I ExitPos { get; } = new Vector2I(Width - 2, Height - 2);

	public int GetCell(int x, int y) => grid[x, y];

	public void GenerateOnce(int seed)
	{
		Random rng = new Random(seed);

		// 1. Aizpildām visu režģi ar sienām (1)
		for (int x = 0; x < Width; x++)
		{
			for (int y = 0; y < Height; y++)
			{
				grid[x, y] = 1;
			}
		}

		// 2. Random Walk sāk no StartPos (1, 1) un izrok 220 soļus
		int px = StartPos.X;
		int py = StartPos.Y;
		grid[px, py] = 0;

		for (int step = 0; step < 220; step++)
		{
			int dir = rng.Next(0, 4);
			if (dir == 0 && px > 1) px--;
			else if (dir == 1 && px < Width - 2) px++;
			else if (dir == 2 && py > 1) py--;
			else if (dir == 3 && py < Height - 2) py++;

			grid[px, py] = 0; // Izrokam eju
		}

		// Nodrošinām, ka arī izejas šūna ir atvērta
		grid[ExitPos.X, ExitPos.Y] = 0;
	}

	public void PrintToConsole()
	{
		StringBuilder sb = new();
		sb.AppendLine("[MazeGenerator] Uzģenerētais 15x15 labirints (# = siena, . = eja, S = starts, E = izeja):");
		for (int y = 0; y < Height; y++)
		{
			for (int x = 0; x < Width; x++)
			{
				Vector2I pos = new(x, y);
				if (pos == StartPos) sb.Append("S ");
				else if (pos == ExitPos) sb.Append("E ");
				else sb.Append(grid[x, y] == 1 ? "# " : ". ");
			}
			sb.AppendLine();
		}
		GD.Print(sb.ToString());
	}
	public bool IsExitReachable()
{
	bool[,] visited = new bool[Width, Height];
	FloodFill(StartPos.X, StartPos.Y, visited);
	return visited[ExitPos.X, ExitPos.Y];
}

private void FloodFill(int x, int y, bool[,] visited)
{
	if (x < 0 || x >= Width || y < 0 || y >= Height) return;
	if (grid[x, y] != 0 || visited[x, y]) return;

	visited[x, y] = true;

	FloodFill(x + 1, y, visited);
	FloodFill(x - 1, y, visited);
	FloodFill(x, y + 1, visited);
	FloodFill(x, y - 1, visited);
}
public int GenerateValidMaze(int baseSeed)
{
	int attempts = 0;
	do
	{
		int currentSeed = baseSeed + attempts;
		GenerateOnce(currentSeed);
		attempts++;
	}
	while (!IsExitReachable() && attempts < 100);

	GD.Print($"[MazeGenerator] Izejams labirints (seed={baseSeed + attempts - 1}) atrasts ar {attempts}. mēģinājumu.");
	return attempts;
}
}
