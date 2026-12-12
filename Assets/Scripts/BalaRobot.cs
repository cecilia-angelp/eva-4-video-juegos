using UnityEngine;

public class BalaRobot : MonoBehaviour
{
    public Vector3 direccion;
    public float velocidad = 9f;

    void Start()
    {
        // tiempo
        Destroy(gameObject, 3f);
    }

    void Update()
    {
        // movimiento
        transform.position += direccion * velocidad * Time.deltaTime;
    }

    // colisión
    void OnTriggerEnter(Collider otro)
    {
        if (otro.GetComponent<Robot>() != null || otro.GetComponent<BalaRobot>() != null) return;
        if (otro.GetComponent<Modulo>() != null || otro.GetComponent<Puerta>() != null || otro.GetComponent<Celda>() != null || otro.GetComponent<Kamikaze>() != null) return;

        if (otro.GetComponent<JugadorMovimiento>() != null)
        {
            if (ControlJuego.Instancia != null)
                ControlJuego.Instancia.DanioRobot(0.4f);
            Destroy(gameObject);
            return;
        }

        // pared
        Destroy(gameObject);
    }
}