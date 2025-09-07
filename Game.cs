using OpenTK;
using OpenTK.Graphics;
using OpenTK.Graphics.OpenGL;
using OpenTK.Input;
using Tarea4Grafica.Controles;
using Tarea4Grafica.Serializacion;

namespace Tarea4Grafica;

public class Game : GameWindow
{
    private Camara camara = null!;
    private MouseState _lastMouseState;
    private Objeto computadora = new();
    
    public Game() : base(1000, 1000, GraphicsMode.Default, "Tarea 4 Gráfica")
    {
        
    }
    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        camara = new Camara(Width, Height);
        GL.Enable(EnableCap.DepthTest);
        Serializador serializador = new Serializador();
        computadora = serializador.Deserializar<Objeto>("compu") ?? throw new InvalidOperationException("No se pudo cargar el objeto desde el archivo JSON.");
        //serializador.Serializar(computadora, "compu");
    }

    protected override void OnRenderFrame(FrameEventArgs args)
    {
        base.OnRenderFrame(args);
        GL.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);
        GL.MatrixMode(MatrixMode.Projection);
        GL.LoadMatrix(ref camara.Proyeccion);
        GL.MatrixMode(MatrixMode.Modelview);
        GL.LoadMatrix(ref camara.Vista);
        computadora.Dibujar();
        SwapBuffers();
    }

    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        GL.Viewport(0, 0, Width, Height);
    }

    protected override void OnUpdateFrame(FrameEventArgs e)
    {
        base.OnUpdateFrame(e);
        camara.ProcesarMouse(Mouse.GetState(), _lastMouseState, (float)e.Time);
        camara.ActualizarMatrices(Width, Height);
        _lastMouseState = Mouse.GetState();
    }
}


/*
    Implementar reflexion, traslacion, rotacion y escalacion
 */
