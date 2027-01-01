using System.Collections.Generic;

[System.Serializable]
public class SaveData
{
    public int escena;
    public string nombreEscena;
    public string fecha;
    public float posX, posY;
    public List<string> inventario = new List<string>();
    public List<string> recogidos = new List<string>();
    public List<string> puertasAbiertas = new List<string>();
}