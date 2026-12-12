using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class ControlJuego : MonoBehaviour
{
    public static ControlJuego Instancia;

    [Header("Reglas")]
    public float energiaMaxima = 100f;
    public float drenajePorSegundo = 0.6f;
    public float danioRobotPorSegundo = 30f;
    public int modulosNecesarios = 3;

    [Header("Interfaz")]
    public Text textoEnergia;
    public Text textoModulos;
    public Text textoMensaje;
    public RectTransform barraEnergia;
    public float anchoBarra = 300f;

    [Header("Menús")]
    public GameObject panelPausa;
    public GameObject panelFinal;
    public Text textoFinal;
    public string escenaMenu = "MenuPrincipal";

    [Header("Audio")]
    public AudioSource fuenteAudio;
    public AudioClip sonidoModulo;
    public AudioClip sonidoDanio;
    public AudioClip sonidoVictoria;
    public AudioClip sonidoDerrota;

    float energia;
    int modulos;
    bool terminado;
    bool pausado;
    bool mostrarPista;
    string mensaje = "";
    float tiempoMensaje;
    float proximoSonidoDanio;

    void Awake()
    {
        Instancia = this;
        Time.timeScale = 1f;
        AudioListener.pause = false;
        energia = energiaMaxima;
    }

    void Start()
    {
        // paneles
        if (panelPausa != null) panelPausa.SetActive(false);
        if (panelFinal != null) panelFinal.SetActive(false);
        MostrarCursor(false);

        MostrarMensaje("Busca " + modulosNecesarios + " módulos de energía y escapa por la puerta verde", 6f);
        ActualizarInterfaz();
    }

    void OnApplicationFocus(bool tieneFoco)
    {
        if (tieneFoco && !pausado && !terminado)
        {
            MostrarCursor(false);
        }
    }

    void Update()
    {
        Keyboard teclado = Keyboard.current;

        // reinicio
        if (terminado)
        {
            if (teclado != null && teclado.rKey.wasPressedThisFrame) Reiniciar();
            return;
        }

        // pausa
        if (teclado != null && (teclado.escapeKey.wasPressedThisFrame || teclado.pKey.wasPressedThisFrame))
        {
            if (pausado) Continuar();
            else Pausar();
        }
        if (pausado) return;

        // re-bloquear cursor al hacer clic dentro del juego
        Mouse mouse = Mouse.current;
        if (mouse != null && mouse.leftButton.wasPressedThisFrame && Cursor.lockState != CursorLockMode.Locked)
        {
            MostrarCursor(false);
        }

        // energía
        energia -= drenajePorSegundo * Time.deltaTime;
        if (energia <= 0f)
        {
            energia = 0f;
            Derrota();
        }

        if (tiempoMensaje > 0f) tiempoMensaje -= Time.deltaTime;

        ActualizarInterfaz();
    }

    void ActualizarInterfaz()
    {
        // textos
        if (textoEnergia != null) textoEnergia.text = "Energía: " + Mathf.CeilToInt(energia);
        if (textoModulos != null) textoModulos.text = "Módulos: " + modulos + "/" + modulosNecesarios;

        // barra
        if (barraEnergia != null)
        {
            barraEnergia.sizeDelta = new Vector2(anchoBarra * (energia / energiaMaxima), barraEnergia.sizeDelta.y);
        }

        // mensaje
        if (textoMensaje != null)
        {
            if (terminado) textoMensaje.text = "";
            else if (tiempoMensaje > 0f) textoMensaje.text = mensaje;
            else textoMensaje.text = mostrarPista ? "Presiona E para recoger" : "";
        }
    }

    public void MostrarMensaje(string texto, float segundos)
    {
        mensaje = texto;
        tiempoMensaje = segundos;
    }

    void ReproducirSonido(AudioClip sonido)
    {
        // audio
        if (fuenteAudio != null && sonido != null) fuenteAudio.PlayOneShot(sonido);
    }

    public void SonidoDisparo()
    {
        // disparo
        ReproducirSonido(sonidoDanio);
    }

    public void MostrarPista(bool valor)
    {
        mostrarPista = valor;
    }

    public bool PuedeSalir { get { return modulos >= modulosNecesarios; } }

    public void ModuloRecogido()
    {
        if (terminado || pausado) return;
        modulos++;
        ReproducirSonido(sonidoModulo);
        MostrarMensaje("Módulo recogido (" + modulos + "/" + modulosNecesarios + ")", 2f);
        ActualizarInterfaz();
    }

    public void Recargar(float cantidad)
    {
        // celda
        if (terminado) return;
        energia = Mathf.Min(energiaMaxima, energia + cantidad);
        ReproducirSonido(sonidoModulo);
        MostrarMensaje("+" + Mathf.CeilToInt(cantidad) + " de energía", 2f);
    }

    public void DanioRobot(float tiempo)
    {
        if (terminado) return;

        // daño
        energia -= danioRobotPorSegundo * tiempo;
        if (Time.time >= proximoSonidoDanio)
        {
            ReproducirSonido(sonidoDanio);
            proximoSonidoDanio = Time.time + 0.5f;
        }
        if (energia <= 0f)
        {
            energia = 0f;
            Derrota();
        }
    }

    public void DanioDirecto(float cantidad)
    {
        // explosión
        if (terminado) return;

        energia -= cantidad;
        ReproducirSonido(sonidoDanio);
        MostrarMensaje("¡Explosión! -" + Mathf.CeilToInt(cantidad) + " de energía", 1.5f);
        if (energia <= 0f)
        {
            energia = 0f;
            Derrota();
        }
    }

    public void IntentarSalir()
    {
        if (terminado) return;

        // puerta
        if (modulos >= modulosNecesarios)
        {
            Victoria();
        }
        else
        {
            MostrarMensaje("La puerta no abre: faltan módulos (" + modulos + "/" + modulosNecesarios + ")", 0.3f);
        }
    }

    void Victoria()
    {
        // victoria
        terminado = true;
        ReproducirSonido(sonidoVictoria);
        MostrarPantallaFinal("¡ESCAPASTE!\nVICTORIA", new Color(0.3f, 1f, 0.5f));
    }

    void Derrota()
    {
        // derrota
        if (terminado) return;
        terminado = true;
        ReproducirSonido(sonidoDerrota);
        MostrarPantallaFinal("SIN ENERGÍA\nDERROTA", new Color(1f, 0.35f, 0.3f));
    }

    void MostrarPantallaFinal(string texto, Color color)
    {
        // pantalla final
        ActualizarInterfaz();
        if (textoFinal != null)
        {
            textoFinal.text = texto;
            textoFinal.color = color;
        }
        if (panelFinal != null) panelFinal.SetActive(true);
        MostrarCursor(true);
        Time.timeScale = 0f;
    }

    public void Pausar()
    {
        // pausa
        if (terminado) return;
        pausado = true;
        Time.timeScale = 0f;
        AudioListener.pause = true;
        if (panelPausa != null) panelPausa.SetActive(true);
        MostrarCursor(true);
    }

    public void Continuar()
    {
        // continuar
        pausado = false;
        Time.timeScale = 1f;
        AudioListener.pause = false;
        if (panelPausa != null) panelPausa.SetActive(false);
        MostrarCursor(false);
    }

    public void Reiniciar()
    {
        // reiniciar
        Time.timeScale = 1f;
        AudioListener.pause = false;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void IrAlMenu()
    {
        // menú
        Time.timeScale = 1f;
        AudioListener.pause = false;
        MostrarCursor(true);
        SceneManager.LoadScene(escenaMenu);
    }

    void MostrarCursor(bool mostrar)
    {
        // cursor
        Cursor.visible = mostrar;
        Cursor.lockState = mostrar ? CursorLockMode.None : CursorLockMode.Locked;
    }
}