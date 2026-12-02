using UnityEngine;

public class GuardFlashlight : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GuardAI guardAI;
    [SerializeField] private Material beamMaterial;

    [Header("Flashlight")]
    [SerializeField] private Vector3 localOffset = new Vector3(0f, 0.58f, 0.2f);
    [SerializeField, Min(0f)] private float range = 13f;
    [SerializeField, Range(1f, 179f)] private float spotAngle = 42f;
    [SerializeField, Min(0f)] private float intensity = 7f;
    [SerializeField, Min(0f)] private float alertIntensity = 9f;
    [SerializeField, Min(0f)] private float responseSpeed = 5f;

    [Header("Beam")]
    [SerializeField, Range(4, 64)] private int beamSegments = 32;
    [SerializeField, Range(0.01f, 1f)] private float beamOpacity = 0.14f;
    [SerializeField] private Color normalColor = new Color(1f, 0.82f, 0.58f, 1f);
    [SerializeField] private Color alertColor = new Color(1f, 0.18f, 0.07f, 1f);

    private Light spotLight;
    private Mesh beamMesh;
    private Renderer beamRenderer;
    private MaterialPropertyBlock properties;
    private static readonly int ColorProperty = Shader.PropertyToID("_Color");
    private float alertBlend;

    private void Awake()
    {
        if (guardAI == null)
            guardAI = GetComponent<GuardAI>();

        CreateFlashlight();
    }

    private void Update()
    {
        if (spotLight == null)
            return;

        float targetAlert = guardAI != null && guardAI.CurrentState == GuardAI.GuardState.Alerted ? 1f : 0f;
        alertBlend = Mathf.MoveTowards(alertBlend, targetAlert, responseSpeed * Time.deltaTime);

        Color color = Color.Lerp(normalColor, alertColor, alertBlend);
        spotLight.color = color;
        spotLight.intensity = Mathf.Lerp(intensity, alertIntensity, alertBlend);

        if (beamRenderer != null)
        {
            properties.SetColor(ColorProperty, new Color(color.r, color.g, color.b, beamOpacity));
            beamRenderer.SetPropertyBlock(properties);
        }
    }

    private void CreateFlashlight()
    {
        GameObject lightObject = new GameObject("Enemy Flashlight");
        lightObject.transform.SetParent(transform, false);
        lightObject.transform.localPosition = localOffset;
        lightObject.transform.localRotation = Quaternion.identity;

        spotLight = lightObject.AddComponent<Light>();
        spotLight.type = LightType.Spot;
        spotLight.color = normalColor;
        spotLight.intensity = intensity;
        spotLight.range = range;
        spotLight.spotAngle = spotAngle;
        spotLight.innerSpotAngle = spotAngle * 0.55f;
        spotLight.shadows = LightShadows.None;
        spotLight.renderMode = LightRenderMode.Auto;

        CreateBeam(lightObject.transform);
        properties = new MaterialPropertyBlock();
    }

    private void CreateBeam(Transform parent)
    {
        GameObject beamObject = new GameObject("Flashlight Beam");
        beamObject.transform.SetParent(parent, false);
        beamMesh = BuildBeamMesh();

        MeshFilter filter = beamObject.AddComponent<MeshFilter>();
        filter.sharedMesh = beamMesh;
        beamRenderer = beamObject.AddComponent<MeshRenderer>();
        beamRenderer.sharedMaterial = beamMaterial;
        beamRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        beamRenderer.receiveShadows = false;
        beamRenderer.lightProbeUsage = UnityEngine.Rendering.LightProbeUsage.Off;
        beamRenderer.reflectionProbeUsage = UnityEngine.Rendering.ReflectionProbeUsage.Off;
    }

    private Mesh BuildBeamMesh()
    {
        const int ringCount = 4;
        float[] depth = { 0.03f, 0.18f, 0.58f, 1f };
        float[] fade = { 0.65f, 0.55f, 0.28f, 0f };
        float radiusAtEnd = Mathf.Tan(spotAngle * 0.5f * Mathf.Deg2Rad) * range;

        Vector3[] vertices = new Vector3[ringCount * (beamSegments + 1)];
        Color[] colors = new Color[vertices.Length];
        int[] triangles = new int[(ringCount - 1) * beamSegments * 6];
        int triangle = 0;

        for (int ring = 0; ring < ringCount; ring++)
        {
            float ringDepth = depth[ring];
            float radius = radiusAtEnd * ringDepth;
            for (int segment = 0; segment <= beamSegments; segment++)
            {
                float angle = segment / (float)beamSegments * Mathf.PI * 2f;
                int index = ring * (beamSegments + 1) + segment;
                vertices[index] = new Vector3(Mathf.Cos(angle) * radius, Mathf.Sin(angle) * radius, range * ringDepth);
                colors[index] = new Color(1f, 1f, 1f, fade[ring]);

                if (ring == ringCount - 1 || segment == beamSegments)
                    continue;

                int nextRing = index + beamSegments + 1;
                triangles[triangle++] = index;
                triangles[triangle++] = nextRing;
                triangles[triangle++] = index + 1;
                triangles[triangle++] = index + 1;
                triangles[triangle++] = nextRing;
                triangles[triangle++] = nextRing + 1;
            }
        }

        Mesh mesh = new Mesh { name = "Enemy Flashlight Beam" };
        mesh.vertices = vertices;
        mesh.colors = colors;
        mesh.triangles = triangles;
        mesh.RecalculateBounds();
        return mesh;
    }

    private void OnDestroy()
    {
        if (beamMesh != null)
            Destroy(beamMesh);
    }
}
