#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.Rendering;

public static class SetupProject_URP_Cinemachine
{
    [MenuItem("SilentVein/Setup/Configure URP & Create Scenes")]
    public static void ConfigureAndCreateScenes()
    {
        // Ensure URP asset exists
        var urpAsset = ScriptableObject.CreateInstance<UniversalRenderPipelineAsset>();
        AssetDatabase.CreateAsset(urpAsset, "Assets/Settings/URP_Asset.asset");
        GraphicsSettings.renderPipelineAsset = urpAsset;
        QualitySettings.renderPipeline = urpAsset;

        // Create base scenes
        CreateEmptyScene("Assets/Scenes/Boot.unity");
        CreateEmptyScene("Assets/Scenes/MainMenu.unity");
        CreateEmptyScene("Assets/Scenes/Prologue.unity");
        CreateEmptyScene("Assets/Scenes/HospitalL1.unity");
        CreateEmptyScene("Assets/Scenes/FractureOverlay.unity");
        CreateEmptyScene("Assets/Scenes/BossArena.unity");

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("URP configured and scenes created.");
    }

    private static void CreateEmptyScene(string path)
    {
        var scene = UnityEditor.SceneManagement.EditorSceneManager.NewScene(UnityEditor.SceneManagement.NewSceneSetup.EmptyScene);
        UnityEditor.SceneManagement.EditorSceneManager.SaveScene(scene, path);
    }
}
#endif