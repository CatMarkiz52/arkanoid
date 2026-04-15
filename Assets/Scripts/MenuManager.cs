using UnityEngine;
using DG.Tweening;
using UnityEngine.UI;
using System;

public class MenuManager : MonoBehaviour
{
    [Header("----------Buttons----------")]
    [Space(10)]
    [SerializeField] private Button StartGameButton;
    [SerializeField] private Button OpenLevelsPanelButton;
    [SerializeField] private Button CloseLevelsPanelButton;
    [SerializeField] private Button QuitGameButton;

    [Header("----------Panels----------")]
    [Space(10)]
    [SerializeField] private GameObject LevelsPanel;
    [SerializeField] private CanvasGroup LoadingPanel;

    private void Awake()
    {
        StartGameButton.onClick.AddListener(PlayGame);
        OpenLevelsPanelButton.onClick.AddListener(OpenPanel);
        CloseLevelsPanelButton.onClick.AddListener(ClosePanel);
        QuitGameButton.onClick.AddListener(QuitGame);
        PlayGameButton.OnButtonPressed += ActivateLoadingPanel;
        LevelButton.OnButtonPressed += ActivateLoadingPanel;
    }

    private void ActivateLoadingPanel()
    {
        LoadingPanel.gameObject.SetActive(true);
        LoadingPanel.alpha = 0;
        LoadingPanel.DOFade(1f, 2f);
    }

    private void OnDestroy()
    {
        PlayGameButton.OnButtonPressed -= ActivateLoadingPanel;
        LevelButton.OnButtonPressed -= ActivateLoadingPanel;
    }

    private void PlayGame()
    {
        StartGameButton.transform.DOScale(0.8f, 0.2f).SetEase(Ease.InOutBounce).OnComplete(() =>
        {
            StartGameButton.transform.DOScale(1f, 0.2f).SetEase(Ease.InOutBounce).OnComplete(() =>
            {
                Debug.Log("Play");
            });
        });
    }

    private void OpenPanel()
    {
        OpenLevelsPanelButton.transform.DOScale(0.8f, 0.2f).SetEase(Ease.InOutBounce).OnComplete(() =>
        {
            OpenLevelsPanelButton.transform.DOScale(1f, 0.2f).SetEase(Ease.InOutBounce).OnComplete(() =>
            {
                Sequence seq = DOTween.Sequence();
                LevelsPanel.SetActive(true);
                LevelsPanel.transform.localScale = Vector3.zero;
                var panelTransform = LevelsPanel.GetComponent<RectTransform>();
                seq.Append(panelTransform.DOAnchorPos(Vector3.zero, 0.5f)).
                Join(LevelsPanel.transform.DOScale(1f, 0.5f));

            });
        });
    }

    private void ClosePanel()
    {
        CloseLevelsPanelButton.transform.DOScale(0.8f, 0.2f).SetEase(Ease.InOutBounce).OnComplete(() =>
        {
            CloseLevelsPanelButton.transform.DOScale(1f, 0.2f).SetEase(Ease.InOutBounce).OnComplete(() =>
            {
                var panelTransform = LevelsPanel.GetComponent<RectTransform>();
                Sequence seq = DOTween.Sequence();
                seq.Append(panelTransform.DOAnchorPos(new Vector3(0, -170), 0.5f)).
                Join(LevelsPanel.transform.DOScale(0f, 0.5f)).OnComplete(() => LevelsPanel.SetActive(false));
            });
        });
    }

    private void QuitGame()
    {
        QuitGameButton.transform.DOScale(0.8f, 0.2f).SetEase(Ease.InOutBounce).OnComplete(() =>
        {
            QuitGameButton.transform.DOScale(1f, 0.2f).SetEase(Ease.InOutBounce).OnComplete(() =>
            {
                Application.Quit();
            });
        });
    }
}
