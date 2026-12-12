using UnityEngine;

public class Puerta : MonoBehaviour
{
    public Animator animador;
    public Renderer indicador;
    public Light luz;
    public Color colorCerrada = new Color(1f, 0.15f, 0.1f);
    public Color colorAbierta = new Color(0.2f, 1f, 0.4f);
    public float intensidadLuz = 1.2f;

    bool abierta;
    MaterialPropertyBlock bloque;

    void Start()
    {
        bloque = new MaterialPropertyBlock();
        if (luz == null) luz = GetComponent<Light>();
        Aplicar(false);
    }

    void Update()
    {
        bool puede = ControlJuego.Instancia != null && ControlJuego.Instancia.PuedeSalir;
        if (puede != abierta)
        {
            abierta = puede;
            Aplicar(puede);
        }
    }

    void Aplicar(bool abrir)
    {
        // abrir o cerrar
        if (animador != null) animador.SetBool("character_nearby", abrir);
        Color color = abrir ? colorAbierta : colorCerrada;
        if (luz != null)
        {
            luz.color = color;
            luz.intensity = intensidadLuz;
        }
        if (indicador != null)
        {
            bloque.SetColor("_BaseColor", color);
            bloque.SetColor("_EmissionColor", color * 3f);
            indicador.SetPropertyBlock(bloque);
        }
    }

    // colisión
    void OnTriggerStay(Collider otro)
    {
        if (otro.GetComponent<JugadorMovimiento>() != null && ControlJuego.Instancia != null)
        {
            ControlJuego.Instancia.IntentarSalir();
        }
    }
}
