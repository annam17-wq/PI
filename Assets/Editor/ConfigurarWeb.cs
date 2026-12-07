using UnityEditor;
using UnityEngine;

public static class ConfigurarWeb
{
    [MenuItem("Ferramentas/Web: desligar compressao")]
    public static void DesligarCompressao()
    {
        PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Disabled;
        PlayerSettings.WebGL.decompressionFallback = false;
        Debug.Log("[ConfigurarWeb] Compressao Web: " + PlayerSettings.WebGL.compressionFormat);
    }
}