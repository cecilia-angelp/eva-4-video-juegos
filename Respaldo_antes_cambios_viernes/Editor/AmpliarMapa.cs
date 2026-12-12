using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

// Herramienta del editor: agrega un ala nueva al norte del mapa.
// NO borra nada. Copia los objetos que ya existen (así conservan tus texturas).
// Menú: Instalacion > Ampliar mapa (ejecutar una sola vez)
public static class AmpliarMapa
{
    static Transform nivel;
    static GameObject plantillaPared;

    [MenuItem("Instalacion/Ampliar mapa")]
    public static void Ampliar()
    {
        if (GameObject.Find("AlaNorte") != null)
        {
            Debug.LogWarning("El mapa ya fue ampliado (existe AlaNorte). No se hizo nada.");
            return;
        }

        GameObject niv = GameObject.Find("Nivel");
        GameObject suelo = GameObject.Find("Suelo");
        GameObject paredNorte = GameObject.Find("ParedNorte");
        GameObject mesa1 = GameObject.Find("Mesa1");
        GameObject mesa2 = GameObject.Find("Mesa2");
        GameObject robot1 = GameObject.Find("Robot1");
        GameObject modulo1 = GameObject.Find("Modulo1");
        GameObject puerta = GameObject.Find("PuertaEmergencia");
        ControlJuego control = Object.FindFirstObjectByType<ControlJuego>();
        if (niv == null || suelo == null || paredNorte == null || mesa1 == null || mesa2 == null ||
            robot1 == null || modulo1 == null || puerta == null || control == null)
        {
            Debug.LogError("Faltan objetos del nivel. Abre SampleScene.");
            return;
        }
        nivel = niv.transform;
        plantillaPared = paredNorte;

        // contenedor del ala nueva
        GameObject ala = new GameObject("AlaNorte");
        ala.transform.SetParent(nivel, false);
        Transform padre = ala.transform;

        float altoPared = paredNorte.transform.localScale.y;
        float yPared = paredNorte.transform.position.y;
        float grosor = paredNorte.transform.localScale.z;

        // suelo del ala (x: -18 a 18, z: 10 a 40)
        GameObject sueloAla = Copiar(suelo, "SueloAla", padre);
        sueloAla.transform.position = new Vector3(0f, suelo.transform.position.y, 25f);
        sueloAla.transform.localScale = new Vector3(36f, suelo.transform.localScale.y, 30f);

        // pared norte vieja: se parte en dos para dejar una entrada de 4 m (x de -2 a 2)
        PonerPared(paredNorte, -10.25f, -2f, 10f, yPared, altoPared, grosor);
        GameObject paredNorteDer = Copiar(paredNorte, "ParedNorteDerecha", padre);
        PonerPared(paredNorteDer, 2f, 10.25f, 10f, yPared, altoPared, grosor);

        // paredes exteriores del ala
        Pared("AlaParedSurIzq", padre, -18.25f, -10.25f, 10f, yPared, altoPared, grosor);
        Pared("AlaParedSurDer", padre, 10.25f, 18.25f, 10f, yPared, altoPared, grosor);
        Pared("AlaParedNorte", padre, -18.25f, 18.25f, 40f, yPared, altoPared, grosor);
        ParedLateral("AlaParedOeste", padre, -18f, 9.75f, 40.25f, yPared, altoPared, grosor);
        ParedLateral("AlaParedEste", padre, 18f, 9.75f, 40.25f, yPared, altoPared, grosor);

        // paredes interiores (zigzag: obligan a recorrer toda el ala)
        Pared("AlaParedInterior1", padre, -18f, 8f, 17f, yPared, altoPared, grosor);
        Pared("AlaParedInterior2", padre, -8f, 18f, 24f, yPared, altoPared, grosor);
        Pared("AlaParedInterior3", padre, -18f, 8f, 31f, yPared, altoPared, grosor);

        // mesas como cobertura
        Mesa(mesa1, "AlaMesa1", padre, new Vector3(-12f, mesa1.transform.position.y, 15f));
        Mesa(mesa1, "AlaMesa2", padre, new Vector3(13f, mesa1.transform.position.y, 13.5f));
        Mesa(mesa2, "AlaMesa3", padre, new Vector3(0f, mesa2.transform.position.y, 22.2f));
        Mesa(mesa1, "AlaMesa4", padre, new Vector3(-12f, mesa1.transform.position.y, 29.5f));
        Mesa(mesa2, "AlaMesa5", padre, new Vector3(12f, mesa2.transform.position.y, 29.5f));
        Mesa(mesa2, "AlaMesa6", padre, new Vector3(4f, mesa2.transform.position.y, 33.5f));
        Mesa(mesa2, "AlaMesa7", padre, new Vector3(10f, mesa2.transform.position.y, 36f));

        // robots nuevos (copias de Robot1, patrullan y disparan)
        float yRobot = robot1.transform.position.y;
        CrearRobot(robot1, "Robot3", padre, new Vector3(-14f, yRobot, 12.5f), new Vector3(6f, yRobot, 12.5f));
        CrearRobot(robot1, "Robot4", padre, new Vector3(-12f, yRobot, 19.5f), new Vector3(14f, yRobot, 19.5f));
        CrearRobot(robot1, "Robot5", padre, new Vector3(-14f, yRobot, 26.5f), new Vector3(10f, yRobot, 26.5f));
        CrearRobot(robot1, "Robot6", padre, new Vector3(-10f, yRobot, 34f), new Vector3(14f, yRobot, 34f));
        CrearRobot(robot1, "Robot7", padre, new Vector3(14f, yRobot, 37.5f), new Vector3(-10f, yRobot, 37.5f));

        // módulos nuevos (copias de Modulo1)
        float yModulo = modulo1.transform.position.y;
        Copiar(modulo1, "Modulo4", padre).transform.position = new Vector3(-15f, yModulo, 26.5f);
        Copiar(modulo1, "Modulo5", padre).transform.position = new Vector3(15f, yModulo, 36f);

        // celdas de energía (recuperan vida)
        Material matCelda = CrearMaterialCelda();
        CrearCelda("Celda1", padre, new Vector3(-10f, 1f, 20.5f), matCelda);
        CrearCelda("Celda2", padre, new Vector3(14f, 1f, 27.5f), matCelda);
        CrearCelda("Celda3", padre, new Vector3(-8f, 1f, 36.5f), matCelda);

        // la puerta pasa al final del ala nueva
        Vector3 posPuerta = puerta.transform.position;
        puerta.transform.position = new Vector3(-14f, posPuerta.y, 39.6f);

        // reglas más duras
        control.modulosNecesarios = 5;
        control.drenajePorSegundo = 0.45f;
        EditorUtility.SetDirty(control);

        // guardar
        Scene escena = SceneManager.GetActiveScene();
        EditorSceneManager.MarkSceneDirty(escena);
        EditorSceneManager.SaveScene(escena);
        Debug.Log("Mapa ampliado: ala norte, 5 robots nuevos, 2 módulos, 3 celdas. Módulos necesarios: 5.");
    }

    // ---------- Ayudantes ----------

    static GameObject Copiar(GameObject original, string nombre, Transform padre)
    {
        GameObject copia = Object.Instantiate(original, padre);
        copia.name = nombre;
        return copia;
    }

    static void PonerPared(GameObject pared, float xMin, float xMax, float z, float y, float alto, float grosor)
    {
        pared.transform.position = new Vector3((xMin + xMax) / 2f, y, z);
        pared.transform.localScale = new Vector3(xMax - xMin, alto, grosor);
    }

    static void Pared(string nombre, Transform padre, float xMin, float xMax, float z, float y, float alto, float grosor)
    {
        GameObject pared = Copiar(plantillaPared, nombre, padre);
        PonerPared(pared, xMin, xMax, z, y, alto, grosor);
    }

    static void ParedLateral(string nombre, Transform padre, float x, float zMin, float zMax, float y, float alto, float grosor)
    {
        GameObject pared = Copiar(plantillaPared, nombre, padre);
        pared.transform.position = new Vector3(x, y, (zMin + zMax) / 2f);
        pared.transform.localScale = new Vector3(grosor, alto, zMax - zMin);
    }

    static void Mesa(GameObject original, string nombre, Transform padre, Vector3 posicion)
    {
        Copiar(original, nombre, padre).transform.position = posicion;
    }

    static void CrearRobot(GameObject original, string nombre, Transform padre, Vector3 a, Vector3 b)
    {
        GameObject copia = Copiar(original, nombre, padre);
        copia.transform.position = a;
        copia.transform.rotation = Quaternion.identity;
        Robot robot = copia.GetComponent<Robot>();
        robot.puntoA = a;
        robot.puntoB = b;
    }

    static Material CrearMaterialCelda()
    {
        string ruta = "Assets/Materiales/Celda.mat";
        Material material = AssetDatabase.LoadAssetAtPath<Material>(ruta);
        if (material == null)
        {
            material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            AssetDatabase.CreateAsset(material, ruta);
        }
        Color verde = new Color(0.2f, 1f, 0.3f);
        material.SetColor("_BaseColor", verde);
        material.EnableKeyword("_EMISSION");
        material.SetColor("_EmissionColor", verde * 2f);
        EditorUtility.SetDirty(material);
        return material;
    }

    static void CrearCelda(string nombre, Transform padre, Vector3 posicion, Material material)
    {
        GameObject celda = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        celda.name = nombre;
        celda.transform.SetParent(padre, false);
        celda.transform.position = posicion;
        celda.transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);
        celda.GetComponent<Renderer>().sharedMaterial = material;
        celda.GetComponent<SphereCollider>().isTrigger = true;
        celda.AddComponent<Celda>();
        Light luz = celda.AddComponent<Light>();
        luz.type = LightType.Point;
        luz.color = new Color(0.2f, 1f, 0.3f);
        luz.range = 4f;
        luz.intensity = 2f;
    }
}
