using UnityEngine;

public class DeafPlayer : BasePlayerMovement
{
    [Header("Deaf-Specific Settings")]
    public float audioVolume = 0.3f;
    public float footstepDetectModifier = 0.4f;
    public bool showVisualThreatIndicators = true;
    public Color threatIndicatorColor = Color.red;

    [Header("Visual Cues")]
    public float threatDetectionRadius = 8f;
    public LayerMask threatLayers = 1;

    private Material flashMaterial;
    private float lastThreatCheck = 0f;

    protected override void Start()
    {
        base.Start();

        if (audioListener != null) audioListener.volume = audioVolume;

        CreateFlashMaterial();
        Debug.Log("Player is DEAF - Audio muffled, visual cues needed");
    }

    void CreateFlashMaterial()
    {
        Shader shader = Shader.Find("Unlit/Color");
        flashMaterial = new Material(shader);
        flashMaterial.color = threatIndicatorColor;
    }

    public override void TakeDamage(int damage)
    {
        base.TakeDamage(damage);
        FlashThreatIndicator();
    }

    void FlashThreatIndicator()
    {
        if (!showVisualThreatIndicators) return;

        Camera cam = Camera.main;
        if (cam != null && flashMaterial != null)
        {
            cam.RenderWithShader(flashMaterial, "Hidden/Internal-Colormask");
            Invoke("ClearFlash", 0.3f);
        }
    }

    void ClearFlash()
    {
        Camera cam = Camera.main;
        if (cam != null)
        {
            cam.ResetProjectionMatrix();
        }
    }

    public float GetFootstepDetectModifier()
    {
        return footstepDetectModifier;
    }

    public bool DetectThreat()
    {
        return Physics.CheckSphere(transform.position, threatDetectionRadius, threatLayers);
    }

    protected override void TakeDamage(int damage)
    {
        base.TakeDamage(damage);
    }
}