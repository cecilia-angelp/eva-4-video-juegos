using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class GranadaJugador : MonoBehaviour
{
    public int granadas = 3;
    public float fuerza = 8f;
    public float distanciaMaxima = 7f;
    public float espera = 1.2f;
    public float mecha = 1.6f;
    public float radio = 5.5f;
    public float danioEnemigos = 90f;
    public float danioJugador = 20f;

    float proximoLanzamiento;
    Material materialGranada;
    int granadasMaximas;
    Text textoGranadas;

    void Start()
    {
        granadasMaximas = granadas;
        CrearContador();
    }

    void CrearContador()
    {
        // contador
        if (ControlJuego.Instancia == null || ControlJuego.Instancia.textoModulos == null) return;

        Text modelo = ControlJuego.Instancia.textoModulos;
        textoGranadas = Instantiate(modelo, modelo.transform.parent);
        textoGranadas.name = "TextoGranadas";
        RectTransform rt = textoGranadas.rectTransform;
        float alto = Mathf.Max(rt.rect.height, textoGranadas.fontSize * 1.2f);
        rt.anchoredPosition = modelo.rectTransform.anchoredPosition + new Vector2(0f, -alto);
        ActualizarContador();
    }

    void ActualizarContador()
    {
        if (textoGranadas != null) textoGranadas.text = "Granadas: " + granadas + "/" + granadasMaximas;
    }

    void Update()
    {
        Keyboard teclado = Keyboard.current;
        Mouse mouse = Mouse.current;
        Camera camara = Camera.main;
        if (teclado == null || camara == null || ControlJuego.Instancia == null) return;
        if (Time.timeScale == 0f) return;

        bool pidioGranada = teclado.gKey.wasPressedThisFrame || (mouse != null && mouse.rightButton.wasPressedThisFrame);
        if (pidioGranada && Time.time >= proximoLanzamiento)
        {
            if (granadas <= 0)
            {
                ControlJuego.Instancia.MostrarMensaje("No te quedan granadas", 1.5f);
                return;
            }

            granadas--;
            ActualizarContador();
            proximoLanzamiento = Time.time + espera;
            Lanzar(camara);
            ControlJuego.Instancia.MostrarMensaje("Granada lanzada (quedan " + granadas + "). ¡Aléjate!", 2f);
        }
    }

    void Lanzar(Camera camara)
    {
        if (materialGranada == null)
        {
            materialGranada = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            materialGranada.SetColor("_BaseColor", new Color(0.2f, 1f, 0.3f));
            materialGranada.EnableKeyword("_EMISSION");
            materialGranada.SetColor("_EmissionColor", new Color(0.2f, 1f, 0.3f) * 2f);
        }

        GameObject granada = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        granada.name = "Granada";
        granada.transform.position = camara.transform.position + camara.transform.forward * 0.9f;
        granada.transform.localScale = Vector3.one * 0.3f;
        granada.GetComponent<Renderer>().sharedMaterial = materialGranada;

        // sin empujar
        Collider propio = GetComponent<Collider>();
        if (propio != null) Physics.IgnoreCollision(granada.GetComponent<Collider>(), propio);

        Rigidbody rb = granada.AddComponent<Rigidbody>();
        rb.linearVelocity = camara.transform.forward * fuerza + Vector3.up * 2.5f;

        StartCoroutine(DetonarDespues(granada, granada.transform.position));
    }

    IEnumerator DetonarDespues(GameObject granada, Vector3 origen)
    {
        float t = 0f;
        while (t < mecha)
        {
            t += Time.deltaTime;
            if (granada != null)
            {
                Vector3 desvio = granada.transform.position - origen;
                desvio.y = 0f;
                // límite de distancia
                if (desvio.magnitude >= distanciaMaxima) break;
            }
            yield return null;
        }

        if (granada == null) yield break;

        Vector3 posicion = granada.transform.position;
        Destroy(granada);
        ExplosionZona.Detonar(posicion, radio, danioJugador, danioEnemigos);
    }
}
