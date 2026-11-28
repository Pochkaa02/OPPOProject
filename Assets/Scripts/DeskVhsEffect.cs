using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(Camera))]
public sealed class DeskVhsEffect : MonoBehaviour
{
    [SerializeField]
    private Shader shader;
    [SerializeField, Range(0f, 1f)]
    private float intensity = 0.75f;
    private static readonly int Intensity = Shader.PropertyToID("_Intensity");
    private Material material;
    private void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        if (intensity <= 0f || shader == null || !shader.isSupported)
        {
            Graphics.Blit(source, destination);
            return;
        }

        if (material == null)
            material = new Material(shader)
            {hideFlags = HideFlags.HideAndDontSave};
        material.SetFloat(Intensity, intensity);
        Graphics.Blit(source, destination, material);
    }

    private void OnDisable()
    {
        if (material == null)
            return;
        Destroy(material);
        material = null;
    }
}
