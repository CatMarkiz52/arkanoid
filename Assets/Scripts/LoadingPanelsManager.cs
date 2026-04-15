using UnityEngine;
using DG.Tweening;
using System;
using Random = UnityEngine.Random;

public class LoadingPanelsManager : MonoBehaviour
{
    public static float AnimationTime { get; private set; }

    public RectTransform TopPart;
    public RectTransform BottomPart;
    public RectTransform LeftPart;
    public RectTransform RightPart;

    private LoadingType _loadingType;

    private void Awake()
    {
        ButtonsManager.OnButtonPressed += ChooseType;
    }

    private enum LoadingType
    {
        Width,
        Height
    }

    private void AnimateWidthParts()
    {
        float animationTime = 1.5f;
        AnimationTime = animationTime;

        Vector3 endPostionLeftPart = new Vector3(-252f, 0);
        Vector3 endPostionRightPart = new Vector3(252f, 0);
        Sequence seq = DOTween.Sequence();
        seq.Append(LeftPart.DOAnchorPos(endPostionLeftPart, animationTime)).
            Join(RightPart.DOAnchorPos(endPostionRightPart, animationTime));
    }

    private void AnimateHeightParts()
    {
        float animationTime = 1.5f;
        AnimationTime = animationTime;

        Vector3 endPostionTopPart = new Vector3(0f, 252f);
        Vector3 endPostionBottomPart = new Vector3(0f, -252f);
        Sequence seq = DOTween.Sequence();
        seq.Append(TopPart.DOAnchorPos(endPostionTopPart, animationTime)).
            Join(BottomPart.DOAnchorPos(endPostionBottomPart, animationTime));
    }

    private void SetType()
    {
        switch (_loadingType)
        {
            case LoadingType.Width: AnimateWidthParts(); break;
            case LoadingType.Height: AnimateHeightParts(); break;
        }
    }

    private void ChooseType()
    {
        LoadingType[] types = (LoadingType[])Enum.GetValues(typeof(LoadingType));
        _loadingType = types[Random.Range(0, types.Length)];
        SetType();
        ButtonsManager.OnButtonPressed -= ChooseType;
    }
}