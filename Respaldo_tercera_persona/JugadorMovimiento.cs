using UnityEngine;
using UnityEngine.InputSystem;

// Evaluación 3 - Desarrollo de Videojuegos (TILE22)
// Autor/a: [ESCRIBE AQUÍ TU NOMBRE COMPLETO]
// Mueve al jugador con WASD o las flechas. Usa un Rigidbody (colisiones con paredes y suelo).
public class JugadorMovimiento : MonoBehaviour
{
    public float velocidad = 5f;
    public float giro = 12f;

    Rigidbody rb;
    Vector3 direccion;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        Keyboard k = Keyboard.current;
        if (k == null) return;

        float x = 0f, z = 0f;
        if (k.aKey.isPressed || k.leftArrowKey.isPressed) x -= 1f;
        if (k.dKey.isPressed || k.rightArrowKey.isPressed) x += 1f;
        if (k.wKey.isPressed || k.upArrowKey.isPressed) z += 1f;
        if (k.sKey.isPressed || k.downArrowKey.isPressed) z -= 1f;

        direccion = new Vector3(x, 0f, z).normalized;

        // El personaje mira hacia donde camina
        if (direccion.sqrMagnitude > 0.01f)
        {
            Quaternion destino = Quaternion.LookRotation(direccion);
            transform.rotation = Quaternion.Slerp(transform.rotation, destino, giro * Time.deltaTime);
        }
    }

    void FixedUpdate()
    {
        Vector3 v = direccion * velocidad;
        rb.linearVelocity = new Vector3(v.x, rb.linearVelocity.y, v.z);
    }
}
