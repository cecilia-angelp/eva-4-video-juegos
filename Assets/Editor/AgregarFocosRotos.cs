using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.Collections.Generic;

public static class AgregarFocosRotos
{
    [MenuItem("Instalacion/Agregar focos rotos")]
    public static void Agregar()
    {
        List<Transform> focos = new List<Transform>();
        foreach (Transform t in Object.FindObjectsByType<Transform>(FindObjectsSortMode.None))
            if (t.name.StartsWith("light_celing_1") && !t.parent.name.StartsWith("FocoRotoPivote"))
                focos.Add(t);

        if (focos.Count == 0)
        {
            Debug.LogWarning("No hay focos de techo para usar (o ya están hechos).");
            return;
        }

        // sala principal, ala norte
        Transform sala = Cercano(focos, new Vector3(0f, 0f, 0f));
        Transform norte1 = Cercano(focos, new Vector3(0f, 0f, 20f));
        Transform norte2 = Cercano(focos, new Vector3(0f, 0f, 32f));

        Convertir(sala, 1, 1);
        Convertir(norte1, -1, 1);
        Convertir(norte2, 1, -1);

        EditorSceneManager.MarkSceneDirty(UnityEngine.SceneManagement.SceneManager.GetActiveScene());
        EditorSceneManager.SaveOpenScenes();
        Debug.Log("Focos rotos listos");
    }

    static Transform Cercano(List<Transform> lista, Vector3 punto)
    {
        Transform mejor = null;
        float menor = float.MaxValue;
        foreach (Transform t in lista)
        {
            Vector3 p = t.position;
            float d = (new Vector3(p.x, 0f, p.z) - punto).sqrMagnitude;
            if (d < menor) { menor = d; mejor = t; }
        }
        lista.Remove(mejor);
        return mejor;
    }

    static void Convertir(Transform foco, int signoX, int signoZ)
    {
        if (foco == null) return;

        // medidas
        Renderer[] dibujos = foco.GetComponentsInChildren<Renderer>();
        Bounds b = dibujos[0].bounds;
        foreach (Renderer d in dibujos) b.Encapsulate(d.bounds);

        float x = signoX < 0 ? b.min.x : b.max.x;
        float z = signoZ < 0 ? b.min.z : b.max.z;
        Vector3 esquina = new Vector3(x, b.max.y, z);

        // quitar colisión, luces viejas y estático
        foreach (Collider c in foco.GetComponentsInChildren<Collider>()) Object.DestroyImmediate(c);
        foreach (Light l in foco.GetComponentsInChildren<Light>()) Object.DestroyImmediate(l);
        foreach (Transform t in foco.GetComponentsInChildren<Transform>())
            GameObjectUtility.SetStaticEditorFlags(t.gameObject, 0);

        // pivote en la esquina
        GameObject pivote = new GameObject("FocoRotoPivote");
        pivote.transform.SetParent(foco.parent, true);
        pivote.transform.position = esquina;
        pivote.transform.rotation = Quaternion.identity;
        foco.SetParent(pivote.transform, true);

        // luz chica sin sombras
        GameObject luzObjeto = new GameObject("LuzFoco");
        luzObjeto.transform.SetParent(foco, true);
        luzObjeto.transform.position = b.center + Vector3.down * 0.3f;
        Light luz = luzObjeto.AddComponent<Light>();
        luz.type = LightType.Point;
        luz.color = new Color(0.75f, 0.9f, 1f);
        luz.range = 7f;
        luz.intensity = 1.6f;
        luz.shadows = LightShadows.None;
        luz.lightmapBakeType = LightmapBakeType.Realtime;

        // colgando de la esquina: baja la esquina opuesta
        pivote.transform.rotation = Quaternion.Euler(-signoZ * 22f, 0f, signoX * 28f);
        pivote.AddComponent<FocoRoto>();

        Debug.Log("Foco roto en x " + Mathf.Round(esquina.x) + ", z " + Mathf.Round(esquina.z));
    }
}
