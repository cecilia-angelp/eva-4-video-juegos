using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

// Herramienta del editor: pone las fotos del robot como carteles planos
// (sin estirarse) que siempre miran al jugador.
// Menú: Instalacion > Arreglar robots (se puede ejecutar varias veces)
public static class ArreglarRobots
{
    [MenuItem("Instalacion/Arreglar robots")]
    public static void Arreglar()
    {
        Texture2D fotoTorso = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Texturas/torzo.png");
        Texture2D fotoCabeza = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Texturas/cabeza.png");
        if (fotoTorso == null || fotoCabeza == null)
        {
            Debug.LogError("No encuentro Assets/Texturas/torzo.png o cabeza.png");
            return;
        }

        Material matTorso = CrearMaterial("RobotTorso", fotoTorso);
        Material matCabeza = CrearMaterial("RobotCabeza", fotoCabeza);
        Mesh plano = Resources.GetBuiltinResource<Mesh>("Quad.fbx");

        int cantidad = 0;
        foreach (Robot robot in Object.FindObjectsByType<Robot>(FindObjectsSortMode.None))
        {
            foreach (Transform hijo in robot.transform)
            {
                if (hijo.name == "Cuerpo") Cartel(hijo, plano, matTorso, new Vector3(0f, 0.6f, 0f), new Vector3(1.2f, 1.1f, 1f));
                else if (hijo.name == "Cabeza") Cartel(hijo, plano, matCabeza, new Vector3(0f, 1.55f, 0f), new Vector3(1.06f, 0.85f, 1f));
                else if (hijo.name == "Ojo" || hijo.name == "Antena") hijo.gameObject.SetActive(false);
            }

            // la zona de daño cubre la nueva altura
            BoxCollider caja = robot.GetComponent<BoxCollider>();
            if (caja != null)
            {
                caja.center = new Vector3(0f, 1.05f, 0f);
                caja.size = new Vector3(1.4f, 2.1f, 1.4f);
            }
            EditorUtility.SetDirty(robot.gameObject);
            cantidad++;
        }

        Scene escena = SceneManager.GetActiveScene();
        EditorSceneManager.MarkSceneDirty(escena);
        EditorSceneManager.SaveScene(escena);
        Debug.Log("Robots arreglados: " + cantidad);
    }

    static void Cartel(Transform pieza, Mesh plano, Material material, Vector3 posicion, Vector3 escala)
    {
        pieza.GetComponent<MeshFilter>().sharedMesh = plano;
        pieza.GetComponent<Renderer>().sharedMaterial = material;
        pieza.localPosition = posicion;
        pieza.localScale = escala;
        pieza.localRotation = Quaternion.identity;
        if (pieza.GetComponent<MirarCamara>() == null) pieza.gameObject.AddComponent<MirarCamara>();
        Collider colision = pieza.GetComponent<Collider>();
        if (colision != null) Object.DestroyImmediate(colision);
    }

    static Material CrearMaterial(string nombre, Texture2D foto)
    {
        string ruta = "Assets/Materiales/" + nombre + ".mat";
        Material material = AssetDatabase.LoadAssetAtPath<Material>(ruta);
        if (material == null)
        {
            material = new Material(Shader.Find("Universal Render Pipeline/Unlit"));
            AssetDatabase.CreateAsset(material, ruta);
        }
        material.SetTexture("_BaseMap", foto);
        material.SetColor("_BaseColor", Color.white);
        // fondo transparente recortado
        material.SetFloat("_AlphaClip", 1f);
        material.SetFloat("_Cutoff", 0.5f);
        material.SetFloat("_Cull", 0f);
        material.EnableKeyword("_ALPHATEST_ON");
        material.renderQueue = 2450;
        EditorUtility.SetDirty(material);
        return material;
    }
}
