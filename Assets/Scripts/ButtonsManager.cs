using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using DG.Tweening;
using System;
using System.Collections;

public class ButtonsManager : MonoBehaviour
{
    public static event Action OnButtonPressed;

    public Button NextLevelButton;
    public Button[] RestartGameButtons;
    public Button[] ExitMenuButtons;

    private LevelCompleteHandler _levelCompleteHandler;

    private void Awake()
    {
        if (SceneManager.GetActiveScene().buildIndex == 9)
        {
            NextLevelButton.gameObject.SetActive(false);
        }

        NextLevelButton.onClick.AddListener(NextLevel);
        RestartLevel(RestartGameButtons);
        ExitMenuGame(ExitMenuButtons);

        _levelCompleteHandler = FindFirstObjectByType<LevelCompleteHandler>();
    }

    private void NextLevel()
    {
        _levelCompleteHandler.CompleteLevel();
        Sequence seq = DOTween.Sequence();
        seq.Join(NextLevelButton.transform.DOScale(0.8f, 0.3f))
        .Append(NextLevelButton.transform.DOScale(1f, 0.3f)).OnComplete(() =>
        {
            OnButtonPressed?.Invoke();

            StartCoroutine(Delay());
        });

        IEnumerator Delay()
        {
            yield return new WaitForSeconds(LoadingPanelsManager.AnimationTime);

            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        }
    }

    private void RestartLevel(Button[] buttons)
    {
        for (int i = 0; i < buttons.Length; i++)
        {
            int buttonIndex = i;
            buttons[i].onClick.AddListener(() =>
            {
                buttons[buttonIndex].transform.DOScale(0.8f, 0.3f).OnComplete(() =>
                {
                    buttons[buttonIndex].transform.DOScale(0.8f, 0.3f).OnComplete(() =>
                    {
                        OnButtonPressed?.Invoke();

                        StartCoroutine(Delay());
                    });
                });

            });
        }

        IEnumerator Delay()
        {
            yield return new WaitForSeconds(LoadingPanelsManager.AnimationTime);

            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }

    private void ExitMenuGame(Button[] buttons)
    {
        for (int i = 0; i < buttons.Length; i++)
        {
            int buttonIndex = i;
            buttons[i].onClick.AddListener(() =>
            {
                buttons[buttonIndex].transform.DOScale(0.8f, 0.3f).OnComplete(() =>
                {
                    buttons[buttonIndex].transform.DOScale(Vector3.one, 0.3f).OnComplete(() =>
                    {
                        OnButtonPressed?.Invoke();
                        StartCoroutine(Delay());
                    });                    
                });
            });
        }

        IEnumerator Delay()
        {
            yield return new WaitForSeconds(LoadingPanelsManager.AnimationTime);

            SceneManager.LoadScene(0);
        }
    }
}
/*
 Обращение к элементам внутри массива происходит через кваратные скобки.
*/
