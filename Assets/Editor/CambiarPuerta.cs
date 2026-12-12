using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

public static class CambiarPuerta
{
    const string Base = "Assets/Sci-Fi Styled Modular Pack/";

    [MenuItem("Instalacion/Cambiar puerta")]
    public static void Cambiar()
    {
        if (GameObject.Find("PuertaPack") != null) { Debug.LogWarning("La puerta nueva ya existe"); return; }
        GameObject cubo = GameObject.Find("PuertaEmergencia");
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(Base + "Prefabs/Doors/door_3.prefab");
        if (cubo == null || prefab == null) { Debug.LogError("Falta la puerta o el prefab"); return; }

        // puerta del pack
        GameObject puerta = Object.Instantiate(prefab);
        puerta.name = "PuertaPack";
        puerta.transform.SetParent(cubo.transform.parent, true);
        foreach (Light l in puerta.GetComponentsInChildren<Light>(true)) Object.DestroyImmediate(l);
        puerta.transform.position = Vector3.zero;
        puerta.transform.rotation = Quaternion.identity;

        // pose cerrada
        AnimationClip cerrada = AssetDatabase.LoadAssetAtPath<AnimationClip>(Base + "Animations/door_3_closed.anim");
        if (cerrada != null) cerrada.SampleAnimation(puerta, 0f);

        // ubicar contra el muro
        Bounds b = Medir(puerta);
        float x = cubo.transform.position.x;
        puerta.transform.position += new Vector3(x - b.center.x, 0.25f - b.min.y, 39.70f - b.max.z);
        b = Medir(puerta);
        Debug.Log("Puerta tamaño " + b.size + " centro " + b.center);

        // fondo verde de salida
        Material verde = Mat("Assets/Materiales/SalidaVerde.mat", new Color(0.2f, 1f, 0.4f), 2.5f);
        GameObject fondo = GameObject.CreatePrimitive(PrimitiveType.Cube);
        fondo.name = "FondoSalida";
        Object.DestroyImmediate(fondo.GetComponent<Collider>());
        fondo.transform.SetParent(puerta.transform, true);
        fondo.transform.position = new Vector3(b.center.x, b.center.y, 39.725f);
        fondo.transform.localScale = new Vector3(b.size.x - 0.3f, b.size.y - 0.3f, 0.04f);
        fondo.GetComponent<Renderer>().sharedMaterial = verde;
        fondo.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

        // indicador sobre la puerta
        Material rojo = Mat("Assets/Materiales/IndicadorPuerta.mat", new Color(1f, 0.15f, 0.1f), 3f);
        GameObject ind = GameObject.CreatePrimitive(PrimitiveType.Cube);
        ind.name = "IndicadorPuerta";
        Object.DestroyImmediate(ind.GetComponent<Collider>());
        ind.transform.SetParent(puerta.transform, true);
        ind.transform.position = new Vector3(b.center.x, Mathf.Min(b.max.y + 0.2f, 5.55f), b.min.z - 0.06f);
        ind.transform.localScale = new Vector3(b.size.x * 0.8f, 0.15f, 0.1f);
        ind.GetComponent<Renderer>().sharedMaterial = rojo;
        ind.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

        // el cubo queda como zona de contacto
        cubo.GetComponent<MeshRenderer>().enabled = false;
        cubo.transform.position = b.center;
        cubo.transform.localScale = new Vector3(b.size.x, b.size.y, 0.3f);
        BoxCollider zona = cubo.GetComponent<BoxCollider>();
        zona.size = new Vector3(1f, 1f, 2f);
        zona.center = Vector3.zero;

        // conectar
        Puerta script = cubo.GetComponent<Puerta>();
        Animator animador = null;
        foreach (Animator a in puerta.GetComponentsInChildren<Animator>())
            if (a.runtimeAnimatorController != null) animador = a;
        script.animador = animador;
        script.indicador = ind.GetComponent<Renderer>();
        script.luz = cubo.GetComponent<Light>();
        script.luz.color = script.colorCerrada;
        EditorUtility.SetDirty(script);

        AssetDatabase.SaveAssets();
        EditorSceneManager.MarkSceneDirty(UnityEngine.SceneManagement.SceneManager.GetActiveScene());
        EditorSceneManager.SaveOpenScenes();
        Debug.Log("Puerta nueva lista. Animador: " + (animador != null));
    }

    static Bounds Medir(GameObject o)
    {
        Renderer[] r = o.GetComponentsInChildren<Renderer>();
        Bounds b = r[0].bounds;
        foreach (Renderer x in r) b.Encapsulate(x.bounds);
        return b;
    }

    static Material Mat(string ruta, Color color, float emision)
    {
        Material m = AssetDatabase.LoadAssetAtPath<Material>(ruta);
        if (m == null)
        {
            m = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            AssetDatabase.CreateAsset(m, ruta);
        }
        m.SetColor("_BaseColor", color);
        m.EnableKeyword("_EMISSION");
        m.SetColor("_EmissionColor", color * emision);
        EditorUtility.SetDirty(m);
        return m;
    }
}
