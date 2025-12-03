using Godot;
using System;

public partial class LevelCompleteView : CanvasLayer
{
	[Signal] public delegate void NextLevelEventHandler();
	[Signal] public delegate void RestartLevelEventHandler();
	[Signal] public delegate void QuitToMainEventHandler();

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	private void OnNextLevelButtonPressed()
	{
		EmitSignal(SignalName.NextLevel);
	}


	private void OnRestartButtonPressed()
	{
		EmitSignal(SignalName.RestartLevel);
	}

	private void OnQuitButtonPressed()
	{
		EmitSignal(SignalName.QuitToMain);
	}

	private SignalAwaiter ShootStar(Sprite2D star)
	{
		var tween = GetTree().CreateTween();
		tween.TweenProperty(star, "scale", new Vector2(x: 5, y: 5), 1f).SetTrans(Tween.TransitionType.Spring);

		return ToSignal(tween, Tween.SignalName.Finished);
	}

	public async void SetStarRating(int starRating)
	{
		if (starRating > 0)
		{
			Sprite2D star1 = GetNode<Sprite2D>("Star1");
			star1.Visible = true;

			await ShootStar(star1);

			if (starRating > 1)
			{
				Sprite2D star2 = GetNode<Sprite2D>("Star2");
				star2.Visible = true;

				await ShootStar(star2);

				if (starRating > 2)
				{
					Sprite2D star3 = GetNode<Sprite2D>("Star3");
					star3.Visible = true;

					await ShootStar(star3);
				}
			}
		}
	}
}
