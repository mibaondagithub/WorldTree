using UnityEngine;
using UnityEditor;

public class AudioSetup : AssetPostprocessor
{
    void OnPreprocessAudio()
    {
        if (!assetPath.StartsWith("Assets/Resources/Effects/"))return;
        var importer=(AudioImporter)assetImporter;
        var settings=importer.defaultSampleSettings;
        settings.loadType=AudioClipLoadType.DecompressOnLoad;
        settings.compressionFormat=AudioCompressionFormat.Vorbis;
        settings.quality=.82f;
        settings.sampleRateSetting=AudioSampleRateSetting.PreserveSampleRate;
        importer.defaultSampleSettings=settings;
        importer.forceToMono=false;
    }
}
