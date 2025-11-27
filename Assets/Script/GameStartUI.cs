using UnityEngine;
using UnityEngine.SceneManagement;

public class GameStartUI : MonoBehaviour
{
    public void SceneChange()
    {
        SceneManager.LoadScene("PlayScene");
    }
}
