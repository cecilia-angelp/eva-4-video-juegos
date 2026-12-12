using UnityEngine;

public class Celda : MonoBehaviour
{
    public float recarga = 30f;

    void Update()
    {
        // giro
        transform.Rotate(0f, 120f * Time.deltaTime, 0f);
    }

    // colisión
    void OnTriggerEnter(Collider otro)
    {
        if (otro.GetComponent<JugadorMovimiento>() != null && ControlJuego.Instancia != null)
        {
            ControlJuego.Instancia.Recargar(recarga);
            Destroy(gameObject);
        }
    }
}
