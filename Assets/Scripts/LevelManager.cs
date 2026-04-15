using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    public Block Block;
    public BlockSpawner BlockSpawner;
    public static int behaviourIndex;

    private delegate void _blockBehaviour();
    private delegate void _spawnBehaviour();

    private void Start()
    {
        int levelIndex = SceneManager.GetActiveScene().buildIndex;
        SetupLevel(levelIndex);

        Block.gameObject.SetActive(false);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }

    private void SetupLevel(int levelIndex)
    {
        _blockBehaviour[] behaviours = new _blockBehaviour[]
        {
            Block.Behaviour1, Block.Behaviour2, Block.Behaviour3
        };

        _spawnBehaviour[] spawns = new _spawnBehaviour[]
        {
            BlockSpawner.SpawnBlocks1, BlockSpawner.SpawnBlocks2, BlockSpawner.SpawnBlocks3
        };

        LevelCombination combination;

        if (LevelCombinationsStorage.Combinations.ContainsKey(levelIndex))
        {
            combination = LevelCombinationsStorage.Combinations[levelIndex];
        }
        else
        {
            combination = GenerateUniqueCombination();
            LevelCombinationsStorage.Combinations.Add(levelIndex, combination);
        }

        spawns[combination.SpawnIndex]();
        behaviours[combination.BehaviourIndex]();
    }

    private LevelCombination GenerateUniqueCombination()
    {
        int maxCombinations = 3 * 3;

        if (LevelCombinationsStorage.Combinations.Count >= maxCombinations)
        {
            Debug.LogError("Unique Levels out!");
            return new LevelCombination(0, 0);
        }

        int spawn;
        int behaviour;

        do
        {
            spawn = Random.Range(0, 3);
            behaviour = Random.Range(0, 3);
        }
        while (IsCombinationsUsed(spawn, behaviour));
        behaviourIndex = behaviour;

        return new LevelCombination(spawn, behaviour);
    }

    private bool IsCombinationsUsed(int spawn, int behaviour)
    {
        foreach (var combo in LevelCombinationsStorage.Combinations.Values)
        {
            if (combo.SpawnIndex == spawn && combo.BehaviourIndex == behaviour)
            {
                return true;
            }
        }
        return false;
    }

    public static int ReturnBehaviourIndex()
    {
        return behaviourIndex;
    }
}
/* delegate - это специальный тип данных который предназначен для хранения методов внутри себя. Тоесть при помоши delegate можно передовать методы между классами по ссылке.
List -  это специальная коллекция которая позволяет в режиме реального времени изменять размер колличества объектов внутри самой себя. 
Метод - это специальный блок кода, который озночает выполнение любого действия. Выделяют два типа методов:
 №1 Системные методы, которые встроены в Unity.(Awake, Start, Update, OnCollisionEnter, OnTriggerEnter, Range, OnDestroy).
 №2 Пользовательские методы.

 */