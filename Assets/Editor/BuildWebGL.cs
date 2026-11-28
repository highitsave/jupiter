using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

/// <summary>Builds the project's enabled scenes for WebGL.</summary>
public static class BuildWebGL
{
    private const string OutputDirectory = "Build/WebGL";

    [MenuItem("Jupiter/Build WebGL")]
    public static void Build()
    {
        var scenes = EditorBuildSettings.scenes;
        if (scenes == null || scenes.Length == 0)
        {
            Debug.LogError("No scenes are enabled in Build Settings.");
            return;
        }

        Directory.CreateDirectory(OutputDirectory);
        var options = new BuildPlayerOptions
        {
            scenes = System.Array.ConvertAll(scenes, scene => scene.path),
            locationPathName = Path.Combine(OutputDirectory, "index.html"),
            target = BuildTarget.WebGL,
            options = BuildOptions.None
        };

        BuildReport report = BuildPipeline.BuildPlayer(options);
        if (report.summary.result == BuildResult.Succeeded)
            Debug.Log($"WebGL build succeeded: {report.summary.totalSize} bytes at {options.locationPathName}");
        else
            Debug.LogError($"WebGL build failed: {report.summary.result}");
    }
}
