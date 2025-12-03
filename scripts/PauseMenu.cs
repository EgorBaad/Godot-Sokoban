using Godot;
using System;

public partial class PauseMenu : CanvasLayer
{
	[Signal] public delegate void ResumeGameEventHandler();
	[Signal] public delegate void QuitToMainEventHandler();
	[Signal] public delegate void RestartLevelEventHandler();
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	private void OnResumeButtonPressed()
	{
		EmitSignal(SignalName.ResumeGame);
	}

	private void OnQuitButtonPressed()
	{
		EmitSignal(SignalName.QuitToMain);
	}

	private void OnRestartButtonPressed()
	{
		EmitSignal(SignalName.RestartLevel);
	}
}
