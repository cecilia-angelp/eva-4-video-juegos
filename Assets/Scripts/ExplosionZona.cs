using System.Collections.Generic;
using UnityEngine;

public static class ExplosionZona
{
    public static void Detonar(Vector3 centro, float radio, float danioJugador, float danioEnemigos)
    {
        // zona
        Collider[] dentro = Physics.OverlapSphere(centro, radio, Physics.AllLayers, QueryTriggerInteraction.Collide);

        HashSet<GameObject> yaGolpeados = new HashSet<GameObject>();
        bool jugadorGolpeado = false;

        foreach (Collider c in dentro)
        {
            // jugador
            JugadorMovimiento jugador = c.GetComponentInParent<JugadorMovimiento>();
            if (jugador != null)
            {
                if (jugadorGolpeado || danioJugador <= 0f) continue;

                // pared protege
                Vector3 desde = centro + Vector3.up * 0.5f;
                if (Physics.Linecast(desde, c.bounds.center, out RaycastHit golpe, Physics.AllLayers, QueryTriggerInteraction.Ignore)
                    && golpe.collider.GetComponentInParent<JugadorMovimiento>() == null)
                {
                    continue;
                }

                jugadorGolpeado = true;
                Vector3 plano = jugador.transform.position - centro;
                plano.y = 0f;
                float factor = Mathf.Lerp(1f, 0.4f, Mathf.Clamp01(plano.magnitude / radio));
                if (ControlJuego.Instancia != null)
                    ControlJuego.Instancia.DanioDirecto(danioJugador * factor);
                continue;
            }

            // enemigos
            if (danioEnemigos <= 0f) continue;

            ObjetoDanado danado = c.GetComponentInParent<ObjetoDanado>();
            if (danado != null && yaGolpeados.Add(danado.gameObject))
            {
                danado.RecibirDanio(danioEnemigos);
                continue;
            }

            Robot robot = c.GetComponentInParent<Robot>();
            if (robot != null && yaGolpeados.Add(robot.gameObject))
            {
                robot.RecibirDanio(danioEnemigos);
                continue;
            }

            Kamikaze kamikaze = c.GetComponentInParent<Kamikaze>();
            if (kamikaze != null && yaGolpeados.Add(kamikaze.gameObject))
            {
                kamikaze.RecibirDanio(danioEnemigos);
            }
        }

        CrearEfecto(centro, radio);
    }

    static void CrearEfecto(Vector3 centro, float radio)
    {
        // efecto
        GameObject esfera = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        esfera.name = "ExplosionVisual";
        Object.Destroy(esfera.GetComponent<Collider>());
        esfera.transform.position = centro;
        esfera.transform.localScale = Vector3.one * 0.3f;

        Renderer dibujo = esfera.GetComponent<Renderer>();
        dibujo.material = new Material(Shader.Find("Sprites/Default"));
        dibujo.material.color = new Color(1f, 0.55f, 0.1f, 0.7f);
        dibujo.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

        EfectoExplosion efecto = esfera.AddComponent<EfectoExplosion>();
        efecto.radioFinal = radio;
    }
}
