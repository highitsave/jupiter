using System;
using System.IO;
using System.Reflection;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Creates seven scene shells and exposes a WebGL build menu command.</summary>
public static class SceneScaffolder
{
    private static readonly string[] Names = { "CameraRoom", "Armory", "LowerDeck", "Cockpit", "CaseStand", "Confrontation", "EscapePod" };
    private static readonly string[] Behaviours = { "CameraRoomScene", "ArmoryScene", "LowerDeck", "Cockpit", "CaseStand", "Confrontation", "EscapePod" };

    [MenuItem("Jupiter/Scaffold 7 Scenes")]
    public static void Scaffold()
    {
        Directory.CreateDirectory("Assets/Scenes");
        var buildScenes = new EditorBuildSettingsScene[Names.Length];
        for (int i = 0; i < Names.Length; i++)
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            scene.name = Names[i];
            var light = new GameObject("Key Light", typeof(Light));
            light.GetComponent<Light>().type = LightType.Directional;
            light.transform.rotation = Quaternion.Euler(45f, -25f, 0f);
            var floor = GameObject.CreatePrimitive(PrimitiveType.Cube);
            floor.name = Names[i] + " Floor"; floor.transform.position = new Vector3(0, -.15f, 0); floor.transform.localScale = new Vector3(12, .3f, 24);
            var player = new GameObject("PlayerRig", typeof(CharacterController)); player.transform.position = new Vector3(0, 1, -3);
            var camera = new GameObject("Player Camera", typeof(Camera), typeof(AudioListener));
            camera.transform.SetParent(player.transform, false); camera.transform.localPosition = new Vector3(0, .65f, 0); camera.tag = "MainCamera";
            var root = new GameObject(Names[i] + " Gameplay");
            var behaviour = FindBehaviour(Behaviours[i]); if (behaviour != null) root.AddComponent(behaviour);
            for (int n = 0; n < 4; n++)
            {
                var marker = GameObject.CreatePrimitive(PrimitiveType.Cube); marker.name = Names[i] + " Set Piece " + (n + 1);
                marker.transform.position = new Vector3((n - 1.5f) * 2f, .5f, 2f + n * 2f); marker.transform.localScale = new Vector3(1.2f, 1f, .25f);
            }
            string path = "Assets/Scenes/" + Names[i] + ".unity";
            EditorSceneManager.SaveScene(scene, path); buildScenes[i] = new EditorBuildSettingsScene(path, true);
        }
        EditorBuildSettings.scenes = buildScenes; AssetDatabase.Refresh();
        EditorUtility.DisplayDialog("Jupiter", "Created seven scenes in Assets/Scenes and added them to Build Settings.", "OK");
    }

    private static Type FindBehaviour(string name)
    {
        foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
        {
            Type[] types; try { types = assembly.GetTypes(); } catch (ReflectionTypeLoadException e) { types = e.Types.Where(t => t != null).ToArray(); }
            foreach (var type in types) if (type.Name == name && typeof(MonoBehaviour).IsAssignableFrom(type)) return type;
        }
        return null;
    }

    [MenuItem("Jupiter/Build WebGL")]
    public static void BuildWebGL()
    {
        var scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();
        if (scenes.Length == 0) { EditorUtility.DisplayDialog("Jupiter", "Run Jupiter/Scaffold 7 Scenes first.", "OK"); return; }
        Directory.CreateDirectory("Builds/WebGL");
        var options = new BuildPlayerOptions { scenes = scenes, locationPathName = "Builds/WebGL", target = BuildTarget.WebGL, options = BuildOptions.None };
        BuildReport report = BuildPipeline.BuildPlayer(options);
        if (report.summary.result != BuildResult.Succeeded) Debug.LogError("WebGL build failed: " + report.summary.result + " — see Console/build report.");
        else Debug.Log("Jupiter WebGL build complete: " + Path.GetFullPath("Builds/WebGL"));
    }
}
