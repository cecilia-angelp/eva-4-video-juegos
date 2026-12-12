using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

// Evaluación 3 - Desarrollo de Videojuegos (TILE22)
// Autor/a: [ESCRIBE AQUÍ TU NOMBRE COMPLETO]
// Victoria: 3 módulos + llegar a la puerta. Derrota: energía en 0.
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

    [Header("Audio")]
    public AudioSource fuenteAudio;
    public AudioClip sonidoModulo;
    public AudioClip sonidoDanio;
    public AudioClip sonidoVictoria;
    public AudioClip sonidoDerrota;

    float energia;
    int modulos;
    bool terminado;
    bool mostrarPista;
    string mensaje = "";
    float tiempoMensaje;
    float proximoSonidoDanio;

    void Awake()
    {
        Instancia = this;
        Time.timeScale = 1f;
        energia = energiaMaxima;
    }

    void Start()
    {
        MostrarMensaje("Busca 3 módulos de energía y escapa por la puerta verde", 6f);
        ActualizarInterfaz();
    }

    void Update()
    {
        // reinicio
        if (terminado)
        {
            if (Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            }
            return;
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
            if (terminado || tiempoMensaje > 0f) textoMensaje.text = mensaje;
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

    public void ModuloRecogido()
    {
        if (terminado) return;
        modulos++;
        ReproducirSonido(sonidoModulo);
        MostrarMensaje("Módulo recogido (" + modulos + "/" + modulosNecesarios + ")", 2f);
        ActualizarInterfaz();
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
        mensaje = "¡ESCAPASTE! VICTORIA\nPresiona R para reiniciar";
        ActualizarInterfaz();
        Time.timeScale = 0f;
    }

    void Derrota()
    {
        // derrota
        if (terminado) return;
        terminado = true;
        ReproducirSonido(sonidoDerrota);
        mensaje = "SIN ENERGÍA - DERROTA\nPresiona R para reiniciar";
        ActualizarInterfaz();
        Time.timeScale = 0f;
    }
}