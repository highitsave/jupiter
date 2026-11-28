using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

/// <summary>Builds enabled scenes into the project's Builds/WebGL folder.</summary>
public static class BuildWebGL
{
    private const string OutputDirectory = "Builds/WebGL";

    [MenuItem("Jupiter/Build WebGL")]
    public static void Build()
    {
        var scenes = EditorBuildSettings.scenes
            .Where(scene => scene.enabled && File.Exists(scene.path))
            .Select(scene => scene.path)
            .ToArray();
        if (scenes.Length == 0)
        {
            EditorUtility.DisplayDialog("Jupiter WebGL", "No enabled scenes found. Run Jupiter > Scaffold 7 Scenes first.", "OK");
            return;
        }
        if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.WebGL, BuildTarget.WebGL))
        {
            EditorUtility.DisplayDialog("Jupiter WebGL", "Install the WebGL Build Support module for this Unity Editor, then retry.", "OK");
            return;
        }
        Directory.CreateDirectory(OutputDirectory);
        var options = new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = Path.Combine(OutputDirectory, "index.html"),
            target = BuildTarget.WebGL,
            options = BuildOptions.None
        };
        BuildReport report = BuildPipeline.BuildPlayer(options);
        if (report.summary.result == BuildResult.Succeeded)
            Debug.Log($"Jupiter WebGL build succeeded: {report.summary.totalSize} bytes at {Path.GetFullPath(OutputDirectory)}");
        else
            Debug.LogError($"Jupiter WebGL build {report.summary.result}; inspect the Build Report and Console.");
    }

    [MenuItem("Jupiter/Build WebGL", true)]
    private static bool ValidateBuild() => !EditorApplication.isCompiling && !EditorApplication.isPlaying;
}
