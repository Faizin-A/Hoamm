using UnityEngine;
using MoreMountains.TopDownEngine;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class Farhan_GuideArrow : MonoBehaviour
{
    public Transform player;        // kosong = dicari otomatis
    public Transform target;        // seret GreenZone ke sini
    public float orbitDistance = 2.2f;
    public float heightOffset = 0.2f;
    public float arrowScale = 1f;
    public float hideDistance = 3f; // panah hilang kalau sudah dekat
    public float bobAmount = 0.15f;
    public float bobSpeed = 4f;
    public Color color = Color.green;
    public bool onlyWhenEscape = true;

    private MeshRenderer meshRenderer;

    void Awake()
    {
        meshRenderer = GetComponent<MeshRenderer>();
        GetComponent<MeshFilter>().mesh = BuildArrowMesh();

        Material mat = new Material(Shader.Find("Sprites/Default"));
        mat.color = color;
        meshRenderer.material = mat;
        meshRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
    }

    void Update()
    {
        if (player == null) FindPlayer();

        bool show = player != null && target != null;

        if (show && onlyWhenEscape)
        {
            var gm = Farhan_GoalManager.Instance;
            if (gm != null) show = gm.CurrentStage == Farhan_GoalManager.Stage.Escape;
        }

        Vector3 dir = Vector3.zero;
        if (show)
        {
            dir = target.position - player.position;
            dir.y = 0f;
            if (dir.magnitude < hideDistance) show = false;
        }

        meshRenderer.enabled = show;
        if (!show) return;

        float bob = Mathf.Sin(Time.time * bobSpeed) * bobAmount;
        transform.position = player.position + dir.normalized * (orbitDistance + bob) + Vector3.up * heightOffset;
        transform.rotation = Quaternion.LookRotation(dir.normalized, Vector3.up);
        transform.localScale = Vector3.one * arrowScale;
    }

    void FindPlayer()
    {
        foreach (var c in FindObjectsOfType<Character>())
        {
            if (c.CharacterType == Character.CharacterTypes.Player)
            {
                player = c.transform;
                break;
            }
        }
    }

    Mesh BuildArrowMesh()
    {
        Mesh m = new Mesh();
        m.vertices = new Vector3[]
        {
            new Vector3(-0.1f, 0f, 0f),
            new Vector3(-0.1f, 0f, 0.6f),
            new Vector3( 0.1f, 0f, 0.6f),
            new Vector3( 0.1f, 0f, 0f),
            new Vector3(-0.3f, 0f, 0.6f),
            new Vector3( 0f,   0f, 1.1f),
            new Vector3( 0.3f, 0f, 0.6f)
        };
        m.triangles = new int[] { 0, 1, 2, 0, 2, 3, 4, 5, 6 };
        m.RecalculateNormals();
        return m;
    }
}