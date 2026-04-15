using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayGameButton : MonoBehaviour
{
    public static event Action OnButtonPressed;
    
    [SerializeField] private Button _playGameButton;

    private void Awake()
    {
        _playGameButton.onClick.AddListener(PlayGame);
    }

    private void PlayGame()
    {
        OnButtonPressed?.Invoke();

        StartCoroutine(LaunchDelay());
    }

    private IEnumerator LaunchDelay()
    {
        yield return new WaitForSeconds(2f);

        int levelToLoad = ProgressService.UnlockedLevel;
        SceneManager.LoadScene(levelToLoad);
    }
}
