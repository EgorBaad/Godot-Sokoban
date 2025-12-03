using Godot;
using System;
using System.Collections.Generic;
using System.Reflection.Metadata;

public partial class Box : Area2D
{
	[Export] public int TileSize = 16;
	[Export] public float AnimationSpeed = 8;

	Dictionary<string, Vector2> inputs = new Dictionary<string, Vector2>();
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		inputs.Add("left", Vector2.Left);
		inputs.Add("right", Vector2.Right);
		inputs.Add("up", Vector2.Up);
		inputs.Add("down", Vector2.Down);
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	private async void Move(string direction)
	{
		var tween = GetTree().CreateTween();
		tween.TweenProperty(this, "position", Position + inputs[direction] * TileSize, 1.0 / AnimationSpeed).SetTrans(Tween.TransitionType.Sine);

		await ToSignal(tween, Tween.SignalName.Finished);
	}

	private async void Twitch(string direction)
	{
		var tween = GetTree().CreateTween();
		tween.TweenProperty(this, "position", Position + inputs[direction] * TileSize / 3, 1.0 / AnimationSpeed).SetTrans(Tween.TransitionType.Sine);

		await ToSignal(tween, Tween.SignalName.Finished);

		tween = GetTree().CreateTween();
		tween.TweenProperty(this, "position", Position + inputs[direction] * -1 * TileSize / 3, 1.0 / AnimationSpeed).SetTrans(Tween.TransitionType.Sine);

		await ToSignal(tween, Tween.SignalName.Finished);
	}

	private void OnAreaEntered(Area2D area)
	{
		var collisionDetector = GetNode<RayCast2D>("CollisionDetector");

		if (area is Player)
		{
			//Box is pushed from the left
			if (area.GlobalPosition.X < GlobalPosition.X)
			{
				HandleMoveInput("right");
			}

			//Box is pushed from the right
			if (area.GlobalPosition.X > GlobalPosition.X)
			{
				HandleMoveInput("left");
			}

			//Box is pushed from the top
			if (area.GlobalPosition.Y < GlobalPosition.Y)
			{
				HandleMoveInput("down");
			}

			//Box is pushed from the bottom
			if (area.GlobalPosition.Y > GlobalPosition.Y)
			{
				HandleMoveInput("up");
			}
		}
		else if (area is Target)
		{
			Modulate = Color.Color8(r8: 126, g8: 126, b8: 126, a8: 250);
		}
	}

	private void HandleMoveInput(string direction)
	{
		var collisionDetector = GetNode<RayCast2D>("CollisionDetector");
		collisionDetector.TargetPosition = inputs[direction] * TileSize;
		collisionDetector.ForceRaycastUpdate();
		if (collisionDetector.IsColliding())
		{
			Twitch(direction);
		}
		else
		{
			Move(direction);
		}
	}

	private void OnAreaExited(Area2D area)
	{
		if (area is Target)
		{
			Modulate = Color.Color8(r8: 255, g8: 255, b8: 255, a8: 255);
		}
	}

}
