using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Renders only the notice's graphics over scene geometry, including in stereo.</summary>
public sealed class NoticeForeground : MonoBehaviour
{
    private readonly List<Material> _materials = new List<Material>();

    public static void Apply(GameObject dialog)
    {
        if (dialog == null || dialog.GetComponent<NoticeForeground>() != null) return;
        var foreground = dialog.AddComponent<NoticeForeground>();
        foreground.Initialize();
    }

    private void Initialize()
    {
        Shader imageShader = Resources.Load<Shader>("NoticeForegroundUI");
        Material textTemplate = Resources.Load<Material>("NoticeForegroundText");
        if (imageShader == null || textTemplate == null)
        {
            Debug.LogError("Notice foreground rendering resources are missing.", this);
            return;
        }
        foreach (Canvas canvas in GetComponentsInChildren<Canvas>(true))
        {
            canvas.overrideSorting = true;
            canvas.sortingOrder = 32000;
        }
        foreach (Graphic graphic in GetComponentsInChildren<Graphic>(true))
        {
            var text = graphic as TMP_Text;
            Material source = text != null ? text.fontSharedMaterial : graphic.material;
            if (source == null) continue;
            var material = new Material(source);
            material.shader = source.HasProperty("_GradientScale") ? textTemplate.shader : imageShader;
            material.renderQueue = 4000;
            _materials.Add(material);
            if (text != null) text.fontSharedMaterial = material;
            else graphic.material = material;
            graphic.SetMaterialDirty();
        }
    }

    private void OnDestroy()
    {
        foreach (Material material in _materials)
            if (material != null) Destroy(material);
    }
}
