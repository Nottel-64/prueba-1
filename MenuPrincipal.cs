using Godot;
using System;

public partial class MenuPrincipal : Control
{
    public override void _Ready()
    {
        Button BotonJugar = GetNode<Button>("BotonJugar");
        BotonJugar.Pressed += AlPresionarJugar;
    }

    private void AlPresionarJugar()
    {
        GetTree().ChangeSceneToFile("res://main.tscn");
    }
}
