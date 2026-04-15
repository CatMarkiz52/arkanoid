using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
    public TMP_Text BlocksCountText;
    public TMP_Text PlayerAttemptsText;
    
    private int _blocksCount;
    private int _playerAttempts;

    private void Awake()
    {
        GameManager.OnPlayerAttemptsChanged += UpdatePlayerAttempts;
        GameManager.OnBlocksCountChanged += UpdateBlocksCount;
        UpdateBlocksCount(_blocksCount);
        UpdatePlayerAttempts(_playerAttempts);
    }

    private void OnDestroy()
    {
        GameManager.OnPlayerAttemptsChanged -= UpdatePlayerAttempts;
        GameManager.OnBlocksCountChanged -= UpdateBlocksCount;
    }

    private void UpdateBlocksCount(int value)
    {
        _blocksCount = value;
        BlocksCountText.text = $"Blocks Left: {_blocksCount}";
    }

    private void UpdatePlayerAttempts(int value)
    {
        _playerAttempts = value;
        PlayerAttemptsText.text = $"Attempts Left: {_playerAttempts}";
    }
}
/* TMP_Text - это специальный тип данных, который нужен для указания текста в Unity. Для того чтобы этот тип данных работал исправно, необходимо подключать библиотеку TMPro.
static - это спициальное слово в языке программирования C# которое позволяет обращаться к объекту класса напрямую, без создания экземпляра (объекта) класса. 
Поля класса это переменные которые запиcаны внутри класса и находятся между названием класса и первым методом.
Переменная - сундучок в котором лежат сокровища. У сундучка есть специальное имя по которому программа обращается к нему, чтобы получить сокровища. Сокровища - это 
любые данные.(числа, строки, тексты, игровые объекты и тому подобное)*/