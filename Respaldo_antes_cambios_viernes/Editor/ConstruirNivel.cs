using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

// Herramienta del editor: arma el nivel con formas básicas.
// Menú: Instalacion > Construir nivel
public static class ConstruirNivel
{
    const string CarpetaMateriales = "Assets/Materiales";

    [MenuItem("Instalacion/NO USAR - Construir nivel desde cero")]
    public static void Construir()
    {
        if (!AssetDatabase.IsValidFolder(CarpetaMateriales))
            AssetDatabase.CreateFolder("Assets", "Materiales");

        // limpieza
        foreach (string nombre in new[] { "Nivel", "Canvas", "Interfaz", "GameManager", "ControlJuego" })
        {
            GameObject viejo = GameObject.Find(nombre);
            if (viejo != null) Object.DestroyImmediate(viejo);
        }

        // materiales
        Material matSuelo = CrearMaterial("Suelo", new Color(0.16f, 0.18f, 0.22f));
        Material matPared = CrearMaterial("Pared", new Color(0.38f, 0.42f, 0.48f));
        Material matMesa = CrearMaterial("Mesa", new Color(0.55f, 0.42f, 0.3f));
        Material matTraje = CrearMaterial("Traje", new Color(0.9f, 0.92f, 0.95f));
        Material matCasco = CrearMaterial("Casco", new Color(0.95f, 0.55f, 0.15f));
        Material matVisor = CrearMaterial("Visor", new Color(0.2f, 0.9f, 1f), true);
        Material matMochila = CrearMaterial("Mochila", new Color(0.3f, 0.32f, 0.36f));
        Material matRobot = CrearMaterial("Robot", new Color(0.7f, 0.15f, 0.15f));
        Material matOjo = CrearMaterial("OjoRobot", new Color(1f, 0.9f, 0.1f), true);
        Material matModulo = CrearMaterial("Modulo", new Color(0.1f, 0.9f, 1f), true);
        Material matPuerta = CrearMaterial("Puerta", new Color(0.2f, 1f, 0.4f), true);

        // escenario
        GameObject nivel = new GameObject("Nivel");

        GameObject suelo = GameObject.Find("Suelo");
        if (suelo != null) suelo.GetComponent<Renderer>().sharedMaterial = matSuelo;

        float altoPared = 3f;
        float y = 0.25f + altoPared / 2f;

        // paredes exteriores
        CrearPieza(PrimitiveType.Cube, "ParedNorte", nivel.transform, new Vector3(0, y, 10), new Vector3(20.5f, altoPared, 0.5f), matPared);
        CrearPieza(PrimitiveType.Cube, "ParedSur", nivel.transform, new Vector3(0, y, -10), new Vector3(20.5f, altoPared, 0.5f), matPared);
        CrearPieza(PrimitiveType.Cube, "ParedEste", nivel.transform, new Vector3(10, y, 0), new Vector3(0.5f, altoPared, 20.5f), matPared);
        CrearPieza(PrimitiveType.Cube, "ParedOeste", nivel.transform, new Vector3(-10, y, 0), new Vector3(0.5f, altoPared, 20.5f), matPared);

        // paredes interiores
        CrearPieza(PrimitiveType.Cube, "ParedInterior1", nivel.transform, new Vector3(-3.5f, y, -3), new Vector3(13, altoPared, 0.5f), matPared);
        CrearPieza(PrimitiveType.Cube, "ParedInterior2", nivel.transform, new Vector3(3.5f, y, 3), new Vector3(13, altoPared, 0.5f), matPared);

        // mesas
        CrearPieza(PrimitiveType.Cube, "Mesa1", nivel.transform, new Vector3(-4, 0.7f, -7), new Vector3(2.5f, 0.9f, 1f), matMesa);
        CrearPieza(PrimitiveType.Cube, "Mesa2", nivel.transform, new Vector3(3, 0.7f, -6), new Vector3(1f, 0.9f, 2.5f), matMesa);
        CrearPieza(PrimitiveType.Cube, "Mesa3", nivel.transform, new Vector3(2, 0.7f, 7), new Vector3(2.5f, 0.9f, 1f), matMesa);
        CrearPieza(PrimitiveType.Cube, "Mesa4", nivel.transform, new Vector3(-6, 0.7f, 1.5f), new Vector3(1.2f, 0.9f, 1.2f), matMesa);

        // jugador
        GameObject jugador = GameObject.Find("Jugador");
        if (jugador == null)
        {
            jugador = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            jugador.name = "Jugador";
            Rigidbody nuevoCuerpo = jugador.AddComponent<Rigidbody>();
            nuevoCuerpo.constraints = RigidbodyConstraints.FreezeRotation;
        }
        jugador.transform.position = new Vector3(-8, 1.3f, -5);
        jugador.transform.rotation = Quaternion.Euler(0f, 90f, 0f);
        jugador.GetComponent<Renderer>().sharedMaterial = matTraje;

        // partes del jugador
        for (int i = jugador.transform.childCount - 1; i >= 0; i--)
            Object.DestroyImmediate(jugador.transform.GetChild(i).gameObject);
        CrearPieza(PrimitiveType.Sphere, "Casco", jugador.transform, new Vector3(0, 0.8f, 0), new Vector3(0.8f, 0.8f, 0.8f), matCasco, false);
        CrearPieza(PrimitiveType.Cube, "Visor", jugador.transform, new Vector3(0, 0.85f, 0.32f), new Vector3(0.5f, 0.2f, 0.25f), matVisor, false);
        CrearPieza(PrimitiveType.Cube, "Mochila", jugador.transform, new Vector3(0, 0.1f, -0.5f), new Vector3(0.6f, 0.9f, 0.35f), matMochila, false);

        // componentes
        if (jugador.GetComponent<JugadorMovimiento>() == null) jugador.AddComponent<JugadorMovimiento>();
        if (jugador.GetComponent<InteractuarRaycast>() == null) jugador.AddComponent<InteractuarRaycast>();
        jugador.GetComponent<InteractuarRaycast>().alcance = 3.5f;
        jugador.GetComponent<Rigidbody>().interpolation = RigidbodyInterpolation.Interpolate;

        // cámara
        Camera camara = Camera.main;
        if (camara != null)
        {
            camara.gameObject.name = "Camara Principal";
            camara.clearFlags = CameraClearFlags.SolidColor;
            camara.backgroundColor = new Color(0.03f, 0.04f, 0.08f);
            camara.nearClipPlane = 0.1f;
            camara.fieldOfView = 70f;

            for (int i = camara.transform.childCount - 1; i >= 0; i--)
                Object.DestroyImmediate(camara.transform.GetChild(i).gameObject);

            CamaraPrimeraPersona primera = camara.GetComponent<CamaraPrimeraPersona>();
            if (primera == null) primera = camara.gameObject.AddComponent<CamaraPrimeraPersona>();
            primera.objetivo = jugador.transform;
            camara.transform.position = jugador.transform.position + Vector3.up * primera.alturaOjos;
            camara.transform.rotation = Quaternion.Euler(0f, 90f, 0f);

            // brazo y escáner
            CrearPieza(PrimitiveType.Cube, "Brazo", camara.transform, new Vector3(0.28f, -0.3f, 0.5f), new Vector3(0.1f, 0.1f, 0.45f), matTraje, false);
            CrearPieza(PrimitiveType.Cube, "Guante", camara.transform, new Vector3(0.28f, -0.28f, 0.76f), new Vector3(0.13f, 0.13f, 0.13f), matCasco, false);
            CrearPieza(PrimitiveType.Cube, "Escaner", camara.transform, new Vector3(0.24f, -0.2f, 0.85f), new Vector3(0.16f, 0.07f, 0.26f), matMochila, false);
            CrearPieza(PrimitiveType.Cube, "PantallaEscaner", camara.transform, new Vector3(0.24f, -0.162f, 0.85f), new Vector3(0.11f, 0.015f, 0.18f), matVisor, false);
        }

        // luz
        foreach (Light luz in Object.FindObjectsByType<Light>(FindObjectsSortMode.None))
        {
            if (luz.type != LightType.Directional) continue;
            luz.gameObject.name = "Luz Direccional";
            luz.color = new Color(0.7f, 0.8f, 1f);
            luz.intensity = 0.8f;
        }
        GameObject volumen = GameObject.Find("Global Volume");
        if (volumen != null) volumen.name = "Volumen Global";
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(0.3f, 0.34f, 0.42f);

        // módulos
        CrearModulo(nivel.transform, "Modulo1", new Vector3(8, 1.0f, -7), matModulo);
        CrearModulo(nivel.transform, "Modulo2", new Vector3(6, 1.0f, 0), matModulo);
        CrearModulo(nivel.transform, "Modulo3", new Vector3(-7, 1.0f, 7), matModulo);

        // robots
        CrearRobot(nivel.transform, "Robot1", new Vector3(-6, 0.25f, 0), new Vector3(6, 0.25f, 0), matRobot, matOjo);
        CrearRobot(nivel.transform, "Robot2", new Vector3(-5, 0.25f, 6), new Vector3(5, 0.25f, 6), matRobot, matOjo);

        // puerta
        GameObject puerta = CrearPieza(PrimitiveType.Cube, "PuertaEmergencia", nivel.transform, new Vector3(8, 1.75f, 9.6f), new Vector3(3, 3, 0.3f), matPuerta);
        BoxCollider colision = puerta.GetComponent<BoxCollider>();
        colision.isTrigger = true;
        colision.size = new Vector3(1f, 1f, 6f);
        puerta.AddComponent<Puerta>();
        Light luzPuerta = puerta.AddComponent<Light>();
        luzPuerta.type = LightType.Point;
        luzPuerta.color = new Color(0.2f, 1f, 0.4f);
        luzPuerta.range = 6f;
        luzPuerta.intensity = 3f;

        // interfaz
        GameObject interfaz = new GameObject("Interfaz");
        Canvas lienzo = interfaz.AddComponent<Canvas>();
        lienzo.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler escala = interfaz.AddComponent<CanvasScaler>();
        escala.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        escala.referenceResolution = new Vector2(1920, 1080);
        interfaz.AddComponent<GraphicRaycaster>();

        Text textoEnergia = CrearTexto(interfaz.transform, "TextoEnergia", "Energía: 100", 36, TextAnchor.UpperLeft,
            new Vector2(0, 1), new Vector2(0, 1), new Vector2(30, -25), new Vector2(500, 50));
        CrearImagen(interfaz.transform, "FondoBarra", new Color(0.1f, 0.1f, 0.1f, 0.8f),
            new Vector2(30, -80), new Vector2(300, 24));
        Image barra = CrearImagen(interfaz.transform, "BarraEnergia", new Color(0.2f, 1f, 0.4f),
            new Vector2(30, -80), new Vector2(300, 24));
        Text textoModulos = CrearTexto(interfaz.transform, "TextoModulos", "Módulos: 0/3", 36, TextAnchor.UpperLeft,
            new Vector2(0, 1), new Vector2(0, 1), new Vector2(30, -115), new Vector2(500, 50));
        Text textoMensaje = CrearTexto(interfaz.transform, "TextoMensaje", "", 44, TextAnchor.MiddleCenter,
            new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0, 150), new Vector2(1500, 200));
        textoMensaje.rectTransform.pivot = new Vector2(0.5f, 0.5f);
        Text mira = CrearTexto(interfaz.transform, "Mira", "+", 60, TextAnchor.MiddleCenter,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(100, 100));
        mira.color = new Color(1f, 1f, 1f, 0.8f);

        // control y audio
        GameObject objetoControl = new GameObject("ControlJuego");
        ControlJuego control = objetoControl.AddComponent<ControlJuego>();
        AudioSource fuenteAudio = objetoControl.AddComponent<AudioSource>();
        fuenteAudio.playOnAwake = false;
        control.fuenteAudio = fuenteAudio;
        control.sonidoModulo = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/modulo.wav");
        control.sonidoDanio = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/danio.wav");
        control.sonidoVictoria = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/victoria.wav");
        control.sonidoDerrota = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/derrota.wav");
        control.textoEnergia = textoEnergia;
        control.textoModulos = textoModulos;
        control.textoMensaje = textoMensaje;
        control.barraEnergia = barra.rectTransform;

        // guardar
        AssetDatabase.SaveAssets();
        Scene escena = SceneManager.GetActiveScene();
        EditorSceneManager.MarkSceneDirty(escena);
        EditorSceneManager.SaveScene(escena);
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(escena.path, true) };
        Debug.Log("Nivel construido y guardado. Ya puedes presionar Play.");
    }

    // ---------- Ayudantes ----------

    static Material CrearMaterial(string nombre, Color color, bool brillo = false)
    {
        string ruta = CarpetaMateriales + "/" + nombre + ".mat";
        Material material = AssetDatabase.LoadAssetAtPath<Material>(ruta);
        if (material == null)
        {
            material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            AssetDatabase.CreateAsset(material, ruta);
        }
        material.SetColor("_BaseColor", color);
        if (brillo)
        {
            material.EnableKeyword("_EMISSION");
            material.SetColor("_EmissionColor", color * 2f);
        }
        EditorUtility.SetDirty(material);
        return material;
    }

    static GameObject CrearPieza(PrimitiveType tipo, string nombre, Transform padre, Vector3 posicion, Vector3 escala, Material material, bool conColision = true)
    {
        GameObject pieza = GameObject.CreatePrimitive(tipo);
        pieza.name = nombre;
        pieza.transform.SetParent(padre, false);
        pieza.transform.localPosition = posicion;
        pieza.transform.localScale = escala;
        pieza.GetComponent<Renderer>().sharedMaterial = material;
        if (!conColision)
        {
            Collider colision = pieza.GetComponent<Collider>();
            if (colision != null) Object.DestroyImmediate(colision);
        }
        return pieza;
    }

    static void CrearModulo(Transform padre, string nombre, Vector3 posicion, Material material)
    {
        GameObject modulo = CrearPieza(PrimitiveType.Cylinder, nombre, padre, posicion, new Vector3(0.5f, 0.6f, 0.5f), material);
        modulo.AddComponent<Modulo>();
        Light luz = modulo.AddComponent<Light>();
        luz.type = LightType.Point;
        luz.color = new Color(0.1f, 0.9f, 1f);
        luz.range = 4f;
        luz.intensity = 2f;
    }

    static void CrearRobot(Transform padre, string nombre, Vector3 a, Vector3 b, Material cuerpo, Material ojo)
    {
        GameObject robot = new GameObject(nombre);
        robot.transform.SetParent(padre, false);
        robot.transform.position = a;
        CrearPieza(PrimitiveType.Cube, "Cuerpo", robot.transform, new Vector3(0, 0.5f, 0), new Vector3(0.9f, 0.9f, 0.9f), cuerpo, false);
        CrearPieza(PrimitiveType.Sphere, "Cabeza", robot.transform, new Vector3(0, 1.2f, 0), new Vector3(0.6f, 0.6f, 0.6f), cuerpo, false);
        CrearPieza(PrimitiveType.Cube, "Ojo", robot.transform, new Vector3(0, 1.2f, 0.28f), new Vector3(0.35f, 0.12f, 0.1f), ojo, false);
        CrearPieza(PrimitiveType.Cylinder, "Antena", robot.transform, new Vector3(0, 1.7f, 0), new Vector3(0.05f, 0.2f, 0.05f), cuerpo, false);

        BoxCollider colision = robot.AddComponent<BoxCollider>();
        colision.isTrigger = true;
        colision.center = new Vector3(0, 0.9f, 0);
        colision.size = new Vector3(1.4f, 1.8f, 1.4f);
        Rigidbody cuerpoRigido = robot.AddComponent<Rigidbody>();
        cuerpoRigido.isKinematic = true;
        cuerpoRigido.useGravity = false;

        Robot script = robot.AddComponent<Robot>();
        script.puntoA = a;
        script.puntoB = b;
    }

    static Text CrearTexto(Transform padre, string nombre, string contenido, int tamano, TextAnchor alineacion,
        Vector2 ancla, Vector2 pivote, Vector2 posicion, Vector2 dimension)
    {
        GameObject objeto = new GameObject(nombre);
        objeto.transform.SetParent(padre, false);
        Text texto = objeto.AddComponent<Text>();
        texto.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        texto.text = contenido;
        texto.fontSize = tamano;
        texto.alignment = alineacion;
        texto.color = Color.white;
        texto.horizontalOverflow = HorizontalWrapMode.Overflow;
        texto.verticalOverflow = VerticalWrapMode.Overflow;
        RectTransform rect = texto.rectTransform;
        rect.anchorMin = ancla;
        rect.anchorMax = ancla;
        rect.pivot = pivote;
        rect.anchoredPosition = posicion;
        rect.sizeDelta = dimension;
        return texto;
    }

    static Image CrearImagen(Transform padre, string nombre, Color color, Vector2 posicion, Vector2 dimension)
    {
        GameObject objeto = new GameObject(nombre);
        objeto.transform.SetParent(padre, false);
        Image imagen = objeto.AddComponent<Image>();
        imagen.color = color;
        RectTransform rect = imagen.rectTransform;
        rect.anchorMin = new Vector2(0, 1);
        rect.anchorMax = new Vector2(0, 1);
        rect.pivot = new Vector2(0, 1);
        rect.anchoredPosition = posicion;
        rect.sizeDelta = dimension;
        return imagen;
    }
}
