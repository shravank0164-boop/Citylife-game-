using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class Builder
{
    private const string ScenePath = "Assets/Main.unity";
    private const string OutputPath = "Builds/CityLife.apk";

    // Configure this as the Unity Build Automation Pre-export Method:
    // Builder.PreExport
    public static void PreExport()
    {
        PrepareProject();
        Debug.Log("CityLife: cloud-build preparation completed.");
    }

    [MenuItem("City Life/Prepare Android Build")]
    public static void PrepareProject()
    {
        Directory.CreateDirectory("Assets");

        if (!File.Exists(ScenePath))
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            if (!EditorSceneManager.SaveScene(scene, ScenePath))
                throw new IOException("Could not create " + ScenePath);
            AssetDatabase.Refresh();
        }

        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene(ScenePath, true)
        };

        PlayerSettings.productName = "CityLife";
        PlayerSettings.companyName = "CityLife Studio";
        PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, "com.citylife.mobile");
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel26;
        PlayerSettings.activeInputHandler = ActiveInputHandling.Both;
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
        PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
        EditorUserBuildSettings.buildAppBundle = false;
    }

    [MenuItem("City Life/Build APK")]
    public static void BuildAndroid()
    {
        PrepareProject();
        Directory.CreateDirectory("Builds");

        var options = new BuildPlayerOptions
        {
            scenes = new[] { ScenePath },
            locationPathName = OutputPath,
            target = BuildTarget.Android,
            options = BuildOptions.None
        };

        BuildReport report = BuildPipeline.BuildPlayer(options);
        Debug.Log("CityLife APK build result: " + report.summary.result);

        if (report.summary.result != BuildResult.Succeeded)
            throw new BuildFailedException("CityLife Android build failed. Check the Editor log.");
    }
}
