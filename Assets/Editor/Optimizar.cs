using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEditor;
using UnityEditor.SceneManagement;

public static class Optimizar
{
    [MenuItem("Instalacion/Optimizar rendimiento")]
    public static void Hacer()
    {
        // cámara
        Camera camara = Camera.main;
        if (camara != null) camara.farClipPlane = 70f;

        // sombras y vsync por nivel de calidad
        int actual = QualitySettings.GetQualityLevel();
        for (int i = 0; i < QualitySettings.names.Length; i++)
        {
            QualitySettings.SetQualityLevel(i, false);
            QualitySettings.vSyncCount = 1;
            UniversalRenderPipelineAsset asset = QualitySettings.renderPipeline as UniversalRenderPipelineAsset;
            if (asset == null) continue;
            SerializedObject so = new SerializedObject(asset);
            so.FindProperty("m_SoftShadowsSupported").boolValue = false;
            so.FindProperty("m_ShadowCascadeCount").intValue = 1;
            so.FindProperty("m_ShadowDistance").floatValue = 30f;
            so.FindProperty("m_MainLightShadowmapResolution").intValue = 1024;
            so.ApplyModifiedProperties();
            EditorUtility.SetDirty(asset);
        }
        QualitySettings.SetQualityLevel(actual, false);

        // bloom más liviano
        VolumeProfile perfil = AssetDatabase.LoadAssetAtPath<VolumeProfile>("Assets/Settings/SampleSceneProfile.asset");
        if (perfil != null && perfil.TryGet(out UnityEngine.Rendering.Universal.Bloom bloom))
        {
            bloom.highQualityFiltering.Override(false);
            bloom.downscale.Override(BloomDownscaleMode.Quarter);
            EditorUtility.SetDirty(perfil);
        }

        AssetDatabase.SaveAssets();
        EditorSceneManager.MarkSceneDirty(UnityEngine.SceneManagement.SceneManager.GetActiveScene());
        EditorSceneManager.SaveOpenScenes();
        Debug.Log("Rendimiento optimizado");
    }
}
