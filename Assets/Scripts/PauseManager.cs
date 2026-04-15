using UnityEngine;
using UnityEngine.UI;
using System;
using DG.Tweening;

public class PauseManager : MonoBehaviour
{
    public static event Action OnGamePaused;
    public static event Action OnGameResumed;

    public CanvasGroup PauseGamePanel;
    public Button PauseButton;
    public Button ResumeButton;
    public Slider SpeedSlider;

    private RectTransform _panelTransform;
    private Platform _platform;

    private void Awake()
    {
        _platform = FindFirstObjectByType<Platform>();
        PauseButton.onClick.AddListener(PauseGame);
        ResumeButton.onClick.AddListener(ResumeGame);
        _panelTransform = PauseGamePanel.GetComponent<RectTransform>();

        GameManager.OnPanelActivated += DeactivatePauseButton;
        SpeedSlider.minValue = 1f;
        SpeedSlider.maxValue = 50f;
        SpeedSlider.value = _platform.Speed;
        SpeedSlider.onValueChanged.AddListener(ChangeSlider);
    }

    private void ChangeSlider(float value)
    {
        _platform.Speed = value;
    }

    private void DeactivatePauseButton()
    {
        PauseButton.gameObject.SetActive(false);
    }

    private void PauseGame()
    {
        PauseButton.interactable = false;
        OnGamePaused?.Invoke();
        PauseButton.transform.DOScale(0.8f, 0.3f).OnComplete(() =>
        {
            PauseButton.transform.DOScale(Vector3.one, 0.3f).OnComplete(() =>
            {
                PauseGamePanel.gameObject.SetActive(true);
                PauseGamePanel.gameObject.transform.localScale = Vector3.zero;
                PauseGamePanel.alpha = 0;
                Vector3 startPosition = new Vector3(819, 361);
                _panelTransform.anchoredPosition = startPosition;

                PauseGamePanel.gameObject.transform.DOScale(1f, 0.3f);
                _panelTransform.DOAnchorPos(Vector3.zero, 0.3f);
                PauseGamePanel.DOFade(1f, 0.3f);
            });
        });
    }

    private void ResumeGame()
    {
        ResumeButton.transform.DOScale(0.8f, 0.3f).OnComplete(() =>
        {
            ResumeButton.transform.DOScale(Vector3.one, 0.3f).OnComplete(() =>
            {
                Vector3 endPosition = new Vector3(819, 361);
                PauseGamePanel.gameObject.transform.DOScale(0f, 0.3f);
                _panelTransform.DOAnchorPos(endPosition, 0.3f);
                PauseGamePanel.DOFade(0f, 0.3f).OnComplete(() =>
                {
                    OnGameResumed?.Invoke();
                    PauseGamePanel.gameObject.SetActive(false);
                    PauseButton.interactable = true;
                });
            });
        });
    }

    private void OnDestroy()
    {
        GameManager.OnPanelActivated -= DeactivatePauseButton;
    }
}
/*
При обращении к компоненту Transform с большой буквы, мы обращаемся к всему классу Трансформа. При обращению к компоненту transform с маленькой буквы, мы обращаемся к трансформу конкретнго объекта.

Когда писать Transform с большой буквы:
1. Для типа данных: когда записываем переменную, которая должна ссылаться на компонент.

Когда писать transform с маленькой буквы:
1. Для доступа к компоненту текущего GameObject. Это специальное свойство, которое автоматически предоставляется всем объектам MonoBehaviour, и возвращает ссылку на компонент.



В Unity Vector3 - это структура данных для представления точки или направления в 3Д пространстве, (X, Y, Z) - координаты. Это используется для позиций, скоростей, масштабирования. Использовать Vector3 нужно тогда, когда необходимо работать сразу с тремя связанными значениями (например, местоположение объекта). И float (дробное значение) для одной величины (например скорость по оси Х или время). 

Когда использовать Vector3:
1. Позиция объекта: transform.position 
2. Скорость и ускорение: rigidbody.velocity или rigidbody.AddForce
3. Направление: Куда смотрит объект, направление движения. 
4. Масштаб: transform.localScale
5. Цвет: Класс Color в Unity тоже использует Vector3 (R, G, B)

Когда использовать float:
1. Скорость по одной оси: Если объект движется только по Х или по У
2. Время: Time.deltaTime 
3. Масштаб по одной оси: Если нужно масштабировать объект только по оси Х 

*/