using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class Farhan_PlayerRing : MonoBehaviour
{
    public float radius = 0.8f;
    public float lineWidth = 0.08f;
    public int segments = 40;
    public Color color = Color.yellow;
    public float pulseAmount = 0.05f;
    public float pulseSpeed = 3f;
    public Material material;   // opsional, isi kalau mau bahan sendiri

    private LineRenderer line;

    void Awake()
    {
        line = GetComponent<LineRenderer>();
        line.useWorldSpace = false;
        line.loop = true;
        line.positionCount = segments;
        line.widthMultiplier = lineWidth;
        line.startColor = color;
        line.endColor = color;
        line.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        line.receiveShadows = false;
        line.material = material != null ? material : new Material(Shader.Find("Sprites/Default"));
        Redraw(radius);
    }

    void Update()
    {
        Redraw(radius + Mathf.Sin(Time.time * pulseSpeed) * pulseAmount);
    }

    void Redraw(float r)
    {
        for (int i = 0; i < segments; i++)
        {
            float a = (float)i / segments * Mathf.PI * 2f;
            line.SetPosition(i, new Vector3(Mathf.Cos(a) * r, 0f, Mathf.Sin(a) * r));
        }
    }
}