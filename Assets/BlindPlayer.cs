using UnityEngine;

public class BlindPlayer : BasePlayerMovement
{
    [Header("Blind-Specific Settings")]
    public float blindVisionAngle = 60f;
    public float blindVisionDistance = 5f;
    public float peripheralVisionMultiplier = 0.3f;
    public Color blindVisionColor = Color.black;

    [Header("Tunnel Vision")]
    public float blinkIntervalMin = 2f;
    public float blinkIntervalMax = 5f;
    public float blinkDuration = 0.2f;

    private float lastBlinkTime = 0f;
    private float nextBlinkTime = 1f;
    private bool isInBlink = false;
    private float blinkEndTime = 0f;

    protected override void Start()
    {
        base.Start();

        if (audioListener != null) audioListener.volume = 0.3f;

        nextBlinkTime = Time.time + Random.Range(blinkIntervalMin, blinkIntervalMax);
        Debug.Log("Player is BLIND - Tunnel vision active");
    }

    void Update()
    {
        base.Update();
        UpdateBlindEffects();
    }

    void UpdateBlindEffects()
    {
        HandleTunnelVision();
    }

    void HandleTunnelVision()
    {
        if (isInBlink)
        {
            if (Time.time >= blinkEndTime)
            {
                isInBlink = false;
            }
            else
            {
                Camera mainCam = Camera.main;
                if (mainCam != null)
                {
                    float t = (Time.time - (blinkEndTime - blinkDuration)) / blinkDuration;
                    Color faded = Color.Lerp(Color.black, blindVisionColor, t);
                    mainCam.backgroundColor = faded;
                }
            }
            return;
        }

        if (Time.time >= nextBlinkTime)
        {
            StartCoroutine(BlinkRoutine());
            nextBlinkTime = Time.time + Random.Range(blinkIntervalMin, blinkIntervalMax);
        }
    }

    System.Collections.IEnumerator BlinkRoutine()
    {
        isInBlink = true;
        blinkEndTime = Time.time + blinkDuration;

        Camera mainCam = Camera.main;
        if (mainCam != null)
        {
            mainCam.backgroundColor = Color.black;
        }

        yield return new WaitForSeconds(blinkDuration);
        isInBlink = false;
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

    protected override void TakeDamage(int damage)
    {
        base.TakeDamage(damage);
    }
}