using UnityEngine;
using UnityEngine.UI;

public class Win : MonoBehaviour
{
    [Header("Victory")]
    [SerializeField] private Transform flagTransform;
    [SerializeField] private Material highlightMaterial;
    [SerializeField] private string playerTag = "Player";

    [Header("Flag Highlight")]
    [SerializeField, Min(0f)] private float highlightIntensity = 9f;
    [SerializeField, Min(0f)] private float highlightRange = 9f;
    [SerializeField, Min(0f)] private float pulseSpeed = 2f;

    private bool hasWon;
    private Light flagLight;
    private LineRenderer flagRing;

    private void Awake()
    {
        // A kinematic body makes the trigger reliable against CharacterControllers.
        Rigidbody triggerBody = GetComponent<Rigidbody>();
        if (triggerBody == null)
        {
            triggerBody = gameObject.AddComponent<Rigidbody>();
            triggerBody.isKinematic = true;
            triggerBody.useGravity = false;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (hasWon || !IsPlayer(other))
            return;

        hasWon = true;
        Collider trigger = GetComponent<Collider>();
        if (trigger != null)
            trigger.enabled = false;

        CreateFlagHighlight();
        CreateVictoryMenu();
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
        Time.timeScale = 0f;
    }

    private bool IsPlayer(Collider other)
    {
        Transform candidate = other.transform;
        while (candidate != null)
        {
            if (candidate.CompareTag(playerTag))
                return true;
            candidate = candidate.parent;
        }

        return false;
    }

    private void CreateFlagHighlight()
    {
        if (flagTransform == null)
            return;

        GameObject lightObject = new GameObject("Victory Flag Spotlight");
        lightObject.transform.SetParent(flagTransform, false);
        lightObject.transform.localPosition = Vector3.up * 7.5f;
        lightObject.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);

        flagLight = lightObject.AddComponent<Light>();
        flagLight.type = LightType.Spot;
        flagLight.color = new Color(1f, 0.72f, 0.28f);
        flagLight.intensity = highlightIntensity;
        flagLight.range = highlightRange;
        flagLight.spotAngle = 65f;
        flagLight.innerSpotAngle = 35f;
        flagLight.shadows = LightShadows.None;

        CreateFlagRing();
    }

    private void CreateFlagRing()
    {
        if (highlightMaterial == null || flagTransform == null)
            return;

        GameObject ringObject = new GameObject("Victory Flag Ring");
        ringObject.transform.SetParent(flagTransform, false);
        ringObject.transform.localPosition = Vector3.up * 0.06f;
        ringObject.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);

        flagRing = ringObject.AddComponent<LineRenderer>();
        flagRing.useWorldSpace = false;
        flagRing.loop = true;
        flagRing.alignment = LineAlignment.TransformZ;
        flagRing.positionCount = 48;
        flagRing.widthMultiplier = 0.11f;
        flagRing.numCapVertices = 3;
        flagRing.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        flagRing.receiveShadows = false;
        flagRing.sharedMaterial = highlightMaterial;
        flagRing.startColor = new Color(1f, 0.58f, 0.12f, 1f);
        flagRing.endColor = flagRing.startColor;

        for (int i = 0; i < flagRing.positionCount; i++)
        {
            float angle = i / (float)flagRing.positionCount * Mathf.PI * 2f;
            flagRing.SetPosition(i, new Vector3(Mathf.Cos(angle) * 2.4f, Mathf.Sin(angle) * 2.4f, 0f));
        }

        flagRing.material.SetColor("_Color", new Color(1f, 0.58f, 0.12f, 1f));
    }

    private void Update()
    {
        if (!hasWon)
            return;

        float pulse = 0.82f + Mathf.Sin(Time.unscaledTime * pulseSpeed) * 0.18f;
        if (flagLight != null)
            flagLight.intensity = highlightIntensity * pulse;
        if (flagRing != null)
            flagRing.widthMultiplier = 0.08f + pulse * 0.04f;
    }

    private void CreateVictoryMenu()
    {
        GameObject canvasObject = new GameObject("Victory Menu");
        Canvas canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 1000;
        canvasObject.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        canvasObject.GetComponent<CanvasScaler>().referenceResolution = new Vector2(1920f, 1080f);
        canvasObject.AddComponent<GraphicRaycaster>();

        GameObject overlay = CreateUIObject("Victory Overlay", canvas.transform);
        RectTransform overlayRect = overlay.GetComponent<RectTransform>();
        overlayRect.anchorMin = Vector2.zero;
        overlayRect.anchorMax = Vector2.one;
        overlayRect.offsetMin = Vector2.zero;
        overlayRect.offsetMax = Vector2.zero;
        overlay.AddComponent<Image>().color = new Color(0.015f, 0.025f, 0.04f, 0.78f);

        GameObject card = CreateUIObject("Victory Card", overlay.transform);
        RectTransform cardRect = card.GetComponent<RectTransform>();
        cardRect.anchorMin = cardRect.anchorMax = new Vector2(0.5f, 0.5f);
        cardRect.sizeDelta = new Vector2(620f, 280f);
        card.AddComponent<Image>().color = new Color(0.055f, 0.08f, 0.10f, 0.98f);

        GameObject titleObject = CreateUIObject("Victory Title", card.transform);
        RectTransform titleRect = titleObject.GetComponent<RectTransform>();
        titleRect.anchorMin = new Vector2(0f, 0.35f);
        titleRect.anchorMax = new Vector2(1f, 1f);
        titleRect.offsetMin = new Vector2(20f, 0f);
        titleRect.offsetMax = new Vector2(-20f, -20f);
        Text title = titleObject.AddComponent<Text>();
        title.text = "YOU WIN";
        title.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (title.font == null)
            title.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        title.fontSize = 76;
        title.fontStyle = FontStyle.Bold;
        title.alignment = TextAnchor.MiddleCenter;
        title.color = new Color(1f, 0.78f, 0.38f);
        title.horizontalOverflow = HorizontalWrapMode.Overflow;
        title.verticalOverflow = VerticalWrapMode.Overflow;

        GameObject subtitleObject = CreateUIObject("Victory Subtitle", card.transform);
        RectTransform subtitleRect = subtitleObject.GetComponent<RectTransform>();
        subtitleRect.anchorMin = new Vector2(0f, 0f);
        subtitleRect.anchorMax = new Vector2(1f, 0.4f);
        subtitleRect.offsetMin = new Vector2(20f, 20f);
        subtitleRect.offsetMax = new Vector2(-20f, -8f);
        Text subtitle = subtitleObject.AddComponent<Text>();
        subtitle.text = "MISSION COMPLETE";
        subtitle.font = title.font;
        subtitle.fontSize = 24;
        subtitle.alignment = TextAnchor.MiddleCenter;
        subtitle.color = new Color(0.72f, 0.82f, 0.82f);
    }

    private static GameObject CreateUIObject(string objectName, Transform parent)
    {
        GameObject uiObject = new GameObject(objectName, typeof(RectTransform));
        uiObject.transform.SetParent(parent, false);
        return uiObject;
    }
}
