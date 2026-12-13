using Godot;

public partial class Player : CharacterBody2D
{
	[Export] public float Speed { get; set; } = 210.0f;

	public override void _Ready()
	{
		if (GetNodeOrNull<CollisionShape2D>("CollisionShape2D") == null)
		{
			CollisionShape2D col = new() { Name = "CollisionShape2D" };
			col.Shape = new CircleShape2D { Radius = 13.0f };
			AddChild(col);
		}

		if (GetNodeOrNull<ColorRect>("Visual") == null)
		{
			ColorRect rect = new()
			{
				Name = "Visual",
				Size = new Vector2(26, 26),
				Position = new Vector2(-13, -13),
				Color = new Color(0.2f, 0.65f, 1.0f)
			};
			AddChild(rect);
		}
	}

	public override void _PhysicsProcess(double delta)
	{
		Vector2 dir = new Vector2(
			Input.GetAxis("move_left", "move_right"),
			Input.GetAxis("move_up", "move_down")
		);
		if (dir != Vector2.Zero) dir = dir.Normalized();

		Velocity = dir * Speed;
		MoveAndSlide();
	}
}
