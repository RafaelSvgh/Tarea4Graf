
using OpenTK.Graphics;

namespace Tarea4Grafica;

public class Parte : IFigura
{
    public Dictionary<string, Cara> Caras { get; set; } = new Dictionary<string, Cara>();
    public Vertice Centro { get; set; } = new Vertice();
    public Color4 Color { get; set; }

    public Parte() { }

    public Parte(Dictionary<string, Cara> caras)
    {
        Caras = caras;
    }

    public void AddCara(string key, Cara cara)
    {
        Caras.Add(key, cara);
    }

    public void RemoveCara(string key)
    {
        Caras.Remove(key);
    }

    public Cara GetCara(string key)
    {
        return Caras[key];
    }

    public void SetCentro(Vertice centro) 
    { 
        this.Centro = centro;
    }

    public void Dibujar()
    {
        foreach (Cara cara in Caras.Values)
        {
            cara.SetCentro(Centro);
            cara.Dibujar();
        }
    }
}
