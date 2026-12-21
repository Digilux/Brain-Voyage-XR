#if UNITY_ANDROID
using System.IO;
using System.Xml;
using UnityEditor.Android;
using UnityEngine;

/// <summary>
/// Removes unused Android permissions from the final APK without replacing
/// Unity's own AndroidManifest. Runs automatically on every Android build.
///
/// Place in any Editor folder (e.g. Assets/Editor). No setup needed.
/// </summary>
public class StripUnwantedPermissions : IPostGenerateGradleAndroidProject
{
    public int callbackOrder => 999;

    // Pulled in by NativeGallery (inside VideoPlayerUIToolKit) — not used by this app
    private static readonly string[] PermissionsToRemove =
    {
        "android.permission.READ_EXTERNAL_STORAGE",
        "android.permission.WRITE_EXTERNAL_STORAGE",
        "android.permission.READ_MEDIA_IMAGES",
        "android.permission.READ_MEDIA_VIDEO",
        "android.permission.READ_MEDIA_AUDIO",
        "com.oculus.permission.EYE_TRACKING",
        "com.oculus.permission.USE_SCENE",      
        "com.oculus.permission.USE_ANCHOR_API",
    };

    // Feature declarations that need a permission we removed
    private static readonly string[] FeaturesToRemove =
    {
        "oculus.software.eye_tracking",
    };

    private const string AndroidNs = "http://schemas.android.com/apk/res/android";
    private const string ToolsNs = "http://schemas.android.com/tools";
    private const string XmlnsNs = "http://www.w3.org/2000/xmlns/";

    public void OnPostGenerateGradleAndroidProject(string path)
    {
        // 'path' is the unityLibrary module; the app module (highest merge priority) is 'launcher'
        string manifestPath = Path.Combine(path, "..", "launcher", "src", "main", "AndroidManifest.xml");
        if (!File.Exists(manifestPath))
        {
            Debug.LogWarning($"[StripUnwantedPermissions] Launcher manifest not found at {manifestPath}");
            return;
        }

        var doc = new XmlDocument();
        doc.Load(manifestPath);
        XmlElement manifest = doc.DocumentElement;

        if (!manifest.HasAttribute("xmlns:tools"))
            manifest.SetAttribute("xmlns:tools", XmlnsNs, ToolsNs);

        foreach (string perm in PermissionsToRemove)
        {
            XmlElement el = doc.CreateElement("uses-permission");

            XmlAttribute nameAttr = doc.CreateAttribute("android", "name", AndroidNs);
            nameAttr.Value = perm;
            el.Attributes.Append(nameAttr);

            XmlAttribute nodeAttr = doc.CreateAttribute("tools", "node", ToolsNs);
            nodeAttr.Value = "remove";
            el.Attributes.Append(nodeAttr);

            manifest.PrependChild(el);
        }

        foreach (string feature in FeaturesToRemove)
        {
            XmlElement el = doc.CreateElement("uses-feature");

            XmlAttribute nameAttr = doc.CreateAttribute("android", "name", AndroidNs);
            nameAttr.Value = feature;
            el.Attributes.Append(nameAttr);

            XmlAttribute nodeAttr = doc.CreateAttribute("tools", "node", ToolsNs);
            nodeAttr.Value = "remove";
            el.Attributes.Append(nodeAttr);

            manifest.PrependChild(el);
        }

        doc.Save(manifestPath);
        Debug.Log($"[StripUnwantedPermissions] Marked {PermissionsToRemove.Length} permissions and {FeaturesToRemove.Length} features for removal.");
    }
}
#endif
