using UnityEngine;

public class CherryCollision : MonoBehaviour
{
    // az editorban húzzuk be a győzelem képet
    [SerializeField] GameObject gameWonImage;

    // akkor fut le, ha valami ütközik a cseresznyével
    private void OnCollisionEnter2D(Collision2D collision)
    {
        // megnézzük, hogy a játékos ért-e hozzá
        PlayerHealth player = collision.gameObject.GetComponent<PlayerHealth>();

        if (player != null)
        {
            // megjelenik a győzelem kép, és megáll a játék
            gameWonImage.SetActive(true);
            Time.timeScale = 0f;
        }
    }
}