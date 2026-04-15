using DG.Tweening;
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LevelButton : MonoBehaviour
{
    public static event Action OnButtonPressed;

    [SerializeField] private int _levelIndex;
    [SerializeField] private Button _button;
    [SerializeField] private Sprite _buttonSprite;

    private void Awake()
    {
        _button.interactable = _levelIndex <= ProgressService.UnlockedLevel;

        if (_button.interactable == true) GetComponent<Image>().sprite = _buttonSprite;

        _button.onClick.AddListener(LoadLevel);
    }

    private void LoadLevel()
    {
        _button.transform.DOScale(0.8f, 0.2f).SetEase(Ease.InOutBounce).OnComplete(() =>
        {
            _button.transform.DOScale(1f, 0.2f).SetEase(Ease.InOutBounce).OnComplete(() =>
            {
                OnButtonPressed?.Invoke();

                StartCoroutine(LaunchDelay());
            });
        });
    }

    private IEnumerator LaunchDelay()
    {
        yield return new WaitForSeconds(2f);

        SceneManager.LoadScene(_levelIndex);
    }
}
