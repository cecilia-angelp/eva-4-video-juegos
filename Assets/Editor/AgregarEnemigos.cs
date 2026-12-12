using UnityEngine;
using UnityEngine.AI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using Unity.AI.Navigation;

public static class AgregarEnemigos
{
    const string rutaNavMesh = "Assets/Scenes/NavMesh-SampleScene.asset";

    // navegación
    [MenuItem("Instalacion/1 - Navegacion para robots")]
    public static void Navegacion()
    {
        GameObject suelo = GameObject.Find("Suelo");
        if (suelo == null)
        {
            Debug.LogError("No encuentro 'Suelo'. Abre SampleScene.");
            return;
        }
        float alturaSuelo = suelo.GetComponent<Renderer>().bounds.max.y;

        // ignorar
        foreach (Robot r in Object.FindObjectsByType<Robot>(FindObjectsSortMode.None)) Ignorar(r.gameObject);
        foreach (Kamikaze k in Object.FindObjectsByType<Kamikaze>(FindObjectsSortMode.None)) Ignorar(k.gameObject);
        foreach (Modulo m in Object.FindObjectsByType<Modulo>(FindObjectsSortMode.None)) Ignorar(m.gameObject);
        foreach (Celda c in Object.FindObjectsByType<Celda>(FindObjectsSortMode.None)) Ignorar(c.gameObject);
        foreach (JugadorMovimiento j in Object.FindObjectsByType<JugadorMovimiento>(FindObjectsSortMode.None)) Ignorar(j.gameObject);

        // superficie
        GameObject nav = GameObject.Find("Navegacion");
        if (nav == null) nav = new GameObject("Navegacion");
        NavMeshSurface superficie = nav.GetComponent<NavMeshSurface>();
        if (superficie == null) superficie = nav.AddComponent<NavMeshSurface>();
        superficie.collectObjects = CollectObjects.All;
        superficie.useGeometry = NavMeshCollectGeometry.PhysicsColliders;

        superficie.BuildNavMesh();

        // guardar mapa
        if (superficie.navMeshData != null && !AssetDatabase.Contains(superficie.navMeshData))
        {
            if (AssetDatabase.LoadAssetAtPath<NavMeshData>(rutaNavMesh) != null) AssetDatabase.DeleteAsset(rutaNavMesh);
            AssetDatabase.CreateAsset(superficie.navMeshData, rutaNavMesh);
        }
        EditorUtility.SetDirty(superficie);

        // agentes
        int cantidad = 0;
        foreach (Robot robot in Object.FindObjectsByType<Robot>(FindObjectsSortMode.None))
        {
            NavMeshAgent agente = robot.GetComponent<NavMeshAgent>();
            if (agente == null) agente = robot.gameObject.AddComponent<NavMeshAgent>();

            agente.radius = 0.45f;
            agente.height = 2f;
            agente.baseOffset = robot.transform.position.y - alturaSuelo;
            agente.speed = robot.velocidad;
            agente.acceleration = 16f;
            agente.angularSpeed = 360f;
            agente.stoppingDistance = 0f;
            agente.autoBraking = false;
            agente.updateRotation = false;
            agente.obstacleAvoidanceType = ObstacleAvoidanceType.LowQualityObstacleAvoidance;
            agente.avoidancePriority = 30 + cantidad;
            EditorUtility.SetDirty(robot.gameObject);
            cantidad++;
        }

        NavMeshTriangulation triangulos = NavMesh.CalculateTriangulation();
        Scene escena = SceneManager.GetActiveScene();
        EditorSceneManager.MarkSceneDirty(escena);
        EditorSceneManager.SaveScene(escena);
        AssetDatabase.SaveAssets();
        Debug.Log("Navegacion lista. Robots con agente: " + cantidad + ". Vertices del mapa: " + triangulos.vertices.Length + ". Altura del suelo: " + alturaSuelo);
    }

    static void Ignorar(GameObject objeto)
    {
        NavMeshModifier modificador = objeto.GetComponent<NavMeshModifier>();
        if (modificador == null) modificador = objeto.AddComponent<NavMeshModifier>();
        modificador.ignoreFromBuild = true;
    }

    // enemigos
    [MenuItem("Instalacion/2 - Agregar kamikazes, jefe y granadas")]
    public static void AgregarNuevos()
    {
        GameObject suelo = GameObject.Find("Suelo");
        GameObject robot7 = GameObject.Find("Robot7");
        if (suelo == null || robot7 == null)
        {
            Debug.LogError("Faltan 'Suelo' o 'Robot7'. Abre SampleScene.");
            return;
        }
        if (GameObject.Find("Navegacion") == null)
        {
            Debug.LogError("Primero ejecuta: Instalacion > 1 - Navegacion para robots");
            return;
        }

        float alturaSuelo = suelo.GetComponent<Renderer>().bounds.max.y;
        Transform padre = robot7.transform.parent;

        // kamikazes
        if (GameObject.Find("Kamikaze1") == null)
        {
            Material cuerpo = CrearMaterial("Kamikaze", new Color(0.45f, 0.05f, 0.05f), new Color(1f, 0.15f, 0.05f) * 1.5f);
            Material ojo = CrearMaterial("KamikazeOjo", new Color(1f, 0.9f, 0.2f), new Color(1f, 0.8f, 0.1f) * 3f);

            Vector3[] puestos =
            {
                new Vector3(10f, alturaSuelo, 13.5f),
                new Vector3(-8f, alturaSuelo, 21f),
                new Vector3(6f, alturaSuelo, 27.5f)
            };

            int creados = 0;
            for (int i = 0; i < puestos.Length; i++)
            {
                if (NavMesh.SamplePosition(puestos[i], out NavMeshHit golpe, 4f, NavMesh.AllAreas))
                {
                    CrearKamikaze("Kamikaze" + (i + 1), golpe.position, padre, cuerpo, ojo);
                    creados++;
                }
                else
                {
                    Debug.LogWarning("Kamikaze" + (i + 1) + ": no hay suelo navegable cerca de " + puestos[i]);
                }
            }
            Debug.Log("Kamikazes creados: " + creados);
        }
        else
        {
            Debug.Log("Los kamikazes ya existen, no se vuelven a crear.");
        }

        // jefe
        if (GameObject.Find("JefeRobot") == null)
        {
            GameObject jefe = Object.Instantiate(robot7);
            jefe.name = "JefeRobot";
            jefe.transform.SetParent(padre, true);

            float y = robot7.transform.position.y;
            Vector3 a = new Vector3(-15f, y, 35f);
            Vector3 b = new Vector3(-4f, y, 35f);
            jefe.transform.position = a;
            jefe.transform.rotation = Quaternion.identity;

            Robot robot = jefe.GetComponent<Robot>();
            robot.puntoA = a;
            robot.puntoB = b;
            robot.vida = 400f;
            robot.velocidad = 3.4f;
            robot.rangoDeteccion = 22f;
            robot.distanciaMinima = 6f;
            robot.cadenciaDisparo = 0.9f;

            // más grande
            foreach (Transform hijo in jefe.transform)
            {
                hijo.localPosition *= 2f;
                hijo.localScale *= 2f;
            }
            BoxCollider caja = jefe.GetComponent<BoxCollider>();
            if (caja != null)
            {
                caja.center = new Vector3(0f, 2.1f, 0f);
                caja.size = new Vector3(2.8f, 4.2f, 2.8f);
            }

            NavMeshAgent agente = jefe.GetComponent<NavMeshAgent>();
            if (agente != null)
            {
                agente.radius = 0.7f;
                agente.height = 3.5f;
                agente.speed = robot.velocidad;
            }

            Jefe scriptJefe = jefe.GetComponent<Jefe>();
            if (scriptJefe == null) scriptJefe = jefe.AddComponent<Jefe>();
            scriptJefe.alturaSuelo = alturaSuelo;
            Debug.Log("Jefe creado.");
        }
        else
        {
            Debug.Log("El jefe ya existe, no se vuelve a crear.");
        }

        // granadas
        JugadorMovimiento jugador = Object.FindFirstObjectByType<JugadorMovimiento>();
        if (jugador != null && jugador.GetComponent<GranadaJugador>() == null)
        {
            jugador.gameObject.AddComponent<GranadaJugador>();
            Debug.Log("Granadas agregadas al jugador (tecla G).");
        }

        Scene escena = SceneManager.GetActiveScene();
        EditorSceneManager.MarkSceneDirty(escena);
        EditorSceneManager.SaveScene(escena);
        AssetDatabase.SaveAssets();
        Debug.Log("Listo: kamikazes, jefe y granadas agregados.");
    }

    static void CrearKamikaze(string nombre, Vector3 posicion, Transform padre, Material cuerpo, Material ojo)
    {
        GameObject raiz = new GameObject(nombre);
        if (padre != null) raiz.transform.SetParent(padre, true);
        raiz.transform.position = posicion;

        SphereCollider zona = raiz.AddComponent<SphereCollider>();
        zona.isTrigger = true;
        zona.center = new Vector3(0f, 0.9f, 0f);
        zona.radius = 0.8f;

        Rigidbody rb = raiz.AddComponent<Rigidbody>();
        rb.isKinematic = true;
        rb.useGravity = false;

        NavMeshAgent agente = raiz.AddComponent<NavMeshAgent>();
        agente.radius = 0.45f;
        agente.height = 1.8f;
        agente.baseOffset = 0f;
        agente.speed = 6.5f;
        agente.acceleration = 24f;
        agente.angularSpeed = 540f;
        agente.stoppingDistance = 0f;
        agente.autoBraking = false;
        agente.updateRotation = false;
        agente.obstacleAvoidanceType = ObstacleAvoidanceType.LowQualityObstacleAvoidance;

        raiz.AddComponent<Kamikaze>();
        Ignorar(raiz);

        // cuerpo
        Pieza(PrimitiveType.Sphere, "Cuerpo", raiz.transform, new Vector3(0f, 0.9f, 0f), Vector3.one * 1.2f, cuerpo);
        Pieza(PrimitiveType.Sphere, "Ojo", raiz.transform, new Vector3(0f, 1f, 0.52f), Vector3.one * 0.35f, ojo);

        // púas
        for (int i = 0; i < 8; i++)
        {
            float angulo = i * 45f * Mathf.Deg2Rad;
            Vector3 direccion = new Vector3(Mathf.Sin(angulo), 0f, Mathf.Cos(angulo));
            GameObject pua = Pieza(PrimitiveType.Cube, "Pua" + i, raiz.transform,
                new Vector3(0f, 0.9f, 0f) + direccion * 0.68f, new Vector3(0.16f, 0.16f, 0.5f), cuerpo);
            pua.transform.localRotation = Quaternion.LookRotation(direccion);
        }

        // luz
        GameObject luzObjeto = new GameObject("Luz");
        luzObjeto.transform.SetParent(raiz.transform, false);
        luzObjeto.transform.localPosition = new Vector3(0f, 0.9f, 0f);
        Light luz = luzObjeto.AddComponent<Light>();
        luz.type = LightType.Point;
        luz.color = new Color(1f, 0.2f, 0.1f);
        luz.range = 4f;
        luz.intensity = 2f;
    }

    static GameObject Pieza(PrimitiveType tipo, string nombre, Transform padre, Vector3 posicionLocal, Vector3 escala, Material material)
    {
        GameObject pieza = GameObject.CreatePrimitive(tipo);
        pieza.name = nombre;
        Collider col = pieza.GetComponent<Collider>();
        if (col != null) Object.DestroyImmediate(col);
        pieza.transform.SetParent(padre, false);
        pieza.transform.localPosition = posicionLocal;
        pieza.transform.localScale = escala;
        pieza.GetComponent<Renderer>().sharedMaterial = material;
        return pieza;
    }

    static Material CrearMaterial(string nombre, Color color, Color emision)
    {
        string ruta = "Assets/Materiales/" + nombre + ".mat";
        Material material = AssetDatabase.LoadAssetAtPath<Material>(ruta);
        if (material == null)
        {
            material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            AssetDatabase.CreateAsset(material, ruta);
        }
        material.SetColor("_BaseColor", color);
        material.EnableKeyword("_EMISSION");
        material.SetColor("_EmissionColor", emision);
        EditorUtility.SetDirty(material);
        return material;
    }
}
