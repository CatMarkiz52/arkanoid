using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class LevelTextManager : MonoBehaviour
{
    public TMP_Text LevelText;

    private int _levelIndex;

    private void Awake()
    {
        _levelIndex = SceneManager.GetActiveScene().buildIndex;

        LevelText.text = $"Level {_levelIndex}";
    }

}
/* 
switch - это специальная конструкция в языке программирования С#, которая позволяет выбрать одно из нескольких блоков кода для выполнения в зависимсти от значения выражения.
Ключевое слово switch объявляет начало конструкции и содержит в скобках выражение значение, которого будет проверяться.
Блок case определяет конкретное значение. Если значение выражения совпадает с значением case, то тогда код внутри этого блока выполнится.
break используется для завершения выполнения текущего блока case и выхода из всей конструкции switch. Без break выполнение перейдет в следующий case.
*/
