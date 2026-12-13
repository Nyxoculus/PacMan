using UnityEngine;

public class EnemyCollision : MonoBehaviour
{
    // beépített metódus
    // mi történjen, ha a játékos és a szellem ütközik
    private void OnCollisionEnter2D(Collision2D collision)
    {
        // a collision objektumon keresztül ki tudjuk választani a playerhealth scriptünkből az objektumot
        PlayerHealth player = collision.gameObject.GetComponent<PlayerHealth>();

        if (player != null)
        {
            player.TakeDamage(1);
        }
    }
}