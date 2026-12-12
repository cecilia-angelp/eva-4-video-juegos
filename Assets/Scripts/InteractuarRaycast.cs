using UnityEngine;
using UnityEngine.InputSystem;

// Técnica de detección elegida: Raycast
public class InteractuarRaycast : MonoBehaviour
{
    public float alcance = 3.5f;
    public float alcanceDisparo = 20f;
    public float danioDisparo = 25f;
    public float esperaDisparo = 0.25f;

    float proximoDisparo;
    float tiempoRayo;
    LineRenderer lineaDisparo;

    void Start()
    {
        // láser
        lineaDisparo = gameObject.AddComponent<LineRenderer>();
        lineaDisparo.positionCount = 2;
        lineaDisparo.startWidth = 0.03f;
        lineaDisparo.endWidth = 0.015f;
        lineaDisparo.material = new Material(Shader.Find("Sprites/Default"));
        lineaDisparo.startColor = Color.cyan;
        lineaDisparo.endColor = Color.white;
        lineaDisparo.enabled = false;
    }

    void Update()
    {
        Keyboard teclado = Keyboard.current;
        Mouse mouse = Mouse.current;
        Camera camara = Camera.main;
        if (teclado == null || camara == null || ControlJuego.Instancia == null) return;
        if (Time.timeScale == 0f) return;

        // apagar láser
        if (tiempoRayo > 0f)
        {
            tiempoRayo -= Time.deltaTime;
            if (tiempoRayo <= 0f) lineaDisparo.enabled = false;
        }

        // rayo
        Vector3 origen = camara.transform.position;
        Vector3 direccion = camara.transform.forward;
        Debug.DrawRay(origen, direccion * alcance, Color.cyan);

        // detección
        Modulo modulo = null;
        if (Physics.Raycast(origen, direccion, out RaycastHit impacto, alcance))
        {
            modulo = impacto.collider.GetComponent<Modulo>();
        }

        ControlJuego.Instancia.MostrarPista(modulo != null);

        // recoger
        if (modulo != null && teclado.eKey.wasPressedThisFrame)
        {
            modulo.Recoger();
        }

        // disparo
        if (mouse != null && Time.timeScale > 0f && mouse.leftButton.wasPressedThisFrame && Time.time >= proximoDisparo)
        {
            proximoDisparo = Time.time + esperaDisparo;
            Disparar(camara, origen, direccion);
        }
    }

    void Disparar(Camera camara, Vector3 origen, Vector3 direccion)
    {
        Vector3 puntoFinal = origen + direccion * alcanceDisparo;

        // impacto
        if (Physics.Raycast(origen, direccion, out RaycastHit impacto, alcanceDisparo, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Collide))
        {
            puntoFinal = impacto.point;
            Robot robot = impacto.collider.GetComponent<Robot>();
            if (robot != null)
            {
                robot.RecibirDanio(danioDisparo);
                ControlJuego.Instancia.SonidoDisparo();
            }

            Kamikaze kamikaze = impacto.collider.GetComponent<Kamikaze>();
            if (kamikaze != null)
            {
                kamikaze.RecibirDanio(danioDisparo);
                ControlJuego.Instancia.SonidoDisparo();
            }

            ObjetoDanado danado = impacto.collider.GetComponentInParent<ObjetoDanado>();
            if (danado != null) danado.RecibirDanio(danioDisparo);
        }

        // láser
        Vector3 salidaArma = origen + camara.transform.right * 0.24f - camara.transform.up * 0.2f + direccion * 0.9f;
        lineaDisparo.SetPosition(0, salidaArma);
        lineaDisparo.SetPosition(1, puntoFinal);
        lineaDisparo.enabled = true;
        tiempoRayo = 0.08f;
    }
}