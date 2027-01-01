using UnityEngine;

public class MutePlayer : BasePlayerMovement
{
    [Header("Mute-Specific Settings")]
    public float throatClearChance = 0.1f;
    public float soundCooldown = 3f;
    public float soundDuration = 0.5f;
    public AudioClip throatClearSound;

    [Header("Voice Imitation Vulnerability")]
    public float voiceImitationWindow = 2f;
    public float voiceImitationCooldown = 5f;

    private float lastSoundTime = 0f;
    private float lastVoiceImitationUsed = 0f;
    private AudioSource audioSource;
    private bool isCurrentlyMakingSound = false;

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

        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }

        Debug.Log("Player is MUTE - Cannot produce sound, vulnerable to voice imitation");
    }

    void Update()
    {
        if (!IsOwner) return;

        HandleMouseLook();
        HandleInput();
        CheckGrounded();
        MoveCharacter();
        ApplyGravity();
        UpdateMuteMechanics();
    }

    void UpdateMuteMechanics()
    {
        if (Time.time - lastSoundTime > soundCooldown)
        {
            TryProduceInvoluntarySound();
        }
    }

    void TryProduceInvoluntarySound()
    {
        if (Random.value < throatClearChance)
        {
            ProduceSound();
        }
    }

    public void ProduceSound()
    {
        lastSoundTime = Time.time;
        isCurrentlyMakingSound = true;

        if (throatClearSound != null)
        {
            audioSource.PlayOneShot(throatClearSound);
        }

        Invoke("StopSound", soundDuration);

        NotifyNearbyMonsters();
    }

    void StopSound()
    {
        isCurrentlyMakingSound = false;
    }

    void NotifyNearbyMonsters()
    {
        Collider[] nearby = Physics.OverlapSphere(transform.position, 10f, 1);
        foreach (Collider col in nearby)
        {
            MonsterDetection monster = col.GetComponent<MonsterDetection>();
            if (monster != null)
            {
                monster.ReactToSound(transform.position);
            }
        }
    }

    public bool IsCurrentlyMakingSound()
    {
        return isCurrentlyMakingSound;
    }

    public bool CanUseVoiceImitation()
    {
        return Time.time - lastVoiceImitationUsed > voiceImitationCooldown;
    }

    public void UseVoiceImitation()
    {
        lastVoiceImitationUsed = Time.time;
    }

    public float GetVoiceImitationWindow()
    {
        return voiceImitationWindow;
    }
}