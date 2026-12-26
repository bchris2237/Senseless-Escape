using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class BasePlayerMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    public float walkSpeed = 4f;
    public float sprintSpeed = 8f;
    public float crouchSpeed = 2f;
    public float gravity = -9.81f;

    [Header("Mouse Look Settings")]
    public float mouseSensitivity = 100f;
    public Transform cameraTarget;

    [Header("Health & Lives")]
    public int maxHealth = 100;
    public int currentHealth;
    public int maxLives = 3;
    public bool isHardcore = false;

    [Header("References")]
    public UnityEngine.UI.Slider healthSlider;
    public AudioListener audioListener;

    protected CharacterController controller;
    protected Vector3 velocity;
    protected bool isGrounded;
    protected bool isSprinting;
    protected bool isCrouching;
    protected float originalHeight;

    protected float xRotation = 0f;
    protected float yRotation = 0f;

    public static BasePlayerMovement Instance;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        controller = GetComponent<CharacterController>();
        originalHeight = controller.height;

        if (audioListener == null)
            audioListener = GetComponent<AudioListener>();

        if (isHardcore)
        {
            maxHealth = 110;
            maxLives = 1;
        }

        currentHealth = maxHealth;
        currentLives = maxLives;

        if (cameraTarget == null)
        {
            cameraTarget = Camera.main.transform;
        }

        if (cameraTarget != null)
        {
            Cursor.lockState = CursorLockMode.Locked;
            xRotation = cameraTarget.localEulerAngles.x;
        }
    }

    void Update()
    {
        HandleMouseLook();
        HandleInput();
        CheckGrounded();
        MoveCharacter();
        ApplyGravity();
    }

    void HandleMouseLook()
    {
        if (cameraTarget == null) return;

        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

        yRotation += mouseX;
        yRotation = Mathf.Clamp(yRotation, -360f, 360f);
        transform.rotation = Quaternion.Euler(0, yRotation, 0);

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);
        cameraTarget.localRotation = Quaternion.Euler(xRotation, 0, 0);
    }

    void CheckGrounded()
    {
        Ray groundRay = new Ray(transform.position + Vector3.up * 0.1f, Vector3.down);
        isGrounded = Physics.Raycast(groundRay, out RaycastHit hit, 1.1f, 1);

        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }
    }

    void HandleInput()
    {
        isSprinting = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
        isCrouching = Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl);
    }

    void MoveCharacter()
    {
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveZ = Input.GetAxisRaw("Vertical");

        Vector3 move = transform.right * moveX + transform.forward * moveZ;

        if (isCrouching)
        {
            controller.height = originalHeight / 2f;
            controller.center = Vector3.up * (controller.height / 2f);
        }
        else
        {
            controller.height = originalHeight;
            controller.center = Vector3.up * (controller.height / 2f);
        }

        float targetSpeed = walkSpeed;

        if (isSprinting && !isCrouching)
        {
            targetSpeed = sprintSpeed;
        }
        else if (isCrouching)
        {
            targetSpeed = crouchSpeed;
        }

        controller.Move(move * targetSpeed * Time.deltaTime);
    }

    void ApplyGravity()
    {
        if (!isGrounded)
        {
            velocity.y += gravity * Time.deltaTime;
        }

        controller.Move(velocity * Time.deltaTime);
    }

    public virtual void TakeDamage(int damage)
    {
        currentHealth -= damage;
        if (healthSlider != null) healthSlider.value = (float)currentHealth / maxHealth;

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    public void TakeThirdDamage()
    {
        int damage = Mathf.CeilToInt(maxHealth / 3f);
        TakeDamage(damage);
    }

    public virtual void Die()
    {
        currentLives--;
        if (currentLives > 0)
        {
            currentHealth = maxHealth;
        }
        else
        {
            Debug.Log("Game Over!");
        }
    }

    public void Heal(int amount)
    {
        currentHealth = Mathf.Min(currentHealth + amount, maxHealth);
        if (healthSlider != null) healthSlider.value = (float)currentHealth / maxHealth;
    }
}