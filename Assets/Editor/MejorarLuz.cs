using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public static class MejorarLuz
{
    const string Base = "Assets/Sci-Fi Styled Modular Pack/Prefabs/";
    const float SueloY = 0.25f;
    static Transform raiz;

    [MenuItem("Instalacion/Mejorar luz y ambiente")]
    public static void Mejorar()
    {
        GameObject viejo = GameObject.Find("EscenarioLuz");
        if (viejo != null) Object.DestroyImmediate(viejo);
        raiz = new GameObject("EscenarioLuz").transform;

        // ambiente
        RenderSettings.ambientMode = AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = new Color(0.75f, 0.85f, 1f);
        RenderSettings.ambientEquatorColor = new Color(0.55f, 0.65f, 0.85f);
        RenderSettings.ambientGroundColor = new Color(0.3f, 0.35f, 0.5f);
        RenderSettings.ambientIntensity = 1f;

        Brillo();
        LucesTecho();
        Postes();
        Plantas();
        Reflejos();
        Sondas();
        Estaticos();
        Ajustes();

        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        EditorSceneManager.SaveOpenScenes();
        Debug.Log("Luz y ambiente listos");
    }

    static void Brillo()
    {
        Volume v = Object.FindFirstObjectByType<Volume>();
        if (v == null || v.sharedProfile == null) return;
        if (v.sharedProfile.TryGet(out Bloom b))
        {
            b.threshold.Override(0.8f);
            b.intensity.Override(1.1f);
            b.scatter.Override(0.65f);
            b.tint.Override(new Color(0.8f, 0.92f, 1f));
            EditorUtility.SetDirty(v.sharedProfile);
            AssetDatabase.SaveAssets();
        }
    }

    static Transform Grupo(string nombre)
    {
        Transform g = raiz.Find(nombre);
        if (g == null)
        {
            g = new GameObject(nombre).transform;
            g.SetParent(raiz, false);
        }
        return g;
    }

    static GameObject Poner(string ruta, Vector3 pos, Quaternion rot, Transform padre)
    {
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(Base + ruta + ".prefab");
        if (prefab == null) { Debug.LogWarning("Falta " + ruta); return null; }
        GameObject o = Object.Instantiate(prefab);
        o.name = prefab.name;
        o.transform.SetParent(padre, false);
        o.transform.position = pos;
        o.transform.rotation = rot;
        foreach (Light l in o.GetComponentsInChildren<Light>(true)) Object.DestroyImmediate(l);
        foreach (Collider c in o.GetComponentsInChildren<Collider>(true)) Object.DestroyImmediate(c);
        foreach (Renderer r in o.GetComponentsInChildren<Renderer>(true)) r.shadowCastingMode = ShadowCastingMode.Off;
        return o;
    }

    static void LucesTecho()
    {
        GameObject esc = GameObject.Find("Escenario");
        if (esc == null) return;
        Transform luces = esc.transform.Find("Luces");
        if (luces == null) return;
        List<Transform> lista = new List<Transform>();
        foreach (Transform t in luces)
        {
            if (t.name == "Foco") lista.Add(t);
        }
        foreach (Transform t in lista) Object.DestroyImmediate(t.gameObject);

        Transform g = Grupo("LucesHorneadas");
        foreach (Transform t in luces)
        {
            if (!t.name.StartsWith("light_celing")) continue;
            GameObject o = new GameObject("LuzHorneada");
            o.transform.SetParent(g, false);
            o.transform.position = t.position + Vector3.down * 1f;
            Light l = o.AddComponent<Light>();
            l.type = LightType.Point;
            l.color = new Color(0.8f, 0.92f, 1f);
            l.intensity = 2.5f;
            l.range = 9f;
            l.lightmapBakeType = LightmapBakeType.Baked;
            l.shadows = LightShadows.Soft;
        }
    }

    static void Poste(Vector3 punto, Vector3 dentro)
    {
        Poner("Lights/light_wall_1_blue", new Vector3(punto.x, SueloY, punto.z) + dentro * 0.15f, Quaternion.LookRotation(dentro), Grupo("Postes"));
        GameObject o = new GameObject("LuzAzul");
        o.transform.SetParent(Grupo("LucesHorneadas"), false);
        o.transform.position = new Vector3(punto.x, 1.6f, punto.z) + dentro * 0.8f;
        Light l = o.AddComponent<Light>();
        l.type = LightType.Point;
        l.color = new Color(0.25f, 0.65f, 1f);
        l.intensity = 3f;
        l.range = 6f;
        l.lightmapBakeType = LightmapBakeType.Baked;
        l.shadows = LightShadows.None;
    }

    static void Postes()
    {
        Vector3 r = Vector3.right, l = Vector3.left;
        float[] oeste = { -8.5f, -1f, 1.5f };
        foreach (float z in oeste) Poste(new Vector3(-10f, 0, z), r);
        float[] este = { -8.5f, 5f, 8.5f };
        foreach (float z in este) Poste(new Vector3(10f, 0, z), l);
        float[] ow = { 11.5f, 24f, 38f };
        foreach (float z in ow) Poste(new Vector3(-18f, 0, z), r);
        float[] ew = { 17f, 31f, 38f };
        foreach (float z in ew) Poste(new Vector3(18f, 0, z), l);
    }

    static void Plantas()
    {
        Vector3[] sitios =
        {
            new Vector3(-9f, 0, -9f), new Vector3(9f, 0, -9f), new Vector3(9f, 0, 9f), new Vector3(-9f, 0, 9f),
            new Vector3(-17f, 0, 11f), new Vector3(17f, 0, 11f), new Vector3(17f, 0, 39f), new Vector3(-17f, 0, 22f), new Vector3(17f, 0, 22f)
        };
        for (int i = 0; i < sitios.Length; i++)
        {
            string tipo = i % 2 == 0 ? "Decorative elements/decorative_plant" : "Decorative elements/decorative_plant_small";
            GameObject o = Poner(tipo, sitios[i], Quaternion.Euler(0, i * 53, 0), Grupo("Plantas"));
            if (o == null) continue;
            Renderer[] d = o.GetComponentsInChildren<Renderer>();
            if (d.Length == 0) continue;
            Bounds b = d[0].bounds;
            foreach (Renderer r in d) b.Encapsulate(r.bounds);
            o.transform.position += Vector3.up * (SueloY - b.min.y);
        }
    }

    static void Reflejo(string nombre, Vector3 centro, Vector3 tam)
    {
        GameObject o = new GameObject(nombre);
        o.transform.SetParent(Grupo("Reflejos"), false);
        o.transform.position = centro;
        ReflectionProbe p = o.AddComponent<ReflectionProbe>();
        p.mode = ReflectionProbeMode.Baked;
        p.size = tam;
        p.boxProjection = true;
        p.resolution = 128;
    }

    static void Reflejos()
    {
        Reflejo("ReflejoSala", new Vector3(0, 3f, 0), new Vector3(20f, 5.5f, 20f));
        Reflejo("ReflejoAla", new Vector3(0, 3f, 25f), new Vector3(36f, 5.5f, 30f));
    }

    static void Sondas()
    {
        GameObject o = new GameObject("SondasLuz");
        o.transform.SetParent(raiz, false);
        LightProbeGroup g = o.AddComponent<LightProbeGroup>();
        List<Vector3> p = new List<Vector3>();
        for (float x = -9f; x <= 9f; x += 3f)
            for (float z = -9f; z <= 9f; z += 3f) p.Add(new Vector3(x, 1.5f, z));
        for (float x = -17f; x <= 17f; x += 3.4f)
            for (float z = 11f; z <= 39f; z += 3.5f) p.Add(new Vector3(x, 1.5f, z));
        g.probePositions = p.ToArray();
    }

    static void Estaticos()
    {
        StaticEditorFlags flags = StaticEditorFlags.ContributeGI | StaticEditorFlags.BatchingStatic | StaticEditorFlags.ReflectionProbeStatic;
        string[] nombres = { "Escenario", "EscenarioLuz" };
        foreach (string n in nombres)
        {
            GameObject g = GameObject.Find(n);
            if (g == null) continue;
            foreach (Transform t in g.GetComponentsInChildren<Transform>(true))
            {
                if (t.GetComponent<Light>() != null || t.GetComponent<LightProbeGroup>() != null || t.GetComponent<ReflectionProbe>() != null) continue;
                GameObjectUtility.SetStaticEditorFlags(t.gameObject, flags);
            }
        }
        GameObject sol = GameObject.Find("Luz Direccional");
        if (sol != null)
        {
            Light l = sol.GetComponent<Light>();
            if (l != null) l.shadows = LightShadows.None;
        }
    }

    static void Ajustes()
    {
        LightingSettings ls = new LightingSettings();
        ls.lightmapper = LightingSettings.Lightmapper.ProgressiveCPU;
        ls.directSampleCount = 32;
        ls.indirectSampleCount = 64;
        ls.environmentSampleCount = 64;
        ls.maxBounces = 2;
        ls.lightmapResolution = 14f;
        ls.lightmapMaxSize = 2048;
        ls.bakedGI = true;
        ls.realtimeGI = false;
        AssetDatabase.DeleteAsset("Assets/Settings/AjustesLuz.lighting");
        AssetDatabase.CreateAsset(ls, "Assets/Settings/AjustesLuz.lighting");
        Lightmapping.lightingSettings = ls;
    }

    [MenuItem("Instalacion/Hornear luz")]
    public static void Hornear()
    {
        Lightmapping.bakeCompleted -= Listo;
        Lightmapping.bakeCompleted += Listo;
        Lightmapping.BakeAsync();
        Debug.Log("Horneando luz");
    }

    static void Listo()
    {
        Lightmapping.bakeCompleted -= Listo;
        Debug.Log("Luz horneada");
        EditorSceneManager.SaveOpenScenes();
    }
}
