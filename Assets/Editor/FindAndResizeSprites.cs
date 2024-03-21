using UnityEngine;
using UnityEditor;
using System.IO;

public class FindAndResizeTextures : MonoBehaviour
{
    [MenuItem("Tools/Find and Resize Textures")]
    static void FindAndResize()
    {
        string[] textureGUIDs = AssetDatabase.FindAssets("t:Texture2D", new[] { "Assets" });

        foreach (string textureGUID in textureGUIDs)
        {
            string path = AssetDatabase.GUIDToAssetPath(textureGUID);

            if (!IsInExcludedFolder(path))
            {
                Object asset = AssetDatabase.LoadAssetAtPath<Object>(path);

                if (asset is Texture2D && !(asset is Cubemap))
                {
                    Texture2D texture = (Texture2D)asset;

                    if (texture != null)
                    {
                        if (texture.width % 4 != 0 || texture.height % 4 != 0)
                        {
                            // Ensure texture is readable
                            MakeTextureReadable(texture);
                            Debug.Log("Texture: " + texture.name + " at " + path + " has dimensions not divisible by 4. Resizing...");
                            ResizeTexture(texture);
                            Debug.Log("Resizing complete.");
                        }
                    }
                }
            }
        }
    }

    [MenuItem("Tools/Resize Texture", false, 10)]
    static void ResizeSelectedTexture()
    {
        if (Selection.activeObject != null && Selection.activeObject is Texture2D)
        {
            Texture2D texture = (Texture2D)Selection.activeObject;

            // Make texture readable
            MakeTextureReadable(texture);

            // Resize texture
            ResizeTexture(texture);

            Debug.Log("Resizing complete.");
        }
        else
        {
            Debug.LogWarning("Please select a texture in the Project window to resize.");
        }
    }

    [MenuItem("Tools/Process Android Textures")]
    public static void ProcessAndroidTextures()
    {
        string[] textureGUIDs = AssetDatabase.FindAssets("t:Texture2D", new string[] { "Assets" });

        foreach (string textureGUID in textureGUIDs)
        {
            string texturePath = AssetDatabase.GUIDToAssetPath(textureGUID);
            if (!IsInExcludedFolder(texturePath))
            {
                TextureImporter textureImporter = AssetImporter.GetAtPath(texturePath) as TextureImporter;

                if (textureImporter != null)
                {
                    // Apply Android override settings
                    textureImporter.ClearPlatformTextureSettings("Android");
                    textureImporter.SetPlatformTextureSettings(new TextureImporterPlatformSettings
                    {
                        overridden = true,
                        name = "Android",
                        format = TextureImporterFormat.ETC2_RGBA8Crunched,
                        compressionQuality = 50,
                        crunchedCompression = true
                    });

                    // Apply iOS override settings
                    textureImporter.ClearPlatformTextureSettings("iPhone");
                    textureImporter.SetPlatformTextureSettings(new TextureImporterPlatformSettings
                    {
                        overridden = true,
                        name = "iPhone",
                        format = TextureImporterFormat.ASTC_6x6,
                        compressionQuality = 50,
                        crunchedCompression = true
                    });

                    // Reimport the texture to apply the settings
                    AssetDatabase.ImportAsset(texturePath);
                }
            }

            Debug.Log("Android texture processing complete.");
        }       
    }

    static void MakeTextureReadable(Texture2D texture)
    {
        string assetPath = AssetDatabase.GetAssetPath(texture);
        TextureImporter importer = (TextureImporter)AssetImporter.GetAtPath(assetPath);
        if (importer != null && !importer.isReadable)
        {
            importer.isReadable = true;
            AssetDatabase.ImportAsset(assetPath);
        }
    }

    static bool IsInExcludedFolder(string path)
    {
        string[] excludedFolders = { "AmplifyShaderEditor", "AmplifyColor", "AmplifyShaderPack" }; // Adjust this to your excluded folder names

        foreach (string folder in excludedFolders)
        {
            if (path.Contains(folder))
                return true;
        }

        return false;
    }

    static void ResizeTexture(Texture2D texture)
    {
        int newWidth = Mathf.CeilToInt((float)texture.width / 4) * 4;
        int newHeight = Mathf.CeilToInt((float)texture.height / 4) * 4;

        Color[] pixels = new Color[newWidth * newHeight];

        float ratioX = (float)texture.width / newWidth;
        float ratioY = (float)texture.height / newHeight;

        for (int y = 0; y < newHeight; y++)
        {
            for (int x = 0; x < newWidth; x++)
            {
                int oldX = Mathf.FloorToInt(x * ratioX);
                int oldY = Mathf.FloorToInt(y * ratioY);
                pixels[y * newWidth + x] = texture.GetPixel(oldX, oldY);
            }
        }

        texture.Reinitialize(newWidth, newHeight);
        texture.SetPixels(pixels);
        texture.Apply();

        // Save the updated texture to disk and re-import
        string assetPath = AssetDatabase.GetAssetPath(texture);
        byte[] bytes = texture.EncodeToPNG();
        File.WriteAllBytes(assetPath, bytes);
        AssetDatabase.ImportAsset(assetPath);
    }
}