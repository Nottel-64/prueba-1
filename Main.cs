using Godot;
using System;

public partial class Main : Node3D
{
	private int _contador = 0;
	private Label _contadorLabel;
	private MeshInstance3D _poroto;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		// Obtenemos referencias a los nodos hijos por su nombre en la escena
		GetNode<StaticBody3D>("Poroto/StaticBody3D").InputEvent += OnStaticBody3DInputEvent;
		_contadorLabel = GetNode<Label>("CanvasLayer/ContadorLabel");
		_poroto = GetNode<MeshInstance3D>("Poroto");

		ActualizarTexto();
	}

	public override void _Process(double delta)
    {
        // Rotación constante para darle vida en 3D
        _poroto.RotateY((float)delta * 1.2f);
    }

    // Se ejecuta si presionas la barra espaciadora o la acción "ui_accept"
    public override void _UnhandledInput(InputEvent @event)
    {
        if (@event.IsActionPressed("ui_accept"))
        {
            SumarPoroto();
        }
    }

    public void SumarPoroto()
    {
        _contador++;
        ActualizarTexto();

        // Pequeño efecto de "salto" o escala al hacer clic
        var tween = CreateTween();
        tween.TweenProperty(_poroto, "scale", new Vector3(1.15f, 1.15f, 1.15f), 0.05f);
        tween.TweenProperty(_poroto, "scale", Vector3.One, 0.08f);
    }

    private void ActualizarTexto()
    {
        _contadorLabel.Text = $"Porotos: {_contador}";
    }
	private void OnStaticBody3DInputEvent(Node camera, InputEvent @event, Vector3 eventPosition, Vector3 normal, long shapeIdx) 
	{ 
		if (@event is InputEventMouseButton mouseEvent && mouseEvent.Pressed && mouseEvent.ButtonIndex == MouseButton.Left) 
		{ 
			SumarPoroto(); 
		} 
	}
	
}
