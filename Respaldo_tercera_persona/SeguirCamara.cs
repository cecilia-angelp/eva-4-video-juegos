using UnityEngine;

// Cámara en tercera persona: sigue al jugador desde atrás y arriba.
public class SeguirCamara : MonoBehaviour
{
    public Transform objetivo;
    public Vector3 desfase = new Vector3(0f, 9f, -7f);
    public float suavidad = 6f;

    void LateUpdate()
    {
        if (objetivo == null) return;
        Vector3 destino = objetivo.position + desfase;
        transform.position = Vector3.Lerp(transform.position, destino, suavidad * Time.deltaTime);
        transform.LookAt(objetivo.position + Vector3.up * 0.5f);
    }
}
