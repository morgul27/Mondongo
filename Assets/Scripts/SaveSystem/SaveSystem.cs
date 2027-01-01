using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class SaveSystem
{
    public const int NumSlots = 3;

    static string Ruta(int slot)
    {
        return Path.Combine(Application.persistentDataPath, "partida_" + slot + ".json");
    }

    public static bool HayGuardado(int slot) { return File.Exists(Ruta(slot)); }

    // Datos de un slot sin cargar la partida (null si está vacío o dañado)
    public static SaveData LeerInfo(int slot)
    {
        if (!HayGuardado(slot)) return null;
        try { return JsonUtility.FromJson<SaveData>(File.ReadAllText(Ruta(slot))); }
        catch { return null; }
    }

    public static void Guardar(int slot)
    {
        SaveData datos = new SaveData();
        Scene escena = SceneManager.GetActiveScene();
        datos.escena = escena.buildIndex;
        datos.nombreEscena = escena.name;
        datos.fecha = System.DateTime.Now.ToString("dd/MM/yyyy HH:mm");

        GameObject jugador = GameObject.FindWithTag("Player");
        if (jugador != null)
        {
            datos.posX = jugador.transform.position.x;
            datos.posY = jugador.transform.position.y;
        }

        datos.inventario = InventaryPlayer.ObtenerIds();
        datos.recogidos = new List<string>(EstadoMundo.recogidos);
        datos.puertasAbiertas = new List<string>(EstadoMundo.puertasAbiertas);

        File.WriteAllText(Ruta(slot), JsonUtility.ToJson(datos, true));
    }

    public static void Cargar(int slot)
    {
        SaveData datos = LeerInfo(slot);
        if (datos == null) return;

        EstadoMundo.recogidos = new HashSet<string>(datos.recogidos);
        EstadoMundo.puertasAbiertas = new HashSet<string>(datos.puertasAbiertas);
        InventaryPlayer.Restaurar(datos.inventario);

        EstadoMundo.hayPartida = true;
        EstadoMundo.posicionPendiente = new Vector2(datos.posX, datos.posY);
        EstadoMundo.usarPosicion = true;

        Time.timeScale = 1f;
        TransicionEscena.CambiarEscena(datos.escena);
    }

    public static void Borrar(int slot)
    {
        if (File.Exists(Ruta(slot))) File.Delete(Ruta(slot));
    }

    // El slot guardado más recientemente (-1 si no hay ninguno)
    public static int UltimoSlot()
    {
        int mejor = -1;
        System.DateTime fecha = System.DateTime.MinValue;

        for (int i = 0; i < NumSlots; i++)
        {
            if (!HayGuardado(i)) continue;
            System.DateTime t = File.GetLastWriteTime(Ruta(i));
            if (t > fecha) { fecha = t; mejor = i; }
        }
        return mejor;
    }

    public static bool HayAlgunGuardado() { return UltimoSlot() >= 0; }

    public static void CargarUltimo()
    {
        int s = UltimoSlot();
        if (s >= 0) Cargar(s);
    }
}