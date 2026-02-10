using Godot;
using System;

public partial class Flappy : CharacterBody2D
{
    [Export] float GravityForce = 3f;
    [Export] float FlapForce = -1.5f;
    [Export] float RotationSpeedDegrees = 90f;
    [Export] float RotationOnFlapDegrees = 90f;
    public Vector2 StartPos;

    public override void _Ready()
    {
        StartPos = GlobalPosition;
    }

    void GameOver()
    {
        GlobalPosition = StartPos;
        RotationDegrees = 0;
        GameManager.Instance.OnGameOver();
    }

    public override void _Process(double delta)
    {
        Vector2 vel = Velocity;
        vel.Y += GravityForce * (float)delta;
        if(Input.IsActionJustPressed("flap"))
        {
            RotationDegrees -= RotationOnFlapDegrees;
            vel.Y = FlapForce;
        }
        Velocity = vel;
        Translate(Velocity);

        RotationDegrees += RotationSpeedDegrees * (float) delta;
        
        RotationDegrees = Math.Clamp(RotationDegrees, -90, 90);

        if(TestMove(GlobalTransform, Vector2.Zero))
        {
            GameOver();
        }

        if(GlobalPosition.Y > GetViewport().GetVisibleRect().Size.Y + 30)
        {
            GameOver();
        }

        if(GlobalPosition.Y < -30)
        {
            GameOver();
        }
    }


}
