using UnityEditor;
using UnityEditor.Build;
using UnityEngine;

namespace BistroSort.Editor
{
    [InitializeOnLoad]
    public static class BistroAppIconSetup
    {
        public const string AppIconPath = "Assets/_BistroSort/Art/AppIcon.png";

        static BistroAppIconSetup()
        {
            EditorApplication.delayCall += EnsureDefaultIconAssigned;
        }

        private static void EnsureDefaultIconAssigned()
        {
            var existing = PlayerSettings.GetIcons(NamedBuildTarget.Unknown, IconKind.Application);
            if (existing != null && existing.Length > 0 && existing[0] != null)
            {
                return;
            }
            ApplyAppIcon(logResult: false);
        }

        [MenuItem("Bistro Sort/Apply App Icon")]
        public static void ApplyAppIconMenu()
        {
            ApplyAppIcon(logResult: true);
        }

        public static void ApplyAppIcon(bool logResult = true)
        {
            var importer = AssetImporter.GetAtPath(AppIconPath) as TextureImporter;
            if (importer != null && (importer.textureType != TextureImporterType.GUI || importer.mipmapEnabled || importer.maxTextureSize < 1024))
            {
                importer.textureType = TextureImporterType.GUI;
                importer.mipmapEnabled = false;
                importer.maxTextureSize = 1024;
                importer.sRGBTexture = true;
                importer.SaveAndReimport();
            }

            var iconTex = AssetDatabase.LoadAssetAtPath<Texture2D>(AppIconPath);
            if (iconTex == null)
            {
                if (logResult) Debug.LogWarning($"Bistro Sort: App icon not found at {AppIconPath}");
                return;
            }

            PlayerSettings.SetIcons(NamedBuildTarget.Unknown, new[] { iconTex }, IconKind.Application);
            AssetDatabase.SaveAssets();
            if (logResult) Debug.Log("Bistro Sort: Applied AppIcon.png as Default Application Icon.");
        }
    }
}
