using UnityEngine;

public class Puerta : MonoBehaviour
{
    // colisión
    void OnTriggerStay(Collider otro)
    {
        if (otro.GetComponent<JugadorMovimiento>() != null && ControlJuego.Instancia != null)
        {
            ControlJuego.Instancia.IntentarSalir();
        }
    }
}
