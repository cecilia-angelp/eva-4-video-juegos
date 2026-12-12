using UnityEngine;
using UnityEngine.InputSystem;

// TÉCNICA DE DETECCIÓN ELEGIDA: Raycast (Actividad N°1).
// Lanza un rayo hacia adelante desde el jugador. Si el rayo toca un módulo de energía
// y se presiona la tecla E, el módulo se recoge.
public class InteractuarRaycast : MonoBehaviour
{
    public float alcance = 3f;

    void Start()
    {
        Debug.Log("InteractuarRaycast listo");
    }

    void Update()
    {
        Keyboard k = Keyboard.current;
        if (k == null || GameManager.Instancia == null) return;

        // El rayo sale a la altura de la cintura del personaje, donde están los módulos
        Vector3 origen = transform.position + Vector3.down * 0.4f;
        Vector3 direccion = transform.forward;
        Debug.DrawRay(origen, direccion * alcance, Color.cyan);

        Modulo modulo = null;
        if (Physics.Raycast(origen, direccion, out RaycastHit golpe, alcance))
        {
            modulo = golpe.collider.GetComponent<Modulo>();
            if (Time.frameCount % 30 == 0) Debug.Log("Rayo toca: " + golpe.collider.name);
        }
        else if (Time.frameCount % 30 == 0) Debug.Log("Rayo no toca nada");

        GameManager.Instancia.MostrarPista(modulo != null);

        if (modulo != null && k.eKey.wasPressedThisFrame)
        {
            modulo.Recoger();
        }
    }
}
