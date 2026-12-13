using Godot;

public partial class MazeDemo : Node2D
{
	public const int CellSize = 40;

	[Export] public int FixedSeed { get; set; } = 0;

	private readonly MazeGenerator generator = new();
	private Node2D mazeContainer;
	private Player player;

	public override void _Ready()
	{
		mazeContainer = GetNodeOrNull<Node2D>("MazeContainer");
		if (mazeContainer == null)
		{
			mazeContainer = new Node2D { Name = "MazeContainer" };
			AddChild(mazeContainer);
		}

		player = GetNodeOrNull<Player>("Player");
		GenerateAndRender();
	}

	public override void _Process(double delta)
	{
		if (Input.IsActionJustPressed("regenerate"))
		{
			GenerateAndRender();
		}
	}

	private void GenerateAndRender()
	{
		int seed = FixedSeed != 0 ? FixedSeed : (int)Time.GetTicksMsec();
		generator.GenerateValidMaze(seed);
		generator.PrintToConsole();
		BuildMazeVisuals();
	}

	private void BuildMazeVisuals()
	{
		foreach (Node child in mazeContainer.GetChildren())
		{
			child.QueueFree();
		}

		for (int x = 0; x < MazeGenerator.Width; x++)
		{
			for (int y = 0; y < MazeGenerator.Height; y++)
			{
				Vector2 cellTopLeft = new(x * CellSize, y * CellSize);
				Vector2I gridPos = new(x, y);

				if (generator.GetCell(x, y) == 1)
				{
					StaticBody2D wall = new() { Position = cellTopLeft + new Vector2(CellSize / 2.0f, CellSize / 2.0f) };
					CollisionShape2D shape = new()
					{
						Shape = new RectangleShape2D { Size = new Vector2(CellSize, CellSize) }
					};
					wall.AddChild(shape);

					ColorRect wallRect = new()
					{
						Size = new Vector2(CellSize - 2, CellSize - 2),
						Position = new Vector2(-CellSize / 2.0f + 1, -CellSize / 2.0f + 1),
						Color = new Color(0.18f, 0.2f, 0.25f)
					};
					wall.AddChild(wallRect);
					mazeContainer.AddChild(wall);
				}
				else
				{
					Color floorColor = gridPos == generator.ExitPos
						? new Color(0.2f, 0.8f, 0.35f)
						: new Color(0.28f, 0.31f, 0.36f);

					ColorRect floorRect = new()
					{
						Position = cellTopLeft,
						Size = new Vector2(CellSize - 2, CellSize - 2),
						Color = floorColor
					};
					mazeContainer.AddChild(floorRect);
				}
			}
		}

		if (player != null)
		{
			player.GlobalPosition = GridToWorld(generator.StartPos);
		}
	}

	private Vector2 GridToWorld(Vector2I cell)
	{
		return new Vector2(cell.X * CellSize + CellSize / 2.0f, cell.Y * CellSize + CellSize / 2.0f);
	}
}
