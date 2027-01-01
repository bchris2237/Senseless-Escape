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
    private float flashEndTime = 0f;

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
        AudioListener.volume = audioVolume;

        CreateFlashMaterial();
        Debug.Log("Player is DEAF - Audio muffled, visual cues needed");
    }

    void Update()
    {
        if (!IsOwner) return;

        HandleMouseLook();
        HandleInput();
        CheckGrounded();
        MoveCharacter();
        ApplyGravity();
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
            cam.backgroundColor = threatIndicatorColor;
            flashEndTime = Time.time + 0.3f;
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
}