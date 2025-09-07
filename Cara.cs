using OpenTK.Graphics;
using OpenTK.Graphics.OpenGL;

namespace Tarea4Grafica;

public class Cara : IFigura
{
    public Dictionary<string, Vertice> Vertices { get; set; } = new Dictionary<string, Vertice>();
    public Vertice Centro { get; set; } = new Vertice();
    public Color4 Color { get; set; }

    public Cara() { }

    public Cara(Dictionary<string, Vertice> vertices, Color4 color)
    {
        Vertices = vertices;
        Color = color;
    }

    public void AddVertice(string key, Vertice vertice)
    {
        Vertices.Add(key, vertice);
    }

    public void RemoveVertice(string key)
    {
        Vertices.Remove(key);
    }

    public Vertice GetVertice(string key)
    {
        return Vertices[key];
    }

    public void SetCentro(Vertice centro) 
    {
        this.Centro = centro;
    }

    public void Dibujar()
    {
        GL.Begin(PrimitiveType.Polygon);
        GL.Color4(Color);
        foreach (var vertice in Vertices.Values)
        {
            GL.Vertex3(vertice.X, vertice.Y, vertice.Z);
        }
        GL.End();
    }
}
