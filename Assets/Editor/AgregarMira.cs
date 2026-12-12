using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

public static class AgregarMira
{
    [MenuItem("Instalacion/Agregar mira dinamica")]
    public static void Agregar()
    {
        GameObject interfaz = GameObject.Find("Interfaz");
        GameObject camaraObjeto = GameObject.Find("Camara Principal");
        if (interfaz == null || camaraObjeto == null)
        {
            Debug.LogError("Faltan Interfaz o Camara Principal. Abre SampleScene.");
            return;
        }

        // mira nueva
        MiraDinamica mira = interfaz.GetComponent<MiraDinamica>();
        if (mira == null) mira = interfaz.AddComponent<MiraDinamica>();
        mira.camara = camaraObjeto.GetComponent<Camera>();

        // mira vieja
        foreach (Transform hijo in interfaz.transform)
        {
            if (hijo.name == "Mira") hijo.gameObject.SetActive(false);
        }

        EditorUtility.SetDirty(interfaz);
        Scene escena = SceneManager.GetActiveScene();
        EditorSceneManager.MarkSceneDirty(escena);
        EditorSceneManager.SaveScene(escena);
        Debug.Log("Mira dinamica agregada.");
    }
}
