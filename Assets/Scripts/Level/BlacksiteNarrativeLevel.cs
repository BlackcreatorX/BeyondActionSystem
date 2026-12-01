using System.Collections.Generic;
using UnityEngine;
using Unity.AI.Navigation;
#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
#endif

/// <summary>
/// Builds the playable "Ecos del Blacksite" blockout around the existing player.
/// The route alternates between exposed security lanes and covered side paths.
/// </summary>
[ExecuteAlways]
public sealed class BlacksiteNarrativeLevel : MonoBehaviour
{
    [SerializeField] private bool rebuildNavMesh = true;
    private readonly List<Material> runtimeMaterials = new List<Material>();

    private void OnEnable()
    {
        if (!Application.isPlaying) EnsureLevel();
    }

    private void Start()
    {
        EnsureLevel();
        if (Application.isPlaying && rebuildNavMesh)
        {
            var surface = FindFirstObjectByType<NavMeshSurface>();
            if (surface != null) surface.BuildNavMesh();
        }
    }

    private void OnDestroy()
    {
        // Materials created at runtime are native Unity objects. Destroy them
        // explicitly when leaving Play mode or unloading the scene.
        for (var i = runtimeMaterials.Count - 1; i >= 0; i--)
        {
            var material = runtimeMaterials[i];
            if (material == null) continue;
            if (Application.isPlaying)
                Destroy(material);
#if UNITY_EDITOR
            else
                DestroyImmediate(material);
#endif
        }
        runtimeMaterials.Clear();
    }

    private void EnsureLevel()
    {
        if (transform.Find("Ecos del Blacksite") != null) return;

        var level = new GameObject("Ecos del Blacksite").transform;
        level.SetParent(transform, false);

        var concrete = Material("Concrete | cold", new Color(.20f, .24f, .27f));
        var dark = Material("Painted steel", new Color(.075f, .095f, .11f));
        var floor = Material("Wet concrete", new Color(.13f, .16f, .17f));
        var warning = Material("Warning amber", new Color(.85f, .30f, .045f), .15f);
        var glass = Material("Containment glass", new Color(.09f, .34f, .39f), .35f);

        // Main route: arrival, service passage, checkpoint, containment wing, extraction.
        Floor(level, floor, 0, 0, 0, 12, 0.2f, 12);
        Floor(level, floor, 0, 0, 11, 10, 0.2f, 10);
        Floor(level, floor, 0, 0, 21, 14, 0.2f, 12);
        Floor(level, floor, 0, 0, 33, 12, 0.2f, 12);
        Floor(level, floor, 0, 0, 45, 16, 0.2f, 12);

        // Outer shell, with the first passage intentionally narrow and readable.
        Wall(level, concrete, -6, 1.5f, 5, .5f, 3, 10);
        Wall(level, concrete, 6, 1.5f, 5, .5f, 3, 10);
        Wall(level, concrete, -5, 1.5f, 17, .5f, 3, 12);
        Wall(level, concrete, 5, 1.5f, 17, .5f, 3, 12);
        Wall(level, concrete, -7, 1.5f, 27, .5f, 3, 10);
        Wall(level, concrete, 7, 1.5f, 27, .5f, 3, 10);
        Wall(level, concrete, -6, 1.5f, 39, .5f, 3, 12);
        Wall(level, concrete, 6, 1.5f, 39, .5f, 3, 12);

        // Checkpoint: a central sightline and staggered cover create a timing choice.
        Wall(level, dark, -4.5f, 1.4f, 11.5f, 3, 2.8f, .45f);
        Wall(level, dark, 4.5f, 1.4f, 11.5f, 3, 2.8f, .45f);
        Wall(level, dark, -2.2f, 1.25f, 17.5f, 1.6f, 2.5f, 1.1f);
        Wall(level, dark, 2.2f, 1.25f, 19.5f, 1.6f, 2.5f, 1.1f);
        Wall(level, dark, -5.6f, 1.2f, 23, 1.4f, 2.4f, 1.2f);
        // Low service ducts invite crouching and offer a quieter parallel route.
        Wall(level, dark, -4.9f, .65f, 30, 2.8f, 1.3f, .55f);
        Wall(level, dark, -4.9f, .65f, 34, 2.8f, 1.3f, .55f);

        // A raised catwalk overlooks the checkpoint. Short, solid treads stay
        // within the character controller's step height and reconnect to ground.
        BuildStaircase(level, dark, 4.1f, 20.4f, 12, .22f, .6f, 2.3f, true);
        Floor(level, dark, 4.1f, 2.64f, 32.4f, 2.3f, .18f, 9.6f);
        Wall(level, warning, 2.82f, 3.15f, 32.4f, .12f, 1f, 9.6f);
        Wall(level, warning, 5.38f, 3.15f, 32.4f, .12f, 1f, 9.6f);
        BuildStaircase(level, dark, 4.1f, 36.2f, 12, .22f, .6f, 2.3f, false);
        // Supports make the elevated route read clearly from the ground.
        Wall(level, dark, 3.05f, 1.25f, 32.4f, .22f, 2.5f, .22f);
        Wall(level, dark, 5.15f, 1.25f, 32.4f, .22f, 2.5f, .22f);

        // Containment chamber and its glowing observation window.
        Wall(level, dark, 0, 2.2f, 34.5f, 5.2f, 4.4f, .35f);
        Wall(level, glass, 0, 2.25f, 34.28f, 3.8f, 2.5f, .08f);
        Wall(level, concrete, -2.1f, 2.25f, 34.2f, .12f, 2.7f, .18f);
        Wall(level, concrete, 2.1f, 2.25f, 34.2f, .12f, 2.7f, .18f);

        // Cover and environmental storytelling: crates, consoles, and a marked exit.
        Crate(level, dark, -3.8f, 24.5f, 1.1f);
        Crate(level, dark, -3.1f, 24.7f, .8f);
        Crate(level, dark, 3.5f, 29f, 1.2f);
        Wall(level, dark, 4.1f, 1.05f, 39, 1.4f, 2.1f, 1.2f);
        Wall(level, warning, 0, 2.4f, 50.5f, 5, .25f, .18f);
        Wall(level, dark, -7.7f, 1.5f, 45, .5f, 3, 12);
        Wall(level, dark, 7.7f, 1.5f, 45, .5f, 3, 12);

        // Practical pools of light guide the player through the dark facility.
        Light(level, new Vector3(0, 3.1f, 4), new Color(.62f, .76f, 1f), 11, 1.5f);
        Light(level, new Vector3(0, 3.1f, 14), new Color(1f, .48f, .18f), 9, 1.2f);
        Light(level, new Vector3(0, 3.2f, 24), new Color(.62f, .76f, 1f), 11, 1.3f);
        Light(level, new Vector3(0, 3.2f, 36), new Color(.15f, .78f, .86f), 12, 1.7f);
        Light(level, new Vector3(0, 3.2f, 47), new Color(1f, .48f, .18f), 12, 1.6f);

        RenderSettings.fog = true;
        RenderSettings.fogColor = new Color(.055f, .075f, .09f);
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogDensity = .018f;

#if UNITY_EDITOR
        if (!Application.isPlaying)
        {
            EditorSceneManager.MarkSceneDirty(gameObject.scene);
            EditorApplication.delayCall += SaveGeneratedScene;
        }
#endif
    }

    private Material Material(string name, Color color, float metallic = 0f)
    {
        var shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
#if UNITY_EDITOR
        if (!Application.isPlaying)
        {
            const string folder = "Assets/Generated/BlacksiteMaterials";
            if (!AssetDatabase.IsValidFolder("Assets/Generated"))
                AssetDatabase.CreateFolder("Assets", "Generated");
            if (!AssetDatabase.IsValidFolder(folder))
                AssetDatabase.CreateFolder("Assets/Generated", "BlacksiteMaterials");

            var path = folder + "/" + name.Replace(" | ", "_").Replace(" ", "_") + ".mat";
            var saved = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (saved == null)
            {
                saved = new Material(shader) { name = name };
                AssetDatabase.CreateAsset(saved, path);
            }
            saved.shader = shader;
            saved.color = color;
            if (saved.HasProperty("_Metallic")) saved.SetFloat("_Metallic", metallic);
            if (saved.HasProperty("_Smoothness")) saved.SetFloat("_Smoothness", .32f);
            EditorUtility.SetDirty(saved);
            return saved;
        }
#endif
        var material = new Material(shader) { name = name, color = color };
        if (material.HasProperty("_Metallic")) material.SetFloat("_Metallic", metallic);
        if (material.HasProperty("_Smoothness")) material.SetFloat("_Smoothness", .32f);
        runtimeMaterials.Add(material);
        return material;
    }

    private static void Floor(Transform root, Material material, float x, float y, float z, float sx, float sy, float sz)
    {
        Cube(root, "Floor", material, new Vector3(x, y - sy / 2f, z), new Vector3(sx, sy, sz));
    }

    private static void Wall(Transform root, Material material, float x, float y, float z, float sx, float sy, float sz)
    {
        Cube(root, "Structure", material, new Vector3(x, y, z), new Vector3(sx, sy, sz));
    }

    private static void Crate(Transform root, Material material, float x, float z, float size)
    {
        Cube(root, "Cover crate", material, new Vector3(x, size / 2f, z), new Vector3(size, size, size));
    }

    private static void BuildStaircase(Transform root, Material material, float x, float startZ,
        int stepCount, float rise, float depth, float width, bool ascending)
    {
        for (var i = 0; i < stepCount; i++)
        {
            var height = ascending ? (i + 1) * rise : (stepCount - i) * rise;
            var z = startZ + i * depth;
            Cube(root, ascending ? "Stair | ascent" : "Stair | descent", material,
                new Vector3(x, height * .5f, z), new Vector3(width, height, depth + .04f));
        }
    }

    private static void Cube(Transform root, string objectName, Material material, Vector3 position, Vector3 scale)
    {
        var item = GameObject.CreatePrimitive(PrimitiveType.Cube);
        item.name = objectName;
        item.transform.SetParent(root, false);
        item.transform.localPosition = position;
        item.transform.localScale = scale;
        item.GetComponent<Renderer>().sharedMaterial = material;
        item.isStatic = true;
    }

    private static void Light(Transform root, Vector3 position, Color color, float range, float intensity)
    {
        var item = new GameObject("Ceiling light");
        item.transform.SetParent(root, false);
        item.transform.localPosition = position;
        var light = item.AddComponent<Light>();
        light.type = LightType.Point;
        light.color = color;
        light.range = range;
        light.intensity = intensity;
        light.shadows = LightShadows.Soft;
    }

#if UNITY_EDITOR
    private void SaveGeneratedScene()
    {
        if (this == null || Application.isPlaying || !gameObject.scene.IsValid()) return;
        AssetDatabase.SaveAssets();
        if (gameObject.scene.isDirty) EditorSceneManager.SaveScene(gameObject.scene);
    }
#endif
}
