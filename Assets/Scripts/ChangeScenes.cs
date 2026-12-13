using UnityEngine;
using UnityEngine.SceneManagement;

public class ChangeScenes : MonoBehaviour
{
    // az editorban adjuk meg, melyik pályára lépjen át
    [SerializeField] private string nextSceneName;

    // akkor fut le, ha valami belép a triggerbe
    private void OnTriggerEnter2D(Collider2D other)
    {
        // csak a játékosra reagál
        if (other.CompareTag("Player"))
        {
            SceneManager.LoadScene(nextSceneName);
        }
    }
}