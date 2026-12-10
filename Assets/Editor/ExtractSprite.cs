using UnityEditor;
using UnityEngine;

public class ExtractKnob
{
    [MenuItem("Tools/Save Knob Sprite")]
    static void Save()
    {
        var sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Knob.psd");
        var tex = new Texture2D(32, 32);
        var rt = new RenderTexture(32, 32, 0);
        // ... or simply:
        byte[] bytes = sprite.texture.EncodeToPNG();
        System.IO.File.WriteAllBytes(Application.dataPath + "/Knob.png", bytes);
    }
}