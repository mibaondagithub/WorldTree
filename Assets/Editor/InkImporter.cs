using UnityEditor;
using UnityEngine;

public class InkImporter : AssetPostprocessor
{
    void OnPreprocessTexture()
    {
        if (!assetPath.StartsWith("Assets/Resources/Ink/") && !assetPath.StartsWith("Assets/Brand/")) return;
        var importer=(TextureImporter)assetImporter;
        bool fibre=assetPath.EndsWith("/Fibre.png");
        importer.textureType=TextureImporterType.Default;
        importer.wrapMode=fibre?TextureWrapMode.Repeat:TextureWrapMode.Clamp;
        importer.sRGBTexture=!fibre;
        importer.alphaIsTransparency=!fibre;
        importer.mipmapEnabled=!assetPath.EndsWith("/Dawn.png")&&!assetPath.EndsWith("/Twilight.png");
        importer.npotScale=TextureImporterNPOTScale.None;
        importer.textureCompression=TextureImporterCompression.Uncompressed;
        importer.maxTextureSize=2048;
    }
}
