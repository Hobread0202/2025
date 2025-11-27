using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance { get; private set; }

    public event Action OnTimeEvent;

    private float _timer = 0f;
    private bool _timerOnOff = false;
    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
            SceneManager.sceneLoaded += OnSceneLoaded;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    private void Update()
    {
        if (_timerOnOff == true)
        {
            _timer += Time.deltaTime;
            if (_timer >= 30f)
            {
                OnTimeEvent?.Invoke();
                _timer = 0f;
            }
            Debug.Log("½Ã°£"+_timer);
        }
        
    }
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {        
        if (scene.name == "PlayScene")
        {
            _timer = 0f;
            _timerOnOff = true;
            Debug.Log(_timer);
        }
        else
        {
            _timerOnOff = false;
        }
    }

    public void GameOver()
    {
        SceneManager.LoadScene("MainScene");
    }
}
