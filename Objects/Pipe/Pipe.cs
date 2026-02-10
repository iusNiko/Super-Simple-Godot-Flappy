using Godot;
using System;

public partial class Pipe : StaticBody2D
{
    [Export] public Vector2 Velocity = new(-100f, 0);

    public override void _Process(double delta)
    {
        Translate(Velocity * (float) delta);
        if(GlobalPosition.X < -30)
        {
            QueueFree();
        }
    }

}
