using Godot;
using System;

public partial class Target : Area2D
{
	[Signal] public delegate void TargetReachedEventHandler();
	[Signal] public delegate void TargetEmptiedEventHandler();
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	private void OnAreaEntered(Area2D area)
	{
		if (area is Box)
		{
			EmitSignal(SignalName.TargetReached);
		}
	}

	private void OnAreaExited(Area2D area)
	{
		if (area is Box)
		{
			EmitSignal(SignalName.TargetEmptied);
		}
	}
}
