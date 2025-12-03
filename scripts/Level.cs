using Godot;
using System;

public partial class Level : Node2D
{
	[Export] public int _TargetsQuantity = 0;
	[Export] public PackedScene _NextLevel { get; set; }
	[Export] public int _MinSteps = 0;

	private int _Steps = 0;
	private int _StarRating = 0;
	private int _TargetsReached = 0;

	[Signal] public delegate void AllTargetsReachedEventHandler();
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		PauseMenu pauseMenu = GetNode<PauseMenu>("PauseMenu");
		pauseMenu.Connect(PauseMenu.SignalName.QuitToMain, Callable.From(QuitToMain), (uint)ConnectFlags.Persist);
		pauseMenu.Connect(PauseMenu.SignalName.RestartLevel, Callable.From(RestartLevel), (uint)ConnectFlags.Persist);
		pauseMenu.Connect(PauseMenu.SignalName.ResumeGame, Callable.From(ResumeGame), (uint)ConnectFlags.Persist);

		LevelCompleteView levelCompleteView = GetNode<LevelCompleteView>("LevelCompleteView");
		levelCompleteView.Connect(LevelCompleteView.SignalName.RestartLevel, Callable.From(RestartLevel), (uint)ConnectFlags.Persist);
		levelCompleteView.Connect(LevelCompleteView.SignalName.NextLevel, Callable.From(NextLevel), (uint)ConnectFlags.Persist);
		levelCompleteView.Connect(LevelCompleteView.SignalName.QuitToMain, Callable.From(QuitToMain), (uint)ConnectFlags.Persist);
	}

	// Called every frame. 'delta' is the elapsed timState since the previous frame.
	public override void _Process(double delta)
	{
		if (Input.IsActionJustPressed("menu"))
		{
			GetNode<PauseMenu>("PauseMenu").Visible = true;
			DisablePlayer();
		}

		if (Input.IsActionJustPressed("restart"))
		{
			RestartLevel();
		}
	}

	private void OnTargetReached()
	{
		_TargetsReached++;
		if (_TargetsReached == _TargetsQuantity)
		{
			LevelComplete();
		}
	}

	private void LevelComplete()
	{
		EmitSignal(SignalName.AllTargetsReached);
		DisablePlayer();
		
		if (_Steps <= _MinSteps)
		{
			_StarRating = 3;
		}
		else if (_Steps > _MinSteps &&_Steps < _MinSteps * 1.5)
		{
			_StarRating = 2;
		}
		else
		{
			_StarRating = 1;
		}

		GD.Print("Star rating = " + _StarRating + "; Steps = " + _Steps + "; Min steps = " + _MinSteps);

		LevelCompleteView levelCompleteView = GetNode<LevelCompleteView>("LevelCompleteView");
		levelCompleteView.Visible = true;
		levelCompleteView.SetStarRating(_StarRating);
	}

	private void OnTargetEmptied()
	{
		_TargetsReached--;
	}

	public void DisablePlayer()
	{
		Player player = GetNodeOrNull<Player>("LevelContent/Player");
		if (player != null)
			player.Disable();
	}

	public void EnablePlayer()
	{
		Player player = GetNodeOrNull<Player>("LevelContent/Player");
		if (player != null)
			player.Enable();
	}

	private void QuitToMain()
	{
		GetTree().ChangeSceneToFile(GlobalGameParams.scenes["Main"]);
	}

	private void ResumeGame()
	{
		EnablePlayer();
		GetNode<PauseMenu>("PauseMenu").Visible = false;
	}

	private void RestartLevel()
	{
		GetTree().ReloadCurrentScene();
	}

	private void NextLevel()
	{
		GetTree().ChangeSceneToPacked(_NextLevel);
	}

	private void OnPlayerStepPerformed()
	{
		_Steps++;
		GetNode<Hud>("HUD").SetSteps(_Steps);
	}
}
