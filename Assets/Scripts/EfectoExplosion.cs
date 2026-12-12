using UnityEngine;

public class EfectoExplosion : MonoBehaviour
{
    public float radioFinal = 4f;
    public float duracion = 0.4f;

    float tiempo;
    Renderer dibujo;
    Color colorInicial;

    void Start()
    {
        dibujo = GetComponent<Renderer>();
        if (dibujo != null) colorInicial = dibujo.material.color;
    }

    void Update()
    {
        tiempo += Time.deltaTime;
        float avance = Mathf.Clamp01(tiempo / duracion);

        transform.localScale = Vector3.one * Mathf.Lerp(0.3f, radioFinal * 2f, avance);

        if (dibujo != null)
        {
            Color color = colorInicial;
            color.a = colorInicial.a * (1f - avance);
            dibujo.material.color = color;
        }

        if (avance >= 1f) Destroy(gameObject);
    }
}
