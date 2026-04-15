using UnityEngine;

public class Platform : MonoBehaviour
{
    [Range(1, 50)]public float Speed;
    public bool CanMove;
    public Joystick Joystick;

    private float _borderX = 7.56f;

    private void Start()
    {
        CanMove = true;
        GameManager.OnBlocksCountEnded += StopPlatform;
        GameManager.OnPlayerAttemptsEnded += StopPlatform;
        GameManager.OnBlocksCountEnded += StopPlatform;
        PauseManager.OnGamePaused += PausePlatform;
        PauseManager.OnGameResumed += ResumePlatform;
    }

    private void Update()
    {
        MouseInput();

        ClampPlatformPosition();
    }

    private void OnDestroy()
    {
        GameManager.OnBlocksCountEnded -= StopPlatform;
        GameManager.OnPlayerAttemptsEnded -= StopPlatform;
        GameManager.OnBlocksCountEnded -= StopPlatform;
        PauseManager.OnGamePaused -= PausePlatform;
        PauseManager.OnGameResumed -= ResumePlatform;
    }

    private void PausePlatform()
    {
        CanMove = false;
    }

    private void ResumePlatform()
    {
        CanMove = true;
    }

    private void StopPlatform()
    {
        CanMove = false;
        Invoke(nameof(ReturnPlatform), 0.5f);
    }

    private void ReturnPlatform()
    {
        transform.position = new Vector3(0, transform.position.y);
    }


    private void Move()
    {
        if (Input.GetKey(KeyCode.LeftArrow))
        {
            transform.position += Vector3.left * Speed * Time.deltaTime;
        }

        if (Input.GetKey(KeyCode.RightArrow))
        {
            transform.position += Vector3.right * Speed * Time.deltaTime;
        }
    }

    private void MouseInput()
    {
        float horizontal = Joystick.Horizontal;
        if (CanMove)
        {
            transform.position += Vector3.right * horizontal * Speed * Time.deltaTime;
        }
    }

    private void ClampPlatformPosition()
    {
        if (transform.position.x > _borderX)
        {
            transform.position = new Vector2(_borderX, transform.position.y);
        }

        if (transform.position.x < -_borderX)
        {
            transform.position = new Vector2(-_borderX, transform.position.y);
        }
    }
}
/*
-------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Библиотеки-это набор инструкции для кода.
-------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Модификаторы доступа это уровни доступа твоих данных. Существует 2 вида: public и private. Модификатор public позволяет предоставить доступ к данным для чтения и изменения в Unity и 
других скриптах. Модификатор private предоставляет доступ исключительно в скрипте в котором указаны данные. То есть в других скриптах они не доступны ни для чтения, ни для изме
нения. В Unity для изменения они также не доступны. 
-------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Input- это класс через который происходит обработка пользовательского ввода.
-------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
ТИПЫ ДАННЫХ

C# это строго типизированный язык программирования. Это означает что ты должен явно (напрямую) указывать тип объектов с которыми работаешь. 
Для этого существуют типы данных. Типы данных это указатель для программы с каким данными (числа, строки, символы, картинки, и тд) нужно работать.
Вот основные типы данных: 
1. int - целое число 
2. float -дробное число 
3. string - строка 
4. bool - логический тип данных, который позволяет работать с разветвлением кода. То есть можно добавить несколько условий и действий, которые будут выполнены.
Логический тип данных bool принимает 2 значения (true/false) в зависимости от контекста.

-------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

Условная конструкция if нужна для разветвления кода в программе, то есть для добавления нескольких условий и выполняемых действий к этим условиям.

if(true) - условие в круглых скобках. Оно может быть true, а может быть false. Если оно true, выполнится действие 1. Если fasle, то выполнится действие 2.
{
    действие 1
}

Условную конструкцию можно использовать с блоком else

if(true)
{
    действие 1;
}
else
{
    действие 2;
}

true-правда,false-ложь,if-если,else-иначе, в другом случае. После ключевого слова else никогда не ставятся круглые скобки.

-------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
*/