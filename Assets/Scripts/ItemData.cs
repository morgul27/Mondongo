using UnityEngine;

[CreateAssetMenu(menuName = "Inventario/Objeto", fileName = "NuevoObjeto")]
public class ItemData : ScriptableObject
{
    public string nombre;
    public Sprite icono;
}
