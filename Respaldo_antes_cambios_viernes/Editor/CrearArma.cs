using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

// Herramienta del editor: reemplaza el brazo con escáner por un arma espacial.
// Menú: Instalacion > Crear arma (se puede ejecutar varias veces)
public static class CrearArma
{
    [MenuItem("Instalacion/Crear arma")]
    public static void Crear()
    {
        GameObject camaraObjeto = GameObject.Find("Camara Principal");
        if (camaraObjeto == null)
        {
            Debug.LogError("No encuentro Camara Principal. Abre SampleScene.");
            return;
        }
        Transform camara = camaraObjeto.transform;

        // limpieza: brazo viejo y arma anterior
        foreach (string nombre in new[] { "Brazo", "Guante", "Escaner", "PantallaEscaner", "Arma" })
        {
            Transform viejo = camara.Find(nombre);
            if (viejo != null) Object.DestroyImmediate(viejo.gameObject);
        }

        // materiales (los tuyos)
        Material metalGris = AssetDatabase.LoadAssetAtPath<Material>("Assets/Texturas/Materials/metal2.mat");
        Material metalAzul = AssetDatabase.LoadAssetAtPath<Material>("Assets/Texturas/Materials/metalazul1.mat");
        Material brillo = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materiales/Visor.mat");
        Texture2D fotoCelda = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Texturas/Célula de energía cian futurista.png");
        if (metalGris == null || metalAzul == null || brillo == null || fotoCelda == null)
        {
            Debug.LogError("Faltan materiales o texturas (metal2, metalazul1, Visor o la celda cian).");
            return;
        }
        Material matCelda = CrearMaterialCelda(fotoCelda);

        // arma (hija de la cámara)
        GameObject arma = new GameObject("Arma");
        arma.transform.SetParent(camara, false);
        arma.transform.localPosition = new Vector3(0.24f, -0.21f, 0.42f);
        arma.transform.localRotation = Quaternion.Euler(0f, -2f, 0f);

        Transform a = arma.transform;
        Pieza(PrimitiveType.Cube, "Cuerpo", a, new Vector3(0f, 0f, 0.1f), new Vector3(0.11f, 0.12f, 0.46f), Vector3.zero, metalGris);
        Pieza(PrimitiveType.Cube, "Culata", a, new Vector3(0f, -0.015f, -0.2f), new Vector3(0.085f, 0.1f, 0.18f), Vector3.zero, metalAzul);
        Pieza(PrimitiveType.Cylinder, "Canon", a, new Vector3(0f, 0.015f, 0.45f), new Vector3(0.05f, 0.12f, 0.05f), new Vector3(90f, 0f, 0f), metalAzul);
        Pieza(PrimitiveType.Cylinder, "PuntaCanon", a, new Vector3(0f, 0.015f, 0.56f), new Vector3(0.062f, 0.02f, 0.062f), new Vector3(90f, 0f, 0f), brillo);
        Pieza(PrimitiveType.Cube, "Empunadura", a, new Vector3(0f, -0.115f, 0.0f), new Vector3(0.055f, 0.14f, 0.065f), new Vector3(-15f, 0f, 0f), metalAzul);
        Pieza(PrimitiveType.Cube, "Mira", a, new Vector3(0f, 0.085f, 0.2f), new Vector3(0.035f, 0.035f, 0.09f), Vector3.zero, metalAzul);
        Pieza(PrimitiveType.Cube, "LineaEnergia", a, new Vector3(0f, 0.062f, 0.1f), new Vector3(0.025f, 0.012f, 0.38f), Vector3.zero, brillo);

        // celda de energía en el costado (foto con fondo transparente)
        GameObject celda = Pieza(PrimitiveType.Quad, "CeldaEnergia", a, new Vector3(-0.057f, 0f, 0.1f), new Vector3(0.095f, 0.1f, 1f), new Vector3(0f, 90f, 0f), matCelda);
        celda.name = "CeldaEnergia";

        // luz suave para que el arma se vea en la oscuridad
        GameObject luzObjeto = new GameObject("LuzArma");
        luzObjeto.transform.SetParent(a, false);
        luzObjeto.transform.localPosition = new Vector3(0f, 0.12f, 0.1f);
        Light luz = luzObjeto.AddComponent<Light>();
        luz.type = LightType.Point;
        luz.color = new Color(0.4f, 0.9f, 1f);
        luz.range = 1.6f;
        luz.intensity = 0.8f;

        // fogonazo al disparar
        GameObject fogonazo = Pieza(PrimitiveType.Sphere, "Fogonazo", a, new Vector3(0f, 0.015f, 0.6f), new Vector3(0.11f, 0.11f, 0.11f), Vector3.zero, brillo);
        Light luzFogonazo = fogonazo.AddComponent<Light>();
        luzFogonazo.type = LightType.Point;
        luzFogonazo.color = new Color(0.3f, 0.9f, 1f);
        luzFogonazo.range = 6f;
        luzFogonazo.intensity = 4f;

        ArmaEspacial script = arma.AddComponent<ArmaEspacial>();
        script.fogonazo = fogonazo;

        Scene escena = SceneManager.GetActiveScene();
        EditorSceneManager.MarkSceneDirty(escena);
        EditorSceneManager.SaveScene(escena);
        Debug.Log("Arma espacial creada.");
    }

    static GameObject Pieza(PrimitiveType tipo, string nombre, Transform padre, Vector3 posicion, Vector3 escala, Vector3 rotacion, Material material)
    {
        GameObject pieza = GameObject.CreatePrimitive(tipo);
        pieza.name = nombre;
        pieza.transform.SetParent(padre, false);
        pieza.transform.localPosition = posicion;
        pieza.transform.localRotation = Quaternion.Euler(rotacion);
        pieza.transform.localScale = escala;
        pieza.GetComponent<Renderer>().sharedMaterial = material;

        // sin colisión: si no, bloquearía el Raycast del disparo
        Collider colision = pieza.GetComponent<Collider>();
        if (colision != null) Object.DestroyImmediate(colision);
        return pieza;
    }

    static Material CrearMaterialCelda(Texture2D foto)
    {
        string ruta = "Assets/Materiales/ArmaCelda.mat";
        Material material = AssetDatabase.LoadAssetAtPath<Material>(ruta);
        if (material == null)
        {
            material = new Material(Shader.Find("Universal Render Pipeline/Unlit"));
            AssetDatabase.CreateAsset(material, ruta);
        }
        material.SetTexture("_BaseMap", foto);
        material.SetColor("_BaseColor", Color.white);
        material.SetFloat("_AlphaClip", 1f);
        material.SetFloat("_Cutoff", 0.5f);
        material.SetFloat("_Cull", 0f);
        material.EnableKeyword("_ALPHATEST_ON");
        material.renderQueue = 2450;
        EditorUtility.SetDirty(material);
        return material;
    }
}
