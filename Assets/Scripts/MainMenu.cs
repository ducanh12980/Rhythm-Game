using UnityEngine;
using UnityEngine.SceneManagement;
public class MainMenu : MonoBehaviour
{

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space)) {
            PlayGame();
        }
    }

    public void PlayGame()
    {
        SceneManager.LoadSceneAsync(1);
    }
}
