using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIRainSpawner : MonoBehaviour
{
    public GameObject[] Prefabs;
    public RectTransform Parent;
    public float SpawnDeley;
    public float MinSpeed;
    public float MaxSpeed;

    private float CanvasWidth;
    private float CanvasHeight;

    private void Start()
    {
        CanvasHeight = Parent.rect.height;
        CanvasWidth = Parent.rect.width;
        InvokeRepeating(nameof(Spawn), 0, SpawnDeley);
    }

    private void Spawn()
    {
        var Obj = Instantiate(Prefabs[Random.Range(0, Prefabs.Length)], Parent);
        RectTransform rect = Obj.GetComponent<RectTransform>();
        float RandomX = Random.Range(-CanvasWidth / 2, CanvasWidth / 2);
        float SpawnY = CanvasHeight / 2 + 100;
        rect.anchoredPosition = new Vector2(RandomX, SpawnY);
        rect.rotation = Quaternion.Euler(0, 0, Random.Range(0, 360));
        float Speed = Random.Range(MinSpeed, MaxSpeed);
        Obj.GetComponent<UIFallingSprite>().Speed = Speed;
    }
}   