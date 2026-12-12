using System.Collections;
using UnityEngine;

public class ObjetoDanado : MonoBehaviour
{
    public bool puedeExplotar = true;
    public bool conChispas = true;
    public float vida = 30f;
    public float danioExplosion = 8f;

    static Texture2D texturaSuave;

    ParticleSystem humo;
    ParticleSystem chispas;
    Light destello;
    Material materialParticulas;
    Vector3 puntoSalida;
    float proximaChispa;
    float finDestello;
    bool exploto;

    void Awake()
    {
        Bounds medidas = Medir();
        puntoSalida = new Vector3(medidas.center.x, medidas.max.y, medidas.center.z);

        materialParticulas = new Material(Shader.Find("Sprites/Default"));
        materialParticulas.mainTexture = Suave();

        humo = CrearHumo();
        if (conChispas)
        {
            chispas = CrearChispas();
            destello = CrearLuz();
        }
        proximaChispa = Time.time + Random.Range(1f, 4f);
    }

    Bounds Medir()
    {
        Renderer[] dibujos = GetComponentsInChildren<Renderer>();
        Bounds b = new Bounds(transform.position, Vector3.zero);
        bool primero = true;
        foreach (Renderer r in dibujos)
        {
            if (r is ParticleSystemRenderer) continue;
            if (primero) { b = r.bounds; primero = false; }
            else b.Encapsulate(r.bounds);
        }
        return b;
    }

    static Texture2D Suave()
    {
        if (texturaSuave != null) return texturaSuave;
        int n = 64;
        texturaSuave = new Texture2D(n, n, TextureFormat.RGBA32, false);
        for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                float d = Vector2.Distance(new Vector2(x, y), new Vector2(n / 2f, n / 2f)) / (n / 2f);
                float a = Mathf.Clamp01(1f - d);
                a = a * a * (3f - 2f * a);
                texturaSuave.SetPixel(x, y, new Color(1f, 1f, 1f, a));
            }
        texturaSuave.Apply();
        texturaSuave.wrapMode = TextureWrapMode.Clamp;
        return texturaSuave;
    }

    ParticleSystem CrearHumo()
    {
        GameObject o = new GameObject("Humo");
        o.transform.SetParent(transform, true);
        o.transform.position = puntoSalida;
        o.transform.rotation = Quaternion.Euler(-90f, 0f, 0f);
        ParticleSystem ps = o.AddComponent<ParticleSystem>();
        ps.Stop();

        var main = ps.main;
        main.loop = true;
        main.playOnAwake = false;
        main.startLifetime = new ParticleSystem.MinMaxCurve(3f, 5f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(0.25f, 0.5f);
        main.startSize = new ParticleSystem.MinMaxCurve(0.4f, 0.7f);
        main.startColor = new Color(0.5f, 0.5f, 0.52f, 0.4f);
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.maxParticles = 80;

        var emision = ps.emission;
        emision.rateOverTime = 7f;

        var forma = ps.shape;
        forma.shapeType = ParticleSystemShapeType.Cone;
        forma.angle = 14f;
        forma.radius = 0.15f;

        var tamano = ps.sizeOverLifetime;
        tamano.enabled = true;
        tamano.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 0.5f, 1f, 2.8f));

        var color = ps.colorOverLifetime;
        color.enabled = true;
        Gradient g = new Gradient();
        g.SetKeys(
            new GradientColorKey[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
            new GradientAlphaKey[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.15f), new GradientAlphaKey(0f, 1f) });
        color.color = g;

        var giro = ps.rotationOverLifetime;
        giro.enabled = true;
        giro.z = new ParticleSystem.MinMaxCurve(-0.4f, 0.4f);

        var ruido = ps.noise;
        ruido.enabled = true;
        ruido.strength = 0.3f;
        ruido.frequency = 0.4f;

        ParticleSystemRenderer dibujo = o.GetComponent<ParticleSystemRenderer>();
        dibujo.material = materialParticulas;
        dibujo.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        dibujo.receiveShadows = false;

        ps.Play();
        return ps;
    }

    ParticleSystem CrearChispas()
    {
        GameObject o = new GameObject("Chispas");
        o.transform.SetParent(transform, true);
        o.transform.position = puntoSalida;
        ParticleSystem ps = o.AddComponent<ParticleSystem>();
        ps.Stop();

        var main = ps.main;
        main.loop = false;
        main.playOnAwake = false;
        main.startLifetime = new ParticleSystem.MinMaxCurve(0.4f, 0.8f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(1.2f, 3f);
        main.startSize = new ParticleSystem.MinMaxCurve(0.03f, 0.06f);
        main.startColor = new Color(1f, 0.75f, 0.3f, 1f);
        main.gravityModifier = 1f;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.maxParticles = 40;

        var emision = ps.emission;
        emision.enabled = false;

        var forma = ps.shape;
        forma.shapeType = ParticleSystemShapeType.Sphere;
        forma.radius = 0.05f;

        ParticleSystemRenderer dibujo = o.GetComponent<ParticleSystemRenderer>();
        dibujo.material = materialParticulas;
        dibujo.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        dibujo.receiveShadows = false;
        return ps;
    }

    Light CrearLuz()
    {
        GameObject o = new GameObject("Destello");
        o.transform.SetParent(transform, true);
        o.transform.position = puntoSalida + Vector3.up * 0.2f;
        Light luz = o.AddComponent<Light>();
        luz.type = LightType.Point;
        luz.color = new Color(1f, 0.65f, 0.3f);
        luz.range = 3f;
        luz.intensity = 2f;
        luz.shadows = LightShadows.None;
        luz.enabled = false;
        return luz;
    }

    void Update()
    {
        // chispas
        if (conChispas && !exploto && Time.time >= proximaChispa)
        {
            chispas.Emit(Random.Range(6, 14));
            finDestello = Time.time + Random.Range(0.06f, 0.18f);
            proximaChispa = Time.time + Random.Range(2f, 5f);
        }

        // destello
        if (destello != null)
        {
            bool encendido = Time.time < finDestello;
            destello.enabled = encendido;
            if (encendido) destello.intensity = Random.Range(1.5f, 3.5f);
        }
    }

    public void RecibirDanio(float cantidad)
    {
        if (exploto || !puedeExplotar) return;

        vida -= cantidad;
        if (vida <= 0f) Explotar();
    }

    void Explotar()
    {
        exploto = true;

        // explosión
        ExplosionZona.Detonar(puntoSalida, 2.5f, danioExplosion, 0f);
        finDestello = Time.time + 0.3f;
        StartCoroutine(HumoFuerte());

        // quemado
        MaterialPropertyBlock bloque = new MaterialPropertyBlock();
        bloque.SetColor("_BaseColor", new Color(0.06f, 0.06f, 0.07f));
        bloque.SetColor("_EmissionColor", Color.black);
        foreach (Renderer r in GetComponentsInChildren<Renderer>())
        {
            if (r is ParticleSystemRenderer) continue;
            r.SetPropertyBlock(bloque);
        }
    }

    IEnumerator HumoFuerte()
    {
        var emision = humo.emission;
        emision.rateOverTime = 35f;
        yield return new WaitForSeconds(1.5f);
        emision.rateOverTime = 9f;
        yield return new WaitForSeconds(25f);
        emision.rateOverTime = 0f;
    }
}
