using UnityEngine;
using UnityEngine.AI;

public class Kamikaze : MonoBehaviour
{
    public float vida = 40f;
    public float velocidad = 6.5f;
    public float rangoDeteccion = 15f;
    public float distanciaExplosion = 1.6f;
    public float radioExplosion = 5f;
    public float danioJugador = 35f;
    public float danioEnemigos = 60f;

    NavMeshAgent agente;
    Transform jugador;
    Light luz;
    bool persiguiendo;
    bool exploto;
    Vector3 ultimoDestino = new Vector3(9999f, 9999f, 9999f);

    void Start()
    {
        // jugador
        JugadorMovimiento mov = FindFirstObjectByType<JugadorMovimiento>();
        if (mov != null) jugador = mov.transform;

        // navegación
        agente = GetComponent<NavMeshAgent>();
        if (agente != null)
        {
            agente.speed = velocidad;
            agente.updateRotation = false;
            agente.autoBraking = false;
        }

        luz = GetComponentInChildren<Light>();
    }

    bool AgenteListo
    {
        get { return agente != null && agente.enabled && agente.isOnNavMesh; }
    }

    void Update()
    {
        if (exploto || jugador == null) return;

        Vector3 plano = jugador.position - transform.position;
        plano.y = 0f;
        float distancia = plano.magnitude;

        // luz
        if (luz != null)
        {
            float rapidez = persiguiendo ? 16f : 3f;
            luz.intensity = 2f + Mathf.Abs(Mathf.Sin(Time.time * rapidez)) * (persiguiendo ? 4f : 1f);
        }

        // espera
        if (!persiguiendo)
        {
            if (PuedeVerJugador())
            {
                persiguiendo = true;
                if (ControlJuego.Instancia != null)
                    ControlJuego.Instancia.MostrarMensaje("¡Un kamikaze te ve! Dispárale antes de que llegue", 2.5f);
            }
            return;
        }

        // pierde al jugador
        if (distancia > rangoDeteccion * 1.8f)
        {
            persiguiendo = false;
            DetenerAgente();
            return;
        }

        // mirada
        if (plano.sqrMagnitude > 0.001f) transform.rotation = Quaternion.LookRotation(plano);

        // explota
        if (distancia <= distanciaExplosion)
        {
            Explotar();
            return;
        }

        Mover(jugador.position);
    }

    bool PuedeVerJugador()
    {
        // visión
        Vector3 origen = transform.position + Vector3.up * 0.9f;
        Vector3 haciaJugador = jugador.position - origen;
        float distancia = haciaJugador.magnitude;
        if (distancia > rangoDeteccion) return false;

        if (Physics.Raycast(origen, haciaJugador.normalized, out RaycastHit impacto, distancia))
        {
            return impacto.collider.GetComponent<JugadorMovimiento>() != null;
        }
        return false;
    }

    void Mover(Vector3 destino)
    {
        if (AgenteListo)
        {
            agente.isStopped = false;
            agente.speed = velocidad;
            if ((destino - ultimoDestino).sqrMagnitude > 0.25f)
            {
                ultimoDestino = destino;
                agente.SetDestination(destino);
            }
        }
        else
        {
            // línea recta
            Vector3 meta = new Vector3(destino.x, transform.position.y, destino.z);
            transform.position = Vector3.MoveTowards(transform.position, meta, velocidad * Time.deltaTime);
        }
    }

    void DetenerAgente()
    {
        if (AgenteListo)
        {
            agente.isStopped = true;
            agente.ResetPath();
            ultimoDestino = new Vector3(9999f, 9999f, 9999f);
        }
    }

    public void RecibirDanio(float cantidad)
    {
        if (exploto) return;

        vida -= cantidad;
        if (vida <= 0f)
        {
            Explotar();
        }
        else if (ControlJuego.Instancia != null)
        {
            ControlJuego.Instancia.MostrarMensaje("Kamikaze: " + Mathf.CeilToInt(vida) + " de vida", 1f);
        }
    }

    void Explotar()
    {
        if (exploto) return;
        exploto = true;

        // explosión
        ExplosionZona.Detonar(transform.position + Vector3.up * 0.9f, radioExplosion, danioJugador, danioEnemigos);
        Destroy(gameObject);
    }

    // contacto
    void OnTriggerEnter(Collider otro)
    {
        if (otro.GetComponentInParent<JugadorMovimiento>() != null) Explotar();
    }
}
