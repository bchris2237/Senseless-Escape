using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    public float walkSpeed = 4f;
    public float sprintSpeed = 8f;
    public float crouchSpeed = 2f;
    public float gravity = -9.81f;

    [Header("Interaction Settings")]
    public float interactionRange = 3f;
    public LayerMask interactableMask = 1;
    public Transform interactionPoint;

    [Header("Health & Lives")]
    public int maxHealth = 100;
    public int currentHealth;
    public int maxLives = 3;
    public int currentLives;
    public bool isHardcore = false;

    [Header("References")]
    public UnityEngine.UI.Slider healthSlider;

    private CharacterController controller;
    private Vector3 velocity;
    private bool isGrounded;
    private bool isSprinting;
    private bool isCrouching;
    private float originalHeight;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        originalHeight = controller.height;

        if (isHardcore)
        {
            maxHealth = 110;
            maxLives = 1;
        }

        currentHealth = maxHealth;
        currentLives = maxLives;
    }

    void Update()
    {
        HandleInput();
        CheckGrounded();
        MoveCharacter();
        ApplyGravity();
        HandleInteraction();
    }

    void CheckGrounded()
    {
        Ray groundRay = new Ray(transform.position + Vector3.up * 0.1f, Vector3.down);
        isGrounded = Physics.Raycast(groundRay, out RaycastHit hit, 1.1f, interactableMask);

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
            controller.center = new Vector3(0, controller.height / 2f, 0);
        }
        else
        {
            controller.height = originalHeight;
            controller.center = new Vector3(0, controller.height / 2f, 0);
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

    void HandleInteraction()
    {
        if (Input.GetMouseButtonDown(1))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit, interactionRange, interactableMask))
            {
                Interactable interactable = hit.collider.GetComponent<Interactable>();
                if (interactable != null)
                {
                    interactable.Interact(this);
                }
            }
        }
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        if (healthSlider != null) healthSlider.value = (float)currentHealth / maxHealth;

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    public void Die()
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