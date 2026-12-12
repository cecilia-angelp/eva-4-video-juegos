using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class MiraDinamica : MonoBehaviour
{
    [Header("Referencias")]
    public Camera camara;
    public float distanciaDeteccion = 100f;

    [Header("Diseño de la mira")]
    public float largoLinea = 14f;
    public float grosorLinea = 5f;
    public float tamanoPunto = 6f;
    public float separacionNormal = 6f;
    public float separacionDisparo = 18f;
    public float velocidadRecuperacion = 14f;

    [Header("Colores")]
    public Color colorNormal = new Color(0.85f, 1f, 1f, 0.95f);
    public Color colorEnemigo = new Color(1f, 0.2f, 0.2f, 1f);
    public Color colorImpacto = new Color(1f, 0.85f, 0.2f, 1f);

    RectTransform contenedor;
    RectTransform barraArriba;
    RectTransform barraAbajo;
    RectTransform barraIzquierda;
    RectTransform barraDerecha;
    Image[] partesMira;
    Image[] partesImpacto;

    float separacionActual;
    float tiempoImpacto;
    float proximoImpacto;

    void Start()
    {
        if (camara == null) camara = Camera.main;
        separacionActual = separacionNormal;
        CrearMira();
    }

    void CrearMira()
    {
        GameObject objContenedor = new GameObject("MiraCentral", typeof(RectTransform));
        objContenedor.transform.SetParent(transform, false);
        contenedor = objContenedor.GetComponent<RectTransform>();
        contenedor.anchorMin = new Vector2(0.5f, 0.5f);
        contenedor.anchorMax = new Vector2(0.5f, 0.5f);
        contenedor.pivot = new Vector2(0.5f, 0.5f);
        contenedor.anchoredPosition = Vector2.zero;

        Image punto = CrearBarra("PuntoCentro", tamanoPunto, tamanoPunto, Vector2.zero, 0f);
        Image arriba = CrearBarra("Arriba", grosorLinea, largoLinea, Vector2.zero, 0f);
        Image abajo = CrearBarra("Abajo", grosorLinea, largoLinea, Vector2.zero, 0f);
        Image izquierda = CrearBarra("Izquierda", largoLinea, grosorLinea, Vector2.zero, 0f);
        Image derecha = CrearBarra("Derecha", largoLinea, grosorLinea, Vector2.zero, 0f);

        barraArriba = arriba.rectTransform;
        barraAbajo = abajo.rectTransform;
        barraIzquierda = izquierda.rectTransform;
        barraDerecha = derecha.rectTransform;
        partesMira = new Image[] { punto, arriba, abajo, izquierda, derecha };

        // marcas de impacto
        partesImpacto = new Image[]
        {
            CrearBarra("Impacto1", 11f, 4.5f, new Vector2(9f, 9f), 45f),
            CrearBarra("Impacto2", 11f, 4.5f, new Vector2(-9f, 9f), -45f),
            CrearBarra("Impacto3", 11f, 4.5f, new Vector2(9f, -9f), -45f),
            CrearBarra("Impacto4", 11f, 4.5f, new Vector2(-9f, -9f), 45f)
        };

        ActualizarImpacto(0f);
        ActualizarPosiciones();
    }

    Image CrearBarra(string nombre, float ancho, float alto, Vector2 pos, float rotacionZ)
    {
        GameObject obj = new GameObject(nombre, typeof(RectTransform), typeof(Image));
        obj.transform.SetParent(contenedor, false);

        RectTransform rt = obj.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = new Vector2(ancho, alto);
        rt.anchoredPosition = pos;
        rt.localRotation = Quaternion.Euler(0f, 0f, rotacionZ);

        Image img = obj.GetComponent<Image>();
        img.color = colorNormal;
        img.raycastTarget = false;
        return img;
    }

    void Update()
    {
        if (contenedor == null) return;

        bool jugando = Time.timeScale > 0f;
        if (contenedor.gameObject.activeSelf != jugando)
        {
            contenedor.gameObject.SetActive(jugando);
        }
        if (!jugando) return;

        bool apuntandoEnemigo = DetectarEnemigo();
        Color colorObjetivo = apuntandoEnemigo ? colorEnemigo : colorNormal;
        for (int i = 0; i < partesMira.Length; i++)
        {
            partesMira[i].color = Color.Lerp(partesMira[i].color, colorObjetivo, Time.deltaTime * 18f);
        }

        // disparo
        Mouse mouse = Mouse.current;
        float separacionObjetivo = separacionNormal;

        if (mouse != null)
        {
            if (mouse.leftButton.wasPressedThisFrame)
            {
                ReaccionarDisparo(apuntandoEnemigo);
            }
            else if (mouse.leftButton.isPressed)
            {
                separacionObjetivo = separacionNormal + 7f;
                if (apuntandoEnemigo && Time.time >= proximoImpacto)
                {
                    ActivarImpacto();
                    proximoImpacto = Time.time + 0.16f;
                }
            }
        }

        separacionActual = Mathf.Lerp(separacionActual, separacionObjetivo, Time.deltaTime * velocidadRecuperacion);
        ActualizarPosiciones();

        if (tiempoImpacto > 0f)
        {
            tiempoImpacto -= Time.deltaTime;
            ActualizarImpacto(Mathf.Clamp01(tiempoImpacto / 0.14f));
        }
    }

    public void ReaccionarDisparo(bool impactoEnemigo)
    {
        separacionActual = separacionDisparo;
        if (impactoEnemigo)
        {
            ActivarImpacto();
            proximoImpacto = Time.time + 0.16f;
        }
    }

    public void ActivarImpacto()
    {
        tiempoImpacto = 0.14f;
        ActualizarImpacto(1f);
    }

    bool DetectarEnemigo()
    {
        if (camara == null) camara = Camera.main;
        if (camara == null) return false;

        Ray rayo = camara.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        RaycastHit[] impactos = Physics.RaycastAll(rayo, distanciaDeteccion, ~0, QueryTriggerInteraction.Ignore);
        if (impactos.Length == 0) return false;

        System.Array.Sort(impactos, (a, b) => a.distance.CompareTo(b.distance));

        for (int i = 0; i < impactos.Length; i++)
        {
            Transform t = impactos[i].collider.transform;
            if (t.GetComponentInParent<JugadorMovimiento>() != null) continue;

            return t.GetComponentInParent<Robot>() != null
                || t.GetComponentInParent<Kamikaze>() != null
                || t.GetComponentInParent<Jefe>() != null;
        }

        return false;
    }

    void ActualizarPosiciones()
    {
        float centroBarra = separacionActual + (largoLinea * 0.5f);
        barraArriba.anchoredPosition = new Vector2(0f, centroBarra);
        barraAbajo.anchoredPosition = new Vector2(0f, -centroBarra);
        barraIzquierda.anchoredPosition = new Vector2(-centroBarra, 0f);
        barraDerecha.anchoredPosition = new Vector2(centroBarra, 0f);
    }

    void ActualizarImpacto(float opacidad)
    {
        Color c = colorImpacto;
        c.a = opacidad;
        for (int i = 0; i < partesImpacto.Length; i++)
        {
            partesImpacto[i].color = c;
        }
    }
}