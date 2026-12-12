using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Robot))]
public class Jefe : MonoBehaviour
{
    public float alturaSuelo = 0f;
    public float radioZona = 4f;
    public float danioZona = 35f;
    public float esperaZona = 8f;
    public float avisoZona = 1.6f;
    public float esperaAbanico = 2.6f;
    public float alcanceAtaque = 24f;
    public float alturaBarra = 4.4f;
    public float anchoBarra = 3f;

    Robot robot;
    Transform jugador;
    float vidaMaxima;
    float proximaZona;
    float proximoAbanico;
    bool zonaActiva;

    Transform barra;
    Transform relleno;
    Material materialBala;
    Material materialAviso;
    GameObject avisoActual;

    void Awake()
    {
        robot = GetComponent<Robot>();

        // tinte
        foreach (Renderer dibujo in GetComponentsInChildren<Renderer>())
            dibujo.material.SetColor("_BaseColor", new Color(1f, 0.5f, 0.5f));
    }

    void Start()
    {
        JugadorMovimiento mov = FindFirstObjectByType<JugadorMovimiento>();
        if (mov != null) jugador = mov.transform;

        vidaMaxima = robot.vida;
        proximaZona = Time.time + 5f;
        proximoAbanico = Time.time + 3f;

        materialBala = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        materialBala.SetColor("_BaseColor", new Color(1f, 0.4f, 0f));
        materialBala.EnableKeyword("_EMISSION");
        materialBala.SetColor("_EmissionColor", new Color(1f, 0.4f, 0f) * 3f);

        materialAviso = new Material(Shader.Find("Sprites/Default"));
        materialAviso.color = new Color(1f, 0.1f, 0.1f, 0.35f);

        CrearBarra();
    }

    void CrearBarra()
    {
        GameObject raiz = new GameObject("BarraJefe");
        barra = raiz.transform;

        Material matFondo = new Material(Shader.Find("Sprites/Default"));
        matFondo.color = new Color(0.1f, 0.1f, 0.1f, 0.9f);
        Material matRelleno = new Material(Shader.Find("Sprites/Default"));
        matRelleno.color = new Color(1f, 0.2f, 0.2f, 1f);

        GameObject fondo = GameObject.CreatePrimitive(PrimitiveType.Quad);
        Destroy(fondo.GetComponent<Collider>());
        fondo.transform.SetParent(barra, false);
        fondo.transform.localScale = new Vector3(anchoBarra + 0.12f, 0.36f, 1f);
        fondo.GetComponent<Renderer>().material = matFondo;

        GameObject fill = GameObject.CreatePrimitive(PrimitiveType.Quad);
        Destroy(fill.GetComponent<Collider>());
        fill.transform.SetParent(barra, false);
        fill.transform.localScale = new Vector3(anchoBarra, 0.26f, 1f);
        fill.transform.localPosition = new Vector3(0f, 0f, -0.01f);
        fill.GetComponent<Renderer>().material = matRelleno;
        relleno = fill.transform;
    }

    void LateUpdate()
    {
        if (barra == null || robot == null) return;

        // barra de vida
        float porcentaje = Mathf.Clamp01(robot.vida / vidaMaxima);
        relleno.localScale = new Vector3(anchoBarra * porcentaje, 0.26f, 1f);
        relleno.localPosition = new Vector3(-(anchoBarra * (1f - porcentaje)) / 2f, 0f, -0.01f);
        barra.position = transform.position + Vector3.up * alturaBarra;

        Camera camara = Camera.main;
        if (camara != null)
        {
            Vector3 haciaCamara = camara.transform.position - barra.position;
            haciaCamara.y = 0f;
            if (haciaCamara.sqrMagnitude > 0.001f)
                barra.rotation = Quaternion.LookRotation(-haciaCamara);
        }
    }

    void Update()
    {
        if (jugador == null || Time.timeScale == 0f) return;
        if (!VeAlJugador()) return;

        // disparo en abanico
        if (Time.time >= proximoAbanico)
        {
            proximoAbanico = Time.time + esperaAbanico;
            DispararAbanico();
        }

        // poder de zona
        if (!zonaActiva && Time.time >= proximaZona)
        {
            StartCoroutine(AtaqueZona());
        }
    }

    bool VeAlJugador()
    {
        Vector3 origen = transform.position + Vector3.up * 2f;
        Vector3 haciaJugador = jugador.position - origen;
        if (haciaJugador.magnitude > alcanceAtaque) return false;

        if (Physics.Raycast(origen, haciaJugador.normalized, out RaycastHit impacto, haciaJugador.magnitude, Physics.AllLayers, QueryTriggerInteraction.Ignore))
        {
            return impacto.collider.GetComponentInParent<JugadorMovimiento>() != null;
        }
        return false;
    }

    void DispararAbanico()
    {
        Vector3 origen = transform.position + Vector3.up * 2.2f + transform.forward * 1.2f;
        Vector3 haciaJugador = (jugador.position - origen).normalized;

        foreach (float angulo in new float[] { -18f, 18f })
        {
            Vector3 direccion = Quaternion.AngleAxis(angulo, Vector3.up) * haciaJugador;

            GameObject bala = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            bala.name = "BalaRobot";
            bala.transform.position = origen;
            bala.transform.localScale = Vector3.one * 0.3f;
            bala.GetComponent<Renderer>().sharedMaterial = materialBala;

            SphereCollider col = bala.GetComponent<SphereCollider>();
            col.isTrigger = true;
            Rigidbody rb = bala.AddComponent<Rigidbody>();
            rb.isKinematic = true;
            rb.useGravity = false;

            BalaRobot script = bala.AddComponent<BalaRobot>();
            script.direccion = direccion;
        }
    }

    IEnumerator AtaqueZona()
    {
        zonaActiva = true;

        // círculo en el suelo
        Vector3 centro = new Vector3(jugador.position.x, alturaSuelo, jugador.position.z);

        avisoActual = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        avisoActual.name = "AvisoZona";
        Destroy(avisoActual.GetComponent<Collider>());
        avisoActual.transform.position = centro + Vector3.up * 0.04f;
        avisoActual.transform.localScale = new Vector3(radioZona * 2f, 0.02f, radioZona * 2f);
        Renderer dibujo = avisoActual.GetComponent<Renderer>();
        dibujo.material = materialAviso;
        dibujo.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

        if (ControlJuego.Instancia != null)
            ControlJuego.Instancia.MostrarMensaje("¡El jefe marcó una zona! ¡Sal del círculo rojo!", 2f);

        float t = 0f;
        while (t < avisoZona)
        {
            t += Time.deltaTime;
            materialAviso.color = new Color(1f, 0.1f, 0.1f, 0.25f + 0.3f * Mathf.Abs(Mathf.Sin(t * 10f)));
            yield return null;
        }

        Destroy(avisoActual);
        avisoActual = null;

        // explosión de zona
        ExplosionZona.Detonar(centro + Vector3.up * 0.5f, radioZona, danioZona, 0f);

        proximaZona = Time.time + esperaZona;
        zonaActiva = false;
    }

    void OnDestroy()
    {
        if (barra != null) Destroy(barra.gameObject);
        if (avisoActual != null) Destroy(avisoActual);

        if (ControlJuego.Instancia != null)
            ControlJuego.Instancia.MostrarMensaje("¡JEFE DERROTADO!", 3f);
    }
}
