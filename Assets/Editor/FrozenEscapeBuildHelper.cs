#if UNITY_EDITOR
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace FrozenEscape.EditorTools
{
    /// <summary>
    /// One-click and CLI-compatible Unity BuildPipeline helper for Frozen Escape: Mission Santa.
    /// Outputs builds into the gitignored Builds/ folder.
    /// </summary>
    public static class FrozenEscapeBuildHelper
    {
        private const string WindowsBuildDir = "Builds/Windows";
        private const string WindowsExePath = "Builds/Windows/FrozenEscape.exe";
        private const string WebGLBuildDir = "Builds/WebGL";

        [MenuItem("Frozen Escape/3. Build Windows PC (.exe)", priority = 20)]
        public static void BuildWindows()
        {
            if (!Application.isBatchMode)
            {
                EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo();
            }

            string[] scenes = GetEnabledScenes();
            if (scenes.Length == 0)
            {
                Debug.LogError("[Frozen Escape Build] No enabled scenes found in EditorBuildSettings!");
                return;
            }

            Directory.CreateDirectory(WindowsBuildDir);
            PlayerSettings.productName = "Frozen Escape - Mission Santa";

            BuildPlayerOptions options = new BuildPlayerOptions
            {
                scenes = scenes,
                locationPathName = WindowsExePath,
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.None
            };

            BuildReport report = BuildPipeline.BuildPlayer(options);
            LogBuildResult("Windows x64", WindowsExePath, report);
        }

        [MenuItem("Frozen Escape/4. Build WebGL", priority = 21)]
        public static void BuildWebGL()
        {
            if (!Application.isBatchMode)
            {
                EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo();
            }

            string[] scenes = GetEnabledScenes();
            if (scenes.Length == 0)
            {
                Debug.LogError("[Frozen Escape Build] No enabled scenes found in EditorBuildSettings!");
                return;
            }

            Directory.CreateDirectory(WebGLBuildDir);
            PlayerSettings.productName = "Frozen Escape - Mission Santa";

            BuildPlayerOptions options = new BuildPlayerOptions
            {
                scenes = scenes,
                locationPathName = WebGLBuildDir,
                target = BuildTarget.WebGL,
                options = BuildOptions.None
            };

            BuildReport report = BuildPipeline.BuildPlayer(options);
            LogBuildResult("WebGL", WebGLBuildDir, report);
        }

        private static string[] GetEnabledScenes()
        {
            return EditorBuildSettings.scenes
                .Where(s => s.enabled && !string.IsNullOrEmpty(s.path))
                .Select(s => s.path)
                .ToArray();
        }

        private static void LogBuildResult(string targetName, string outputPath, BuildReport report)
        {
            BuildSummary summary = report.summary;
            if (summary.result == BuildResult.Succeeded)
            {
                string fullPath = Path.GetFullPath(outputPath);
                Debug.Log($"[Frozen Escape Build] {targetName} build SUCCEEDED ({summary.totalSize / (1024f * 1024f):F1} MB) -> {fullPath}");
                if (!Application.isBatchMode)
                {
                    EditorUtility.RevealInFinder(fullPath);
                }
            }
            else
            {
                Debug.LogError($"[Frozen Escape Build] {targetName} build FAILED: {summary.result} (Errors: {summary.totalErrors})");
            }
        }
    }
}
#endif
