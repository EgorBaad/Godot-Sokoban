using Godot;
using System;
using System.Collections.Generic;

public partial class Player : Area2D
{
	[Export] public int TileSize = 16;
	[Export] public float AnimationSpeed = 3;

	[Signal] public delegate void StepPerformedEventHandler();

	private bool Disabled = false;

	private bool Moving = false;

	Dictionary<string, Vector2> inputs = new Dictionary<string, Vector2>();
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		inputs.Add("left", Vector2.Left);
		inputs.Add("right", Vector2.Right);
		inputs.Add("up", Vector2.Up);
		inputs.Add("down", Vector2.Down);

		SnapToGrid();
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		if (Moving || Disabled)
		{
			return;
		}

		RayCast2D collisionDetector = GetNode<RayCast2D>("CollisionDetector");

		if (Input.IsActionJustPressed("left"))
		{
			HandleMoveInput("left");
		}

		if (Input.IsActionJustPressed("right"))
		{
			HandleMoveInput("right");
		}

		if (Input.IsActionJustPressed("up"))
		{
			HandleMoveInput("up");
		}

		if (Input.IsActionJustPressed("down"))
		{
			HandleMoveInput("down");
		}
	}

	public void SnapToGrid()
	{
		// Position = Position.Snapped(Vector2.One * TileSize);
		// Position = Position + new Vector2(x:TileSize / 2, y:TileSize / 2);
	}

	public async void QueueMove(string direction)
	{
		if (Moving)
		{
			await ToSignal(GetTree().CreateTimer(0.1), "timeout");
			QueueMove(direction);
		}
		else
		{
			Move(direction, AnimationSpeed * 1.5f);
		}
	}

	private void HandleMoveInput(string direction)
	{
		RayCast2D collisionDetector = GetNode<RayCast2D>("CollisionDetector");
		collisionDetector.TargetPosition = inputs[direction] * TileSize;
		collisionDetector.ForceRaycastUpdate();
		if (collisionDetector.IsColliding() && collisionDetector.GetCollider() is not Box)
		{
			Twitch(direction);
		}
		else if (collisionDetector.GetCollider() is Box)
		{
			collisionDetector.TargetPosition += inputs[direction] * TileSize;
			collisionDetector.AddException((CollisionObject2D)collisionDetector.GetCollider());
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
		else
		{
			Move(direction);
		}

		collisionDetector.ClearExceptions();
	}

	private async void Move(string direction, float animationSpeed)
	{
		EmitSignal(SignalName.StepPerformed);
		
		var tween = GetTree().CreateTween();
		tween.TweenProperty(this, "position", Position + inputs[direction] * TileSize, 1.0 / animationSpeed).SetTrans(Tween.TransitionType.Cubic);
		Moving = true;

		await ToSignal(tween, Tween.SignalName.Finished);
		Moving = false;

		SnapToGrid();
	}

	private void Move(string direction)
	{
		Move(direction, AnimationSpeed);
	}

	private async void Twitch(string direction)
	{
		var tween = GetTree().CreateTween();
		tween.TweenProperty(this, "position", Position + inputs[direction] * TileSize / 3, 1.0 / AnimationSpeed / 2).SetTrans(Tween.TransitionType.Sine);

		await ToSignal(tween, Tween.SignalName.Finished);

		tween = GetTree().CreateTween();
		tween.TweenProperty(this, "position", Position + inputs[direction] * -1 * TileSize / 3, 1.0 / AnimationSpeed / 2).SetTrans(Tween.TransitionType.Sine);

		await ToSignal(tween, Tween.SignalName.Finished);
	}

	public void Disable()
	{
		Disabled = true;
	}

	public void Enable()
	{
		Disabled = false;
	}
}
