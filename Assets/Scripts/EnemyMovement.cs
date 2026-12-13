using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    // SerializeField -> paraméterek, az editorban tudjuk beállítani az értékét
    [SerializeField] private Transform pointStart;
    [SerializeField] private Transform pointEnd;

    [SerializeField] private float moveSpeed = 2f;

    private Rigidbody2D rb;

    // target -> az ellenség mindig a target irányába halad, ha azt eléri, a target a másik pont lesz
    private Transform target;

    // a SpriteRenderer-t fogjuk használni, hogy a megfelelő irányba fordítsuk az ellenséget
    private SpriteRenderer spriteRenderer;

    void Start()
    {
        // a kezdőponttól indulunk, így a target a másik pont
        target = pointEnd;

        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        // minden Update futtatással közelebb mozgatjuk a target-hez
        transform.position = Vector2.MoveTowards(transform.position,
                                                 target.position,
                                                 moveSpeed * Time.deltaTime);
        // ha elérte a targetet, megfordul
        if (Vector2.Distance(transform.position, target.position) < 0.01f)
        {
            if (target == pointStart)
            {
                target = pointEnd;
                spriteRenderer.flipX = true;
            }
            else
            {
                target = pointStart;
                spriteRenderer.flipX = false;
            }
        }
    }
}
