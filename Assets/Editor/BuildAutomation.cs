using UnityEngine;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;

public class BuildAutomation
{
    [MenuItem("Tools/Build with Cloud Build")]
    public static void BuildWithCloudBuild()
    {
        EditorUtility.DisplayDialog("Cloud Build Required",
            "Local Android SDK is not properly configured.\n\n" +
            "We'll use Unity Cloud Build instead (no SDK needed):\n\n" +
            "1. Open: https://cloud.unity.com\n" +
            "2. Select 'Push to Go' project\n" +
            "3. Go to Build Targets\n" +
            "4. Create 'FireTV' target → Add AMAZON_FIRE_TV define\n" +
            "5. Create 'FireTablet' target → Leave define empty\n" +
            "6. Click play button to build each\n\n" +
            "Cloud Build handles all SDK requirements automatically.",
            "Open Cloud Build");

        System.Diagnostics.Process.Start("https://cloud.unity.com");
    }

    private static string GetBuildOutputPath(string buildName)
    {
        return System.IO.Path.Combine(System.IO.Directory.GetParent(Application.dataPath).FullName, "Builds", $"{buildName}.apk");
    }

    private static string[] GetScenes()
    {
        string[] scenes = new string[EditorBuildSettings.scenes.Length];
        for (int i = 0; i < EditorBuildSettings.scenes.Length; i++)
        {
            scenes[i] = EditorBuildSettings.scenes[i].path;
        }
        return scenes;
    }
}
