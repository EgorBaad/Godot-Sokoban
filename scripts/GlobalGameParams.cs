using Godot;
using System;
using System.Collections.Generic;

public static class GlobalGameParams
{
    public static bool _GameStarted = false;

    public static readonly Dictionary<string, string> scenes = new Dictionary<string, string>
        {
            {"Main", "res://scenes/main.tscn"},
            {"Level_1", "res://scenes/level_1.tscn"}
        };
}