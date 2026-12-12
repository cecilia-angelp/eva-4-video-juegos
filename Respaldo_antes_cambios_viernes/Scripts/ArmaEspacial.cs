using UnityEngine;
using UnityEngine.InputSystem;

public class ArmaEspacial : MonoBehaviour
{
    public GameObject fogonazo;
    public float fuerzaRetroceso = 0.05f;

    Vector3 posicionInicial;
    float retroceso;
    float tiempoFogonazo;

    void Start()
    {
        posicionInicial = transform.localPosition;
        if (fogonazo != null) fogonazo.SetActive(false);
    }

    void Update()
    {
        Mouse mouse = Mouse.current;

        // disparo
        if (mouse != null && Time.timeScale > 0f && mouse.leftButton.wasPressedThisFrame)
        {
            retroceso = fuerzaRetroceso;
            tiempoFogonazo = 0.06f;
            if (fogonazo != null) fogonazo.SetActive(true);
        }

        // retroceso
        retroceso = Mathf.MoveTowards(retroceso, 0f, 0.5f * Time.unscaledDeltaTime);
        transform.localPosition = posicionInicial - Vector3.forward * retroceso;

        // fogonazo
        if (tiempoFogonazo > 0f)
        {
            tiempoFogonazo -= Time.unscaledDeltaTime;
            if (tiempoFogonazo <= 0f && fogonazo != null) fogonazo.SetActive(false);
        }
    }
}
