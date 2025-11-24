using UnityEngine;
using UnityEngine.SceneManagement;

public class DoorEnterController : MonoBehaviour
{
    public string NextLevel;
    public bool playerInTrigger;

    private void Update()
    {
        if (!playerInTrigger)
        {
            return;
        }

        if (Input.GetKeyDown(KeyCode.LeftControl))
        {
            LoadTargetScene();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInTrigger = true;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInTrigger = false;
        }
    }
    private void LoadTargetScene()
    {
        if (!string.IsNullOrEmpty(NextLevel))
        {
            SceneManager.LoadScene(NextLevel);
        }
    }
}
