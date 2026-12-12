using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

public static class ArmarEscenario
{
    const string Base = "Assets/Sci-Fi Styled Modular Pack/Prefabs/";
    const float SueloY = 0.25f;
    const float AltoPared = 5.5f;
    const float TechoY = 5.75f;

    static Transform raiz;
    static int contador;
    static readonly string[] paredes = { "Walls/Simple/blank_wall_A", "Walls/Simple/decorative_wall_E", "Walls/Simple/decorative_wall_F", "Walls/Simple/decorative_wall_G", "Walls/Simple/decorative_wall_H", "Walls/Simple/blank_wall_B", "Walls/Simple/decorative_wall_E", "Walls/Simple/decorative_wall_G" };

    [MenuItem("Instalacion/Armar escenario sci-fi")]
    public static void Armar()
    {
        GameObject viejo = GameObject.Find("Escenario");
        if (viejo != null) Object.DestroyImmediate(viejo);
        raiz = new GameObject("Escenario").transform;
        contador = 0;
        CorregirHojas();

        Transform nivel = GameObject.Find("Nivel").transform;
        foreach (Transform t in nivel.GetComponentsInChildren<Transform>(true))
        {
            string n = t.name;
            if (n.StartsWith("Pared") || n.StartsWith("AlaPared")) Pared(t);
            else if (n == "SueloAla") Piso(t);
            else if (n.StartsWith("Mesa") || n.StartsWith("AlaMesa")) Planta(t);
        }
        Piso(GameObject.Find("Suelo").transform);
        Muebles();
        OcultarCubos();
        Optimizar();

        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        EditorSceneManager.SaveOpenScenes();
        Debug.Log("Escenario armado");
    }

    static void CorregirHojas()
    {
        Material m = AssetDatabase.LoadAssetAtPath<Material>("Assets/Sci-Fi Styled Modular Pack/Materials/nature_leaves.mat");
        Shader lit = Shader.Find("Universal Render Pipeline/Lit");
        if (m == null || lit == null) return;
        Texture tex = m.HasProperty("_MainTex") ? m.GetTexture("_MainTex") : null;
        m.shader = lit;
        if (tex != null) m.SetTexture("_BaseMap", tex);
        m.SetColor("_BaseColor", Color.white);
        m.SetFloat("_AlphaClip", 1f);
        m.SetFloat("_Cutoff", 0.5f);
        m.SetFloat("_Cull", 0f);
        m.EnableKeyword("_ALPHATEST_ON");
        m.renderQueue = 2450;
        EditorUtility.SetDirty(m);
        AssetDatabase.SaveAssets();
    }

    static GameObject Poner(string ruta, Vector3 pos, Quaternion rot, Vector3 escala, Transform padre, bool conColision)
    {
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(Base + ruta + ".prefab");
        if (prefab == null) { Debug.LogWarning("Falta " + ruta); return null; }
        GameObject o = Object.Instantiate(prefab);
        o.name = prefab.name;
        o.transform.SetParent(padre, false);
        o.transform.position = pos;
        o.transform.rotation = rot;
        o.transform.localScale = escala;
        foreach (Light luz in o.GetComponentsInChildren<Light>(true)) Object.DestroyImmediate(luz);
        if (!conColision)
            foreach (Collider c in o.GetComponentsInChildren<Collider>(true)) Object.DestroyImmediate(c);
        return o;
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

    static Vector3 Interior(string nombre)
    {
        if (nombre == "ParedSur") return Vector3.forward;
        if (nombre == "ParedOeste" || nombre == "AlaParedOeste") return Vector3.right;
        if (nombre == "ParedEste" || nombre == "AlaParedEste") return Vector3.left;
        if (nombre == "AlaParedNorte") return Vector3.back;
        return Vector3.zero;
    }

    static void Pared(Transform t)
    {
        Collider c = t.GetComponent<Collider>();
        if (c == null) return;
        Bounds b = c.bounds;
        bool alX = b.size.x > b.size.z;
        float largo = alX ? b.size.x : b.size.z;
        int n = Mathf.Max(1, Mathf.RoundToInt(largo / 4f));
        float paso = largo / n;
        Vector3 dentro = Interior(t.name);
        bool exterior = dentro != Vector3.zero;
        Quaternion rot = alX ? Quaternion.identity : Quaternion.Euler(0, 90, 0);
        if (exterior) rot = Quaternion.LookRotation(dentro);
        Transform g = Grupo("Paredes");
        float inicio = (alX ? b.min.x : b.min.z) + paso / 2f;
        Vector3 centro = b.center;
        int semilla = Mathf.Abs(Mathf.RoundToInt(centro.x * 7 + centro.z * 13));
        for (int i = 0; i < n; i++)
        {
            float d = inicio + i * paso;
            Vector3 pos = alX ? new Vector3(d, SueloY, centro.z) : new Vector3(centro.x, SueloY, d);
            bool ventana = exterior && n >= 3 && i % 3 == 1;
            string baja = ventana ? "Windows/window_small" : paredes[(semilla + i) % paredes.Length];
            Poner(baja, pos, rot, new Vector3(paso / 4f, 1f, 1f), g, false);
            Vector3 posAlta = pos + Vector3.up * 4f;
            Poner("Walls/Simple/blank_wall_C", posAlta, rot, new Vector3(paso / 4f, (AltoPared - 4f) / 4f, 1f), g, false);
            if (exterior && i > 0)
            {
                float j = d - paso / 2f;
                Vector3 pc = alX ? new Vector3(j, SueloY, centro.z) : new Vector3(centro.x, SueloY, j);
                Poner("Decorative elements/Column/column_middle", pc + dentro * 0.35f, rot, new Vector3(1f, AltoPared / 4f, 1f), Grupo("Columnas"), false);
            }
        }
    }

    static void Piso(Transform t)
    {
        Collider c = t.GetComponent<Collider>();
        if (c == null) return;
        Bounds b = c.bounds;
        int nx = Mathf.Max(1, Mathf.RoundToInt(b.size.x / 4f));
        int nz = Mathf.Max(1, Mathf.RoundToInt(b.size.z / 4f));
        float px = b.size.x / nx, pz = b.size.z / nz;
        Transform gp = Grupo("Pisos");
        Transform gt = Grupo("Techos");
        Transform gl = Grupo("Luces");
        for (int i = 0; i < nx; i++)
            for (int k = 0; k < nz; k++)
            {
                float x = b.min.x + px * (i + 0.5f), z = b.min.z + pz * (k + 0.5f);
                string tipo = (i + k) % 2 == 0 ? "Floors/floor_2" : "Floors/floor_2_no_lattice";
                Poner(tipo, new Vector3(x, SueloY - 0.2f, z), Quaternion.identity, new Vector3(px / 4f, 1f, pz / 4f), gp, false);
                Poner("Floors/floor_6", new Vector3(x, TechoY, z), Quaternion.Euler(180, 0, 0), new Vector3(px / 4f, 1f, pz / 4f), gt, false);
                if ((i + k) % 2 == 0)
                {
                    Poner("Lights/light_celing_1", new Vector3(x, TechoY - 0.15f, z), Quaternion.Euler(0, 90, 0), new Vector3(1f, 1f, 1f), gl, false);
                    if (contador++ % 4 == 0) Foco(new Vector3(x, TechoY - 1.2f, z), gl);
                }
            }
    }

    static void Foco(Vector3 pos, Transform padre)
    {
        GameObject o = new GameObject("Foco");
        o.transform.SetParent(padre, false);
        o.transform.position = pos;
        Light l = o.AddComponent<Light>();
        l.type = LightType.Point;
        l.color = new Color(0.75f, 0.9f, 1f);
        l.intensity = 2.5f;
        l.range = 10f;
        l.shadows = LightShadows.None;
    }

    static void Planta(Transform t)
    {
        Collider c = t.GetComponent<Collider>();
        if (c == null) return;
        Poner("Decorative elements/decorative_plant_desk", new Vector3(c.bounds.center.x, c.bounds.max.y, c.bounds.center.z), Quaternion.Euler(0, 37, 0), Vector3.one, Grupo("Decoracion"), false);
    }

    static void Mueble(string ruta, Vector3 punto, Vector3 dentro)
    {
        GameObject o = Poner(ruta, punto + dentro * 0.15f, Quaternion.LookRotation(dentro), Vector3.one, Grupo("Muebles"), false);
        if (o == null) return;
        Renderer[] dibujos = o.GetComponentsInChildren<Renderer>();
        if (dibujos.Length == 0) return;
        Bounds b = dibujos[0].bounds;
        foreach (Renderer r in dibujos) b.Encapsulate(r.bounds);
        BoxCollider caja = o.AddComponent<BoxCollider>();
        caja.center = o.transform.InverseTransformPoint(b.center);
        Vector3 tam = o.transform.InverseTransformVector(b.size);
        caja.size = new Vector3(Mathf.Abs(tam.x), Mathf.Abs(tam.y), Mathf.Abs(tam.z));
    }

    static void Muebles()
    {
        float y = SueloY;
        Vector3 f = Vector3.forward, r = Vector3.right, l = Vector3.left, a = Vector3.back;
        string est = "Decorative elements/shelf", pq = "Decorative elements/shelf_small", pc = "Decorative elements/computer_station", mq = "Machines/vending_machine", gb = "Decorative elements/cabinet";
        Mueble(est, new Vector3(-7.5f, y, -10f), f);
        Mueble(pc, new Vector3(-1.5f, y, -10f), f);
        Mueble(pq, new Vector3(1.5f, y, -10f), f);
        Mueble(mq, new Vector3(5.5f, y, -10f), f);
        Mueble(pc, new Vector3(-10f, y, -5.5f), r);
        Mueble(est, new Vector3(-10f, y, 4.5f), r);
        Mueble(gb, new Vector3(-10f, y, 8f), r);
        Mueble(est, new Vector3(10f, y, -5f), l);
        Mueble(mq, new Vector3(10f, y, -1.5f), l);
        Mueble(est, new Vector3(10f, y, 7f), l);
        Mueble(est, new Vector3(-18f, y, 13f), r);
        Mueble(pc, new Vector3(-18f, y, 21f), r);
        Mueble(est, new Vector3(-18f, y, 27f), r);
        Mueble(gb, new Vector3(-18f, y, 35f), r);
        Mueble(est, new Vector3(18f, y, 13f), l);
        Mueble(pc, new Vector3(18f, y, 20f), l);
        Mueble(mq, new Vector3(18f, y, 28f), l);
        Mueble(est, new Vector3(18f, y, 34f), l);
        Mueble(est, new Vector3(-6f, y, 40f), a);
        Mueble(pc, new Vector3(0f, y, 40f), a);
        Mueble(pq, new Vector3(6f, y, 40f), a);
    }

    static void Optimizar()
    {
        foreach (Transform t in raiz.GetComponentsInChildren<Transform>(true))
        {
            if (t.GetComponent<Light>() == null) GameObjectUtility.SetStaticEditorFlags(t.gameObject, StaticEditorFlags.BatchingStatic);
            Renderer r = t.GetComponent<Renderer>();
            if (r != null) r.shadowCastingMode = ShadowCastingMode.Off;
        }
    }

    static void OcultarCubos()
    {
        string[] sombra = { "Suelo", "SueloAla", "techo1", "techo2" };
        foreach (Transform t in GameObject.Find("Nivel").GetComponentsInChildren<Transform>(true))
        {
            string n = t.name;
            if (n.StartsWith("Pared") || n.StartsWith("AlaPared") || System.Array.IndexOf(sombra, n) >= 0)
                Sombra(t);
        }
        Sombra(GameObject.Find("Suelo").transform);
        Sombra(GameObject.Find("techo1").transform);
    }

    static void Sombra(Transform t)
    {
        Renderer r = t.GetComponent<Renderer>();
        if (r != null) r.shadowCastingMode = ShadowCastingMode.ShadowsOnly;
    }
}
