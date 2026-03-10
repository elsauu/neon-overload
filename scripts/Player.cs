using Godot;
using System;

public partial class Player : CharacterBody2D
{
	[Signal]
	public delegate void ObstacleHitEventHandler();

	[Export]
	private float jumpVelocity = -700;

	private float gravity;

	public override void _Ready()
	{
		gravity = ProjectSettings.GetSetting("physics/2d/default_gravity").AsSingle();
	}

	public override void _PhysicsProcess(double delta)
	{
		Vector2 velocity = Velocity;

		velocity.Y += gravity * (float)delta;

		if (IsOnFloor() && Input.IsActionJustPressed("jump"))
		{
			velocity.Y = jumpVelocity;
		}

		Velocity = velocity;

		MoveAndSlide();
	}

	public void Die()
	{
		EmitSignal(SignalName.ObstacleHit);
	}
}
