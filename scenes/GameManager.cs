using Godot;
using System;

public partial class GameManager : Node
{
	private float score = 0;

	private Label scoreLabel;

	public override void _Ready()
	{
		scoreLabel = GetNode<Label>("../CanvasLayer/ScoreLabel");

		Player player = GetNode<Player>("../Player");

		player.ObstacleHit += OnPlayerHit;
	}

	public override void _Process(double delta)
	{
		score += (float)delta * 10;

		scoreLabel.Text = "Score: " + ((int)score).ToString();

		// aumentar dificultad con el tiempo
		Obstacle.Difficulty = 1 + score / 500f;
	}

	private void OnPlayerHit()
	{
		GD.Print("Game Over");

		GetTree().Paused = true;
	}

	public override void _Input(InputEvent e)
	{
		if (e.IsActionPressed("jump") && GetTree().Paused)
		{
			GetTree().ReloadCurrentScene();
		}
	}
}
