using System.IO;
using UnityEditor;
using UnityEditor.Callbacks;

/// <summary>
/// Caps WebGL devicePixelRatio to 1.5 so high-DPI mobile screens (e.g. iPhones) stay smooth.
/// </summary>
public static class WebGLMobilePostProcessor
{
    [PostProcessBuild]
    public static void OnPostProcessBuild(BuildTarget target, string pathToBuiltProject)
    {
        if (target != BuildTarget.WebGL) return;

        string indexPath = Path.Combine(pathToBuiltProject, "index.html");
        if (!File.Exists(indexPath)) return;

        string html = File.ReadAllText(indexPath);
        const string marker = "var config = {";
        const string capLine = "var config = {\n        devicePixelRatio: Math.min(window.devicePixelRatio || 1, 1.5),";
        if (html.Contains(marker) && !html.Contains("devicePixelRatio:"))
        {
            html = html.Replace(marker, capLine);
            File.WriteAllText(indexPath, html);
        }
    }
}
