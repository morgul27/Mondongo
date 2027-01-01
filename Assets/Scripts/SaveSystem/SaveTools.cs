#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

public static class SaveTools
{
    [MenuItem("Tools/Abrir carpeta de guardados")] //esto crea un menu en Unity
    static void Abrir()
    {
        EditorUtility.RevealInFinder(Application.persistentDataPath);
    }
}
#endif