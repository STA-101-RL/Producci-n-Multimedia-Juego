using UnityEngine;
using UnityEngine.SceneManagement;
public class THANKS : MonoBehaviour
{

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            SceneManager.LoadScene("THANKS");
        }
    }
}
