using Godot;
using System;

public partial class Obstacle : Area2D
{
	[Export]
	public float Speed = 400;

	// Dificultad global
	public static float Difficulty = 1f;

	public override void _Process(double delta)
	{
		Position += new Vector2(-Speed * Difficulty * (float)delta, 0);

		// eliminar cuando salga de pantalla
		if (Position.X < -100)
		{
			QueueFree();
		}
	}

	private void OnBodyEntered(Node body)
	{
		if (body is Player player)
		{
			player.Die();
		}
	}
}
