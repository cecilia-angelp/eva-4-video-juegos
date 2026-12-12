using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

// Herramientas del editor para los menús. No borran nada del nivel.
// Menú: Instalacion > Agregar pausa y pantalla final
//       Instalacion > Crear menu principal
public static class ConstruirMenus
{
    const string RutaJuego = "Assets/Scenes/SampleScene.unity";
    const string RutaMenu = "Assets/Scenes/MenuPrincipal.unity";

    // ---------- Pausa y pantalla final (dentro de la escena del juego) ----------

    [MenuItem("Instalacion/Agregar pausa y pantalla final")]
    public static void AgregarPausaYFinal()
    {
        ControlJuego control = Object.FindFirstObjectByType<ControlJuego>();
        GameObject interfaz = GameObject.Find("Interfaz");
        if (control == null || interfaz == null)
        {
            Debug.LogError("Abre la escena SampleScene (necesita ControlJuego e Interfaz).");
            return;
        }

        // limpieza de paneles anteriores
        foreach (string nombre in new[] { "PanelPausa", "PanelFinal" })
        {
            Transform viejo = interfaz.transform.Find(nombre);
            if (viejo != null) Object.DestroyImmediate(viejo.gameObject);
        }

        // panel de pausa
        GameObject pausa = CrearPanel(interfaz.transform, "PanelPausa", new Color(0f, 0f, 0f, 0.75f));
        CrearTexto(pausa.transform, "TituloPausa", "PAUSA", 110, new Vector2(0, 260), new Vector2(1400, 160), Color.white);
        Button botonContinuar = CrearBoton(pausa.transform, "BotonContinuar", "Continuar", new Vector2(0, 60));
        Button botonReiniciarP = CrearBoton(pausa.transform, "BotonReiniciar", "Reiniciar", new Vector2(0, -60));
        Button botonMenuP = CrearBoton(pausa.transform, "BotonMenu", "Menú principal", new Vector2(0, -180));
        UnityEventTools.AddVoidPersistentListener(botonContinuar.onClick, control.Continuar);
        UnityEventTools.AddVoidPersistentListener(botonReiniciarP.onClick, control.Reiniciar);
        UnityEventTools.AddVoidPersistentListener(botonMenuP.onClick, control.IrAlMenu);

        // panel final (victoria o derrota)
        GameObject final = CrearPanel(interfaz.transform, "PanelFinal", new Color(0f, 0f, 0f, 0.8f));
        Text textoFinal = CrearTexto(final.transform, "TextoFinal", "FIN", 120, new Vector2(0, 240), new Vector2(1600, 300), Color.white);
        Button botonReiniciarF = CrearBoton(final.transform, "BotonReiniciar", "Jugar de nuevo", new Vector2(0, -60));
        Button botonMenuF = CrearBoton(final.transform, "BotonMenu", "Menú principal", new Vector2(0, -180));
        UnityEventTools.AddVoidPersistentListener(botonReiniciarF.onClick, control.Reiniciar);
        UnityEventTools.AddVoidPersistentListener(botonMenuF.onClick, control.IrAlMenu);

        // conexión con ControlJuego
        control.panelPausa = pausa;
        control.panelFinal = final;
        control.textoFinal = textoFinal;
        EditorUtility.SetDirty(control);
        pausa.SetActive(false);
        final.SetActive(false);

        CrearSistemaEventos();

        // guardar
        Scene escena = SceneManager.GetActiveScene();
        EditorSceneManager.MarkSceneDirty(escena);
        EditorSceneManager.SaveScene(escena);
        AgregarEscenasAlBuild();
        Debug.Log("Pausa y pantalla final agregadas.");
    }

    // ---------- Menú principal (escena nueva) ----------

    [MenuItem("Instalacion/Crear menu principal")]
    public static void CrearMenuPrincipal()
    {
        EditorSceneManager.SaveOpenScenes();

        Scene escena = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

        // cámara y luz
        Camera camara = Camera.main;
        if (camara != null)
        {
            camara.gameObject.name = "Camara Principal";
            camara.clearFlags = CameraClearFlags.SolidColor;
            camara.backgroundColor = new Color(0.03f, 0.04f, 0.08f);
        }
        Light luz = Object.FindFirstObjectByType<Light>();
        if (luz != null) luz.gameObject.name = "Luz Direccional";

        // interfaz
        GameObject interfaz = new GameObject("Interfaz");
        Canvas lienzo = interfaz.AddComponent<Canvas>();
        lienzo.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler escala = interfaz.AddComponent<CanvasScaler>();
        escala.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        escala.referenceResolution = new Vector2(1920, 1080);
        interfaz.AddComponent<GraphicRaycaster>();

        GameObject fondo = CrearPanel(interfaz.transform, "Fondo", new Color(0.03f, 0.04f, 0.08f, 1f));
        CrearTexto(fondo.transform, "Titulo", "INSTALACIÓN\nABANDONADA", 120, new Vector2(0, 250), new Vector2(1600, 340), new Color(0.2f, 0.9f, 1f));
        CrearTexto(fondo.transform, "Subtitulo", "Recoge los módulos de energía y escapa", 42, new Vector2(0, 50), new Vector2(1400, 80), new Color(0.8f, 0.85f, 0.9f));
        Button botonJugar = CrearBoton(fondo.transform, "BotonJugar", "Jugar", new Vector2(0, -80));
        Button botonSalir = CrearBoton(fondo.transform, "BotonSalir", "Salir", new Vector2(0, -200));
        CrearTexto(fondo.transform, "Controles", "WASD mover   |   Mouse mirar   |   Espacio saltar   |   Clic disparar   |   E recoger   |   Esc pausa",
            30, new Vector2(0, -420), new Vector2(1800, 60), new Color(0.7f, 0.75f, 0.8f));

        // menú
        GameObject objetoMenu = new GameObject("MenuPrincipal");
        MenuPrincipal menu = objetoMenu.AddComponent<MenuPrincipal>();
        UnityEventTools.AddVoidPersistentListener(botonJugar.onClick, menu.Jugar);
        UnityEventTools.AddVoidPersistentListener(botonSalir.onClick, menu.Salir);

        // música
        AudioClip musica = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/mono.mp3");
        if (musica != null)
        {
            GameObject objetoMusica = new GameObject("MusicaMenu");
            AudioSource fuente = objetoMusica.AddComponent<AudioSource>();
            fuente.clip = musica;
            fuente.loop = true;
            fuente.playOnAwake = true;
            fuente.spatialBlend = 0f;
        }

        CrearSistemaEventos();

        // guardar y volver al juego
        EditorSceneManager.SaveScene(escena, RutaMenu);
        AgregarEscenasAlBuild();
        EditorSceneManager.OpenScene(RutaJuego, OpenSceneMode.Single);
        Debug.Log("Menú principal creado: Assets/Scenes/MenuPrincipal.unity");
    }

    // ---------- Ayudantes ----------

    static void AgregarEscenasAlBuild()
    {
        // menú primero (índice 0), juego después
        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene(RutaMenu, System.IO.File.Exists(RutaMenu)),
            new EditorBuildSettingsScene(RutaJuego, true)
        };
    }

    static void CrearSistemaEventos()
    {
        // necesario para que funcionen los botones
        if (Object.FindFirstObjectByType<EventSystem>() != null) return;
        GameObject sistema = new GameObject("SistemaEventos");
        sistema.AddComponent<EventSystem>();
        InputSystemUIInputModule modulo = ObjectFactory.AddComponent<InputSystemUIInputModule>(sistema);
        modulo.AssignDefaultActions();
    }

    static GameObject CrearPanel(Transform padre, string nombre, Color color)
    {
        GameObject objeto = new GameObject(nombre);
        objeto.transform.SetParent(padre, false);
        Image imagen = objeto.AddComponent<Image>();
        imagen.color = color;
        RectTransform rect = imagen.rectTransform;
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        return objeto;
    }

    static Text CrearTexto(Transform padre, string nombre, string contenido, int tamano, Vector2 posicion, Vector2 dimension, Color color)
    {
        GameObject objeto = new GameObject(nombre);
        objeto.transform.SetParent(padre, false);
        Text texto = objeto.AddComponent<Text>();
        texto.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        texto.text = contenido;
        texto.fontSize = tamano;
        texto.alignment = TextAnchor.MiddleCenter;
        texto.color = color;
        texto.horizontalOverflow = HorizontalWrapMode.Overflow;
        texto.verticalOverflow = VerticalWrapMode.Overflow;
        RectTransform rect = texto.rectTransform;
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = posicion;
        rect.sizeDelta = dimension;
        return texto;
    }

    static Button CrearBoton(Transform padre, string nombre, string etiqueta, Vector2 posicion)
    {
        GameObject objeto = new GameObject(nombre);
        objeto.transform.SetParent(padre, false);
        Image imagen = objeto.AddComponent<Image>();
        imagen.color = new Color(0.12f, 0.2f, 0.3f, 1f);
        Button boton = objeto.AddComponent<Button>();
        boton.targetGraphic = imagen;
        ColorBlock colores = boton.colors;
        colores.highlightedColor = new Color(0.3f, 0.8f, 1f, 1f);
        colores.pressedColor = new Color(0.1f, 0.5f, 0.7f, 1f);
        boton.colors = colores;
        RectTransform rect = imagen.rectTransform;
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = posicion;
        rect.sizeDelta = new Vector2(560, 90);
        CrearTexto(objeto.transform, "Texto", etiqueta, 46, Vector2.zero, new Vector2(540, 80), Color.white);
        return boton;
    }
}
