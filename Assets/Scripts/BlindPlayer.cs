using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class BlindPlayer : BasePlayerMovement
{
    [Header("Blind-Specific Settings")]
    [Tooltip("Width of the clear circle, in degrees")]
    public float blindVisionAngle = 30f;
    [Tooltip("Nothing is visible past this distance")]
    public float blindVisionDistance = 5f;
    [Tooltip("How much you can see outside the circle: 0 = nothing, 1 = everything")]
    [Range(0f, 1f)] public float peripheralVisionMultiplier = 0.3f;
    public Color blindVisionColor = Color.black;
    [Tooltip("Width of the soft edge, as a fraction of half the screen height")]
    public float edgeSoftness = 0.35f;

    [Header("Blinking")]
    public float blinkIntervalMin = 2f;
    public float blinkIntervalMax = 5f;
    public float blinkDuration = 0.2f;

    private Camera cam;
    private RawImage tunnelImage;
    private Image blinkImage;
    private Texture2D tunnelTexture;
    private float nextBlinkTime;
    private int lastWidth, lastHeight;
    private float lastFov, lastAngle, lastPeripheral, lastSoftness;

    // Scene settings to put back when this player is destroyed
    private bool oldFog;
    private Color oldFogColor;
    private FogMode oldFogMode;
    private float oldFogStart, oldFogEnd;
    private CameraClearFlags oldClearFlags;
    private Color oldBackground;

    void Start()
    {
        // Remote players shouldn't run effects or steal the local camera/listener
        if (!IsOwner)
        {
            Transform camChild = transform.Find("Main Camera");
            if (camChild != null) camChild.gameObject.SetActive(false);
            enabled = false;
            return;
        }

        InitBasePlayer();
        AudioListener.volume = 0.3f;

        cam = Camera.main;
        if (cam == null)
        {
            Debug.LogError("BlindPlayer: no camera tagged MainCamera");
            enabled = false;
            return;
        }

        SetupDistanceLimit();
        SetupOverlay();
        nextBlinkTime = Time.time + Random.Range(blinkIntervalMin, blinkIntervalMax);
        Debug.Log("Player is BLIND - Tunnel vision active");
    }

    void Update()
    {
        if (!IsOwner) return;

        HandleMouseLook();
        HandleInput();
        CheckGrounded();
        MoveCharacter();
        ApplyGravity();
        UpdateBlindEffects();
    }

    void SetupDistanceLimit()
    {
        oldFog = RenderSettings.fog;
        oldFogColor = RenderSettings.fogColor;
        oldFogMode = RenderSettings.fogMode;
        oldFogStart = RenderSettings.fogStartDistance;
        oldFogEnd = RenderSettings.fogEndDistance;
        oldClearFlags = cam.clearFlags;
        oldBackground = cam.backgroundColor;

        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.Linear;
        cam.clearFlags = CameraClearFlags.SolidColor; // hides the skybox
    }

    void SetupOverlay()
    {
        GameObject canvasObject = new GameObject("BlindVisionCanvas", typeof(Canvas));
        canvasObject.transform.SetParent(transform, false);

        Canvas canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = -100; // keeps your other UI on top

        tunnelImage = CreateFullScreen<RawImage>("Tunnel", canvasObject.transform);
        blinkImage = CreateFullScreen<Image>("Blink", canvasObject.transform);
        SetBlinkAlpha(0f);
    }

    T CreateFullScreen<T>(string objectName, Transform parent) where T : Graphic
    {
        GameObject obj = new GameObject(objectName, typeof(RectTransform));
        obj.transform.SetParent(parent, false);

        RectTransform rect = obj.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        T graphic = obj.AddComponent<T>();
        graphic.raycastTarget = false; // don't block clicks
        return graphic;
    }

    void UpdateBlindEffects()
    {
        // Distance limit (updated every frame so Inspector changes apply live)
        RenderSettings.fogColor = blindVisionColor;
        RenderSettings.fogStartDistance = blindVisionDistance * 0.5f;
        RenderSettings.fogEndDistance = blindVisionDistance;
        cam.backgroundColor = blindVisionColor;
        tunnelImage.color = blindVisionColor;

        // Only rebuild the mask when something that shapes it changes
        if (Screen.width != lastWidth || Screen.height != lastHeight ||
            cam.fieldOfView != lastFov || blindVisionAngle != lastAngle ||
            peripheralVisionMultiplier != lastPeripheral || edgeSoftness != lastSoftness)
        {
            BuildTunnelTexture();
        }

        if (Time.time >= nextBlinkTime)
        {
            StartCoroutine(BlinkRoutine());
            nextBlinkTime = Time.time + blinkDuration +
                            Random.Range(blinkIntervalMin, blinkIntervalMax);
        }
    }

    void BuildTunnelTexture()
    {
        lastWidth = Screen.width;
        lastHeight = Screen.height;
        lastFov = cam.fieldOfView;
        lastAngle = blindVisionAngle;
        lastPeripheral = peripheralVisionMultiplier;
        lastSoftness = edgeSoftness;

        const int height = 256;
        float aspect = (float)Screen.width / Screen.height;
        int width = Mathf.Max(1, Mathf.RoundToInt(height * aspect));

        if (tunnelTexture != null) Destroy(tunnelTexture);
        tunnelTexture = new Texture2D(width, height, TextureFormat.RGBA32, false);
        tunnelTexture.wrapMode = TextureWrapMode.Clamp;

        // Radius of the vision cone on screen (1 = half the screen height)
        float radius = Mathf.Tan(blindVisionAngle * 0.5f * Mathf.Deg2Rad) /
                       Mathf.Tan(cam.fieldOfView * 0.5f * Mathf.Deg2Rad);
        float softness = Mathf.Max(0.001f, edgeSoftness);
        float maxDarkness = 1f - peripheralVisionMultiplier;

        Color[] pixels = new Color[width * height];
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                float dx = ((x + 0.5f) / width * 2f - 1f) * aspect;
                float dy = (y + 0.5f) / height * 2f - 1f;
                float distance = Mathf.Sqrt(dx * dx + dy * dy);
                float t = Mathf.InverseLerp(radius, radius + softness, distance);
                pixels[y * width + x] = new Color(1f, 1f, 1f, Mathf.SmoothStep(0f, maxDarkness, t));
            }
        }

        tunnelTexture.SetPixels(pixels);
        tunnelTexture.Apply();
        tunnelImage.texture = tunnelTexture;
    }

    IEnumerator BlinkRoutine()
    {
        float half = blinkDuration * 0.5f;

        // Eyes close
        for (float t = 0f; t < half; t += Time.deltaTime)
        {
            SetBlinkAlpha(t / half);
            yield return null;
        }

        // Eyes open
        for (float t = 0f; t < half; t += Time.deltaTime)
        {
            SetBlinkAlpha(1f - t / half);
            yield return null;
        }

        SetBlinkAlpha(0f);
    }

    void SetBlinkAlpha(float alpha)
    {
        Color color = blindVisionColor;
        color.a = alpha;
        blinkImage.color = color;
    }

    public override void OnDestroy()
    {
        base.OnDestroy();

        if (tunnelTexture != null) Destroy(tunnelTexture);
        if (tunnelImage == null && blinkImage == null && cam == null) return;

        RenderSettings.fog = oldFog;
        RenderSettings.fogColor = oldFogColor;
        RenderSettings.fogMode = oldFogMode;
        RenderSettings.fogStartDistance = oldFogStart;
        RenderSettings.fogEndDistance = oldFogEnd;

        if (cam != null)
        {
            cam.clearFlags = oldClearFlags;
            cam.backgroundColor = oldBackground;
        }
    }

    public bool IsInVisionCone(Vector3 direction)
    {
        float angle = Vector3.Angle(transform.forward, direction);
        return angle <= blindVisionAngle / 2f;
    }

    public bool CanDetectAtDistance(float distance)
    {
        return distance <= blindVisionDistance;
    }
}
