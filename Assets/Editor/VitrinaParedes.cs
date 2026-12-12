using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public class VitrinaParedes
{
    [MenuItem("Instalacion/Vitrina de paredes")]
    public static void Crear()
    {
        EditorSceneManager.SaveOpenScenes();
        var escena = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

        string[] guids = AssetDatabase.FindAssets("t:Prefab", new[] { "Assets/Sci-Fi Styled Modular Pack/Prefabs/Walls" });
        List<string> rutas = new List<string>();
        foreach (string g in guids) rutas.Add(AssetDatabase.GUIDToAssetPath(g));
        rutas.Sort();

        int columnas = 6;
        float paso = 7f;
        Bounds caja = new Bounds(Vector3.zero, Vector3.zero);
        for (int i = 0; i < rutas.Count; i++)
        {
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(rutas[i]);
            GameObject obj = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            int fila = i / columnas;
            int col = i % columnas;
            obj.transform.position = new Vector3(col * paso, 0f, -fila * 9f);
            obj.transform.rotation = Quaternion.identity;

            GameObject et = new GameObject("Nombre " + prefab.name);
            et.transform.position = obj.transform.position + new Vector3(0f, -0.3f, -2.5f);
            et.transform.rotation = Quaternion.Euler(60f, 0f, 0f);
            TextMesh tm = et.AddComponent<TextMesh>();
            tm.text = prefab.name;
            tm.fontSize = 40;
            tm.characterSize = 0.12f;
            tm.anchor = TextAnchor.UpperCenter;
            tm.color = Color.yellow;
        }

        Light luz = Object.FindFirstObjectByType<Light>();
        if (luz != null) luz.transform.rotation = Quaternion.Euler(35f, 160f, 0f);

        EditorSceneManager.SaveScene(escena, "Assets/Scenes/VitrinaParedes.unity");

        SceneView vista = SceneView.lastActiveSceneView;
        if (vista != null)
        {
            vista.pivot = new Vector3(17.5f, 0f, -13f);
            vista.rotation = Quaternion.Euler(50f, 0f, 0f);
            vista.size = 22f;
            vista.Repaint();
        }
        Debug.Log("Vitrina lista: " + rutas.Count + " paredes");
    }
}
