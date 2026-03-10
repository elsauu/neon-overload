using Godot;
using System;

public partial class Spawner : Node2D
{
	[Export]
	public PackedScene ObstacleScene;

	[Export]
	public float SpawnTime = 2.0f;

	public override void _Ready()
	{
		SpawnLoop();
	}

	private async void SpawnLoop()
	{
		while (true)
		{
			await ToSignal(GetTree().CreateTimer(SpawnTime), "timeout");

			SpawnObstacle();
		}
	}

	private void SpawnObstacle()
	{
		var obstacle = ObstacleScene.Instantiate<Node2D>();

		// posición fuera de pantalla
		obstacle.Position = new Vector2(1200, 500);

		GetNode("../Obstacles").AddChild(obstacle);
	}
}
