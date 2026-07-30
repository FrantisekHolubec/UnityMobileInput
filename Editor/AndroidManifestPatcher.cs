#if UNITY_EDITOR && UNITY_ANDROID
using UnityEngine;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using UnityEditor.Android;

namespace UMI {
    public class AndroidManifestPatcher : IPostGenerateGradleAndroidProject {
        public int callbackOrder => 0;

        static readonly XNamespace Android = "http://schemas.android.com/apk/res/android";

        public void OnPostGenerateGradleAndroidProject(string path) {
            var candidates = new[] {
                Path.Combine(path, "src", "main", "AndroidManifest.xml"),
                Path.Combine(Path.GetDirectoryName(path) ?? path, "launcher", "src", "main", "AndroidManifest.xml")
            };
            var patched = false;
            foreach (var manifestPath in candidates) {
                if (File.Exists(manifestPath) && TryPatch(manifestPath)) {
                    patched = true;
                }
            }
            if (!patched) {
                Debug.LogWarning("[UMI] Unable to locate the main launcher activity in the generated AndroidManifest.xml. Please refer to the documentation and apply the required changes manually.");
            }
        }

        static bool TryPatch(string manifestPath) {
            var doc = XDocument.Load(manifestPath);
            // Match by intent-filter rather than activity name, so this covers both the
            // classic UnityPlayerActivity and the GameActivity entry point (2023.1+).
            var activity = doc
                .Descendants("activity")
                .FirstOrDefault(a =>
                    a.Elements("intent-filter").Any(f =>
                        f.Elements("action")
                        .Any(x => (string)x.Attribute(Android + "name") == "android.intent.action.MAIN") &&
                        f.Elements("category")
                        .Any(x => (string)x.Attribute(Android + "name") == "android.intent.category.LAUNCHER")
                    )
                );
            if (activity == null) {
                return false;
            }
            activity.SetAttributeValue(Android + "windowSoftInputMode", "adjustNothing");
            SetMetaData(activity, "unityplayer.ForwardNativeEventsToDalvik", "true");
            doc.Save(manifestPath);
#if UMI_DEBUG
            Debug.Log($"[UMI] patched {manifestPath}");
#endif
            return true;
        }

        static void SetMetaData(XElement activity, string name, string value) {
            var existing = activity
                .Elements("meta-data")
                .FirstOrDefault(x => (string)x.Attribute(Android + "name") == name);
            if (existing == null) {
                existing = new XElement("meta-data");
                existing.SetAttributeValue(Android + "name", name);
                activity.Add(existing);
            }
            existing.SetAttributeValue(Android + "value", value);
        }
    }
}
#endif
