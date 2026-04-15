using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BlockSpawner : MonoBehaviour
{   
    public GameManager GameManager;
    public GameObject[] BlocksPrefab;
    [Header("Grid Spawner")]    
    public int Colomns;
    public int Rows;
    public float OffsetX;
    public float OffsetY;
    public Vector3 StartBlockPosition;

    [Header("Spiral Spawner")]
    public int NumberOfBlocks;
    public float RadiusStep;
    public float AngleStep;
    public float StartRadius;
    public Vector2 StartSpawnSpiralPosition;

    [Header("Circle Spawner")]
    public int NumberOfCircleBlocks;
    public float RadiusCircle;
    public Vector2 StartSpawnCirclePosition;

    private GameObject _blockInstance;
    private List <GameObject> _spawnedBlocks = new List <GameObject>();

    private void Awake()
    {
        _blockInstance = BlocksPrefab[Random.Range(0, BlocksPrefab.Length)];
    }

    public void SpawnBlocks1()
    {
        for(int colomn = 0; colomn < Colomns; colomn++)
        {
            for(int row = 0; row < Rows; row++)
            {
                Vector3 spawnPosition = StartBlockPosition + new Vector3(colomn * OffsetX, row * OffsetY);
                GameObject block = Instantiate(_blockInstance, spawnPosition, Quaternion. identity);
                _spawnedBlocks.Add(block);
                GameManager.SetBlocks(_spawnedBlocks);
            }
        }
        
    }

    public void SpawnBlocks2()
    {
        float currentRadius = StartRadius;
        float currentAngle = 0f;
        for(int i = 0; i < NumberOfBlocks; i++)
        {
            float angleRad = currentAngle * Mathf.Deg2Rad;
            float x = currentRadius * Mathf.Cos(angleRad);
            float y = currentRadius * Mathf.Sin(angleRad);
            Vector3 spawnPosition = StartSpawnSpiralPosition + new Vector2(x, y);
            GameObject block = Instantiate(_blockInstance, spawnPosition, Quaternion. identity);
            currentRadius += RadiusStep;
            currentAngle += AngleStep;
            _spawnedBlocks.Add(block);
            GameManager.SetBlocks(_spawnedBlocks);

        } 
    }

    public void SpawnBlocks3()
    {
        float angleBlock = 360f / NumberOfCircleBlocks;
        for (int i = 0; i < NumberOfCircleBlocks; i++)
        {
            float angle = i * angleBlock * Mathf.Deg2Rad;
            float x = RadiusCircle * Mathf.Cos(angle);
            float y = RadiusCircle * Mathf.Sin(angle);
            Vector3 spawnPosition = StartSpawnCirclePosition + new Vector2(x, y);
            GameObject block = Instantiate(_blockInstance, spawnPosition, Quaternion.identity);
            _spawnedBlocks.Add(block);
            GameManager.SetBlocks(_spawnedBlocks);
        }
    }
}

/*
    Циклы - это конструкции в языке программирования С#, которые позволяют выполнять какой-либо код определённое количество раз или бесконечное.
    Существует всего 4 цикла: while(true) / for (int i = 0; i < Length; i++) / foreach (var item in collection) / do while(true)

    1. while(true)
    {
        действие;   
    }
    цикл выполняется бесконечное количество раз, то есть делает бесконечное количество повторений действия в фигурных скобках пока условие true. 
    Как только условие становится false, то действие цикла прекращается. 

    2. for(int i = 0; i < Length; i++)
    {
        действие;
    }
    это цикл счётчик, его используют когда необходимо выполнить какое-либо действие определённое количество раз. Либо в том случае, если заранее известно количество повторений.
    int i = 0 - это начало отсчёта, вместо переменной i может быть любая другая. Главное, чтобы это было понятно по смыслу.
    i < Length - условие диапазона в котором работает цикл. Length - это последнее число диапазона, то есть (0, 10). 0 - начало диапазона, 10 - конец диапазона.
    i++ - это понятие инкремента/декремента. То есть простыми словами это увеличение значения на единицу(++), или уменьшение значения на единицу(--).

    3. foreach(var item in collection)
    {
        действие;
    }
    цикл, который позволяет перебирать элементы в пределах одной коллекции

    var - это универсальный тип данных, который понимает программа. Её смысл в том, что при её использовании образуется ссылка-указатель на место в памяти.
    item - это элемент (переменная)
    in - это ключевое слово в C# которое обозначает  предлог "в"
    collection - это специальная конструкция, которая позволяет сохранить в одном месте множество объектов одного типа. (в пакете находятся конфеты и ничего другого там быть не может) 

    4. do 
    {
        действие;
    }
    while(true)
    цикл, который позволяет явно выполнить действие пока условие true. Это аналог первого цикла, который предоставляет чуть более широкое место для выполняемого действия. 
*/
