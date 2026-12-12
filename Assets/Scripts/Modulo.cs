using UnityEngine;

public class Modulo : MonoBehaviour
{
    void Update()
    {
        // giro
        transform.Rotate(0f, 90f * Time.deltaTime, 0f);
    }

    public void Recoger()
    {
        // recoger
        ControlJuego.Instancia.ModuloRecogido();
        Destroy(gameObject);
    }
}
