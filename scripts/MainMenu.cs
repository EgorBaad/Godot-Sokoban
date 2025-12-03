using Godot;
using System;

public partial class MainMenu : CanvasLayer
{
	[Signal] public delegate void ExitGameEventHandler();
	[Signal] public delegate void StartGameEventHandler();

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	private void OnExitButtonPressed()
	{
		EmitSignal(SignalName.ExitGame);
	}

	private void OnPlayButtonPressed()
	{
		EmitSignal(SignalName.StartGame);
	}
}
