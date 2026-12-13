using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    // mozgás sebessége
    private float moveSpeed = 5f;

    // rigidbody amit mozgatni fogunk, és movement vector amiben a mozgatás irányát tároljuk (fel-le, oldalra)
    private Rigidbody2D rb;
    private Vector2 movement;
    private PlayerHealth playerHealth;
    private Animator animator;

    // playerinput asset
    private PlayerInput playerInput;
    private InputAction moveAction;

    // Start metódus, ami a játék indításakor, a GameObject aktiválása után fut le példányoknként egyszer, az Update előtt
    // A script indulásakor elvégzendő beállításokat, komponensek inicializálását végezzük benne
    void Start()
    {
        // a játékoshoz tartozó komponensek kiválasztása
        rb = GetComponent<Rigidbody2D>();
        playerInput = GetComponent<PlayerInput>();
        moveAction = playerInput.actions["Move"];

        animator = GetComponent<Animator>();

        rb.freezeRotation = true;

        playerHealth = GetComponent<PlayerHealth>();
    }

    // Update metódus, ami minden képkocka megjelenítése előtt fut -> FPS-től függ, hogy hányszor
    // Olyan műveleteket hajt végre, amik a játék közben folyamatosan változhatnak, pl inputok érzékelése
    void Update()
    {
        movement = moveAction.ReadValue<Vector2>();

        if (movement != Vector2.zero)
        {
            animator.speed = 1f;
            animator.SetBool("IsMoving", true);

            if (movement.x > 0)
            {
                rb.rotation = 0f;
            }
            else if (movement.x < 0)
            {
                rb.rotation = 180f;
            }
            else if (movement.y > 0)
            {
                rb.rotation = 90f;
            }
            else if (movement.y < 0)
            {
                rb.rotation = -90f;
            }
        }
        else if (!playerHealth.isDying)
        {
            animator.speed = 0f;
            animator.Play("Player_Walk", 0, 0f);
            animator.SetBool("IsMoving", false);
        }
    }

    // FixedUpdate metódus, amit általában fizikai eredetű mozgások hatásainak kifejtésére használunk
    // 0,02 másodpercenként fut
    void FixedUpdate()
    {
        rb.MovePosition(rb.position + movement * moveSpeed * Time.fixedDeltaTime);
    }
}