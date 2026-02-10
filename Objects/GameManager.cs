using Godot;
using System;

public partial class GameManager : Node
{
    public static GameManager Instance;
    double PipeTimerTime = 2d;
    float PipeGap = 0.3f;
    PackedScene PipeScene;
    Node2D MainNode;
    Timer PipeTimer;
    RandomNumberGenerator RNG;

    public override void _Ready()
    {
        Instance = this;
        ProcessMode = ProcessModeEnum.Always;
        RNG = new();
        RNG.Randomize();
        PipeScene = ResourceLoader.Load<PackedScene>("res://Objects/Pipe/Pipe.tscn");
        MainNode = GetNode<Node2D>("/root/Main");
        PipeTimer = new();
        MainNode.AddChild(PipeTimer);
        PipeTimer.Timeout += PipeTimerTimeout;
        PipeTimer.Start(PipeTimerTime);
        GetTree().Paused = true;
    }

    public override void _Process(double delta)
    {
        if(GetTree().Paused && Input.IsActionJustPressed("flap"))
        {
            GetTree().Paused = false;
        }
    }

    public void PipeTimerTimeout()
    {
        Vector2 PipePos = GetViewport().GetVisibleRect().Size;
        Pipe pipe = PipeScene.Instantiate<Pipe>();
        pipe.AddToGroup("pipes");
        MainNode.AddChild(pipe);
        float PipeOffsetY = RNG.RandfRange(PipePos.Y - PipePos.Y * PipeGap * 2, PipePos.Y);
        pipe.Position = new Vector2(PipePos.X + 60, PipeOffsetY);
        
        Pipe pipe2 = PipeScene.Instantiate<Pipe>();
        pipe2.AddToGroup("pipes");
        MainNode.AddChild(pipe2);
        pipe2.Position = new Vector2(PipePos.X + 84, pipe.Position.Y - PipeGap * PipePos.Y);
        pipe2.RotationDegrees = 180;
    }

    public void OnGameOver()
    {
        foreach(Pipe p in GetTree().GetNodesInGroup("pipes"))
        {
            p.Free();
        }
        GetTree().Paused = true;
    }
}
