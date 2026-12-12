using UnityEngine;
using UnityEngine.InputSystem;

public class CamaraPrimeraPersona : MonoBehaviour
{
    public Transform objetivo;
    public float alturaOjos = 0.2f;
    public float sensibilidad = 0.12f;
    public bool ocultarCuerpo = true;

    float giroHorizontal;
    float giroVertical;

    void Start()
    {
        BloquearCursor();

        if (objetivo == null) return;

        giroHorizontal = objetivo.eulerAngles.y;

        // cuerpo oculto
        if (ocultarCuerpo)
        {
            foreach (Renderer dibujo in objetivo.GetComponentsInChildren<Renderer>())
                dibujo.enabled = false;
        }
    }

    void OnApplicationFocus(bool tieneFoco)
    {
        if (tieneFoco && Time.timeScale > 0f)
        {
            BloquearCursor();
        }
    }

    void LateUpdate()
    {
        if (objetivo == null) return;

        // cursor
        if (Time.timeScale > 0f && (Cursor.lockState != CursorLockMode.Locked || Cursor.visible))
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        // mouse
        Mouse mouse = Mouse.current;
        if (mouse != null && Time.timeScale > 0f)
        {
            if (Cursor.lockState != CursorLockMode.Locked)
            {
                if (mouse.leftButton.wasPressedThisFrame)
                {
                    BloquearCursor();
                }
            }
            else
            {
                Vector2 movimiento = mouse.delta.ReadValue();
                giroHorizontal += movimiento.x * sensibilidad;
                giroVertical = Mathf.Clamp(giroVertical - movimiento.y * sensibilidad, -80f, 80f);
            }
        }

        // ojos
        objetivo.rotation = Quaternion.Euler(0f, giroHorizontal, 0f);
        transform.position = objetivo.position + Vector3.up * alturaOjos;
        transform.rotation = Quaternion.Euler(giroVertical, giroHorizontal, 0f);
    }

    void BloquearCursor()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}