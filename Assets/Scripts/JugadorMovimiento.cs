using UnityEngine;
using UnityEngine.InputSystem;

public class JugadorMovimiento : MonoBehaviour
{
    public float velocidad = 5f;
    public float fuerzaSalto = 6f;
    public float distanciaSuelo = 1.15f;

    Rigidbody cuerpoRigido;
    Transform camara;
    Vector3 direccion;
    bool quiereSaltar;

    void Awake()
    {
        cuerpoRigido = GetComponent<Rigidbody>();
    }

    void Start()
    {
        if (Camera.main != null) camara = Camera.main.transform;
    }

    void Update()
    {
        Keyboard teclado = Keyboard.current;
        if (teclado == null)
        {
            direccion = Vector3.zero;
            return;
        }

        // teclas
        float horizontal = 0f, vertical = 0f;
        if (teclado.aKey.isPressed || teclado.leftArrowKey.isPressed) horizontal -= 1f;
        if (teclado.dKey.isPressed || teclado.rightArrowKey.isPressed) horizontal += 1f;
        if (teclado.wKey.isPressed || teclado.upArrowKey.isPressed) vertical += 1f;
        if (teclado.sKey.isPressed || teclado.downArrowKey.isPressed) vertical -= 1f;

        // dirección según la mirada
        float giro = camara != null ? camara.eulerAngles.y : transform.eulerAngles.y;
        Quaternion rumbo = Quaternion.Euler(0f, giro, 0f);
        direccion = (rumbo * new Vector3(horizontal, 0f, vertical)).normalized;

        // salto
        if (teclado.spaceKey.wasPressedThisFrame && EstaEnSuelo())
        {
            quiereSaltar = true;
        }
    }

    void FixedUpdate()
    {
        // movimiento
        Vector3 velocidadFinal = direccion * velocidad;
        float velocidadY = cuerpoRigido.linearVelocity.y;

        // salto
        if (quiereSaltar)
        {
            velocidadY = fuerzaSalto;
            quiereSaltar = false;
        }

        cuerpoRigido.linearVelocity = new Vector3(velocidadFinal.x, velocidadY, velocidadFinal.z);
    }

    bool EstaEnSuelo()
    {
        // suelo
        return Physics.Raycast(transform.position, Vector3.down, distanciaSuelo);
    }
}