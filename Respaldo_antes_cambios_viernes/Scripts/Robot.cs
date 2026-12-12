using UnityEngine;

public class Robot : MonoBehaviour
{
    public Vector3 puntoA;
    public Vector3 puntoB;
    public float velocidad = 2.8f;
    public float vida = 100f;
    public float rangoDeteccion = 14f;
    public float distanciaMinima = 2.5f;
    public float cadenciaDisparo = 1.3f;

    bool haciaB = true;
    float tiempoDestello;
    float proximoDisparo;
    Transform jugador;
    Renderer[] dibujos;
    Color[] coloresOriginales;
    Material matBala;

    void Start()
    {
        // jugador
        JugadorMovimiento mov = FindFirstObjectByType<JugadorMovimiento>();
        if (mov != null) jugador = mov.transform;

        // colores
        dibujos = GetComponentsInChildren<Renderer>();
        coloresOriginales = new Color[dibujos.Length];
        for (int i = 0; i < dibujos.Length; i++)
        {
            coloresOriginales[i] = dibujos[i].material.GetColor("_BaseColor");
        }

        // material bala
        matBala = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        matBala.SetColor("_BaseColor", Color.red);
        matBala.EnableKeyword("_EMISSION");
        matBala.SetColor("_EmissionColor", Color.red * 3f);
    }

    void Update()
    {
        // destello
        if (tiempoDestello > 0f)
        {
            tiempoDestello -= Time.deltaTime;
            if (tiempoDestello <= 0f)
            {
                for (int i = 0; i < dibujos.Length; i++)
                    dibujos[i].material.SetColor("_BaseColor", coloresOriginales[i]);
            }
        }

        // persecución y disparo
        if (PuedeVerJugador())
        {
            PerseguirYDisparar();
            return;
        }

        // patrulla
        Vector3 destino = haciaB ? puntoB : puntoA;
        transform.position = Vector3.MoveTowards(transform.position, destino, velocidad * Time.deltaTime);
        MirarHacia(destino);

        if ((transform.position - destino).sqrMagnitude < 0.01f)
        {
            haciaB = !haciaB;
        }
    }

    bool PuedeVerJugador()
    {
        if (jugador == null) return false;

        // visión
        Vector3 origen = transform.position + Vector3.up * 1.1f;
        Vector3 haciaJugador = jugador.position - origen;
        float distancia = haciaJugador.magnitude;
        if (distancia > rangoDeteccion) return false;

        if (Physics.Raycast(origen, haciaJugador.normalized, out RaycastHit impacto, distancia))
        {
            return impacto.collider.GetComponent<JugadorMovimiento>() != null;
        }
        return false;
    }

    void PerseguirYDisparar()
    {
        // mirada
        MirarHacia(jugador.position);

        // persecución
        Vector3 destino = new Vector3(jugador.position.x, transform.position.y, jugador.position.z);
        if (Vector3.Distance(transform.position, destino) > distanciaMinima)
        {
            transform.position = Vector3.MoveTowards(transform.position, destino, velocidad * Time.deltaTime);
        }

        // disparo
        if (Time.time >= proximoDisparo)
        {
            proximoDisparo = Time.time + cadenciaDisparo;
            Disparar();
        }
    }

    void Disparar()
    {
        // bala
        Vector3 origen = transform.position + Vector3.up * 1.2f + transform.forward * 0.6f;
        Vector3 direccion = (jugador.position - origen).normalized;

        GameObject bala = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        bala.name = "BalaRobot";
        bala.transform.position = origen;
        bala.transform.localScale = Vector3.one * 0.25f;
        bala.GetComponent<Renderer>().sharedMaterial = matBala;

        SphereCollider col = bala.GetComponent<SphereCollider>();
        col.isTrigger = true;
        Rigidbody rb = bala.AddComponent<Rigidbody>();
        rb.isKinematic = true;
        rb.useGravity = false;

        BalaRobot script = bala.AddComponent<BalaRobot>();
        script.direccion = direccion;
    }

    void MirarHacia(Vector3 objetivo)
    {
        // rotación
        Vector3 mirar = objetivo - transform.position;
        mirar.y = 0f;
        if (mirar.sqrMagnitude > 0.001f)
        {
            transform.rotation = Quaternion.LookRotation(mirar);
        }
    }

    public void RecibirDanio(float cantidad)
    {
        // vida
        vida -= cantidad;

        // destello
        tiempoDestello = 0.1f;
        for (int i = 0; i < dibujos.Length; i++)
            dibujos[i].material.SetColor("_BaseColor", new Color(3f, 3f, 3f));

        if (vida <= 0f)
        {
            // destruir
            if (ControlJuego.Instancia != null)
                ControlJuego.Instancia.MostrarMensaje("¡Robot destruido!", 2f);
            Destroy(gameObject);
        }
        else if (ControlJuego.Instancia != null)
        {
            ControlJuego.Instancia.MostrarMensaje("Robot: " + Mathf.CeilToInt(vida) + " de vida", 1f);
        }
    }

    // colisión
    void OnTriggerStay(Collider otro)
    {
        if (otro.GetComponent<JugadorMovimiento>() != null && ControlJuego.Instancia != null)
        {
            ControlJuego.Instancia.DanioRobot(Time.deltaTime);
        }
    }
}