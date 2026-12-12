using UnityEngine;

public class FocoRoto : MonoBehaviour
{
    public float temblor = 1f;
    public float intensidadLuz = 1.6f;

    Renderer[] dibujos;
    MaterialPropertyBlock bloque;
    Light luz;
    Quaternion giroBase;
    Color colorEmision = Color.white;
    float semilla;
    float proximaRafaga;
    float finRafaga;
    float proximoCambio;
    bool encendido = true;

    void Awake()
    {
        dibujos = GetComponentsInChildren<Renderer>();
        bloque = new MaterialPropertyBlock();
        luz = GetComponentInChildren<Light>();
        giroBase = transform.localRotation;
        semilla = Random.value * 100f;
        proximaRafaga = Time.time + Random.Range(1f, 4f);

        // color de emisión
        foreach (Renderer dibujo in dibujos)
            foreach (Material material in dibujo.sharedMaterials)
                if (material != null && material.HasProperty("_EmissionColor"))
                {
                    Color color = material.GetColor("_EmissionColor");
                    if (color.maxColorComponent > 0.01f) colorEmision = color;
                }
    }

    void Update()
    {
        float t = Time.time + semilla;
        bool enRafaga = Time.time < finRafaga;

        // ráfaga
        if (!enRafaga && Time.time >= proximaRafaga)
        {
            finRafaga = Time.time + Random.Range(0.5f, 1.1f);
            proximaRafaga = finRafaga + Random.Range(2f, 6f);
        }

        // parpadeo
        if (enRafaga)
        {
            if (Time.time >= proximoCambio)
            {
                encendido = !encendido;
                proximoCambio = Time.time + Random.Range(0.04f, 0.14f);
            }
        }
        else encendido = true;

        // temblor
        float fuerza = enRafaga ? 3.5f : 0.6f;
        float ruidoX = (Mathf.PerlinNoise(t * 9f, 0f) - 0.5f) * 2f;
        float ruidoZ = (Mathf.PerlinNoise(0f, t * 9f) - 0.5f) * 2f;
        float balanceo = Mathf.Sin(t * 1.1f) * 0.8f;
        transform.localRotation = Quaternion.Euler(ruidoX * fuerza * temblor + balanceo, 0f, ruidoZ * fuerza * temblor) * giroBase;

        // brillo
        float brillo = encendido ? 1f : 0.04f;
        bloque.SetColor("_EmissionColor", colorEmision * brillo);
        foreach (Renderer dibujo in dibujos) dibujo.SetPropertyBlock(bloque);
        if (luz != null) luz.intensity = intensidadLuz * brillo;
    }
}
