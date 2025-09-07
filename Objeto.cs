using OpenTK.Graphics;

namespace Tarea4Grafica;

public class Objeto : IFigura
{
    public Dictionary<string, Parte> Partes { get; set; } = new Dictionary<string, Parte>();
    public Vertice Centro { get; set; } = new Vertice();
    public Color4 Color { get; set; }

    public Objeto(Dictionary<string, Parte> partes, Vertice centro)
    {
        Partes = partes;
        Centro = centro;
    }
    public Objeto() { }

    public void AddParte(string key, Parte parte)
    {
        Partes.Add(key, parte);
    }

    public void RemoveParte(string key)
    {
        Partes.Remove(key);
    }

    public Parte GetParte(string key)
    {
        return Partes[key];
    }

    public void Dibujar()
    {
        foreach (Parte parte in Partes.Values)
        {
            parte.SetCentro(Centro);
            parte.Dibujar();
        }
    }
}
