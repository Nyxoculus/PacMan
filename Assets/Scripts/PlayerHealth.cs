using UnityEngine;
using System.Collections;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] private int health = 3;

    // ezt az editorban húzzuk be
    [SerializeField] private GameObject gameOverImage;

    private Animator animator;
    private SpriteRenderer spriteRenderer;

    // a PlayerController ebből tudja, hogy már haldoklik
    public bool isDying = false;

    void Start()
    {
        animator = GetComponent<Animator>();

        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void TakeDamage(int damage)
    {
        health -= damage;
        StartCoroutine(TakeDamageVisual());

        if (health <= 0)
        {
            StartCoroutine(Death());
        }
    }

    // egy pillanatra pirosra színezi a játékost
    private IEnumerator TakeDamageVisual()
    {
        spriteRenderer.color = Color.red;
        yield return new WaitForSeconds(0.05f);
        spriteRenderer.color = Color.white;
    }

    public IEnumerator Death()
    {
        animator.speed = 1f;
        animator.SetTrigger("Death");
        isDying = true;

        yield return new WaitForSeconds(0.85f);

        gameOverImage.SetActive(true);
        Time.timeScale = 0f;
    }
}