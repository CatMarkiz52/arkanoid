using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static event Action OnPanelActivated;
    public static event Action<int> OnBlocksCountChanged;
    public static event Action OnBlocksCountEnded;
    public static event Action<int> OnPlayerAttemptsChanged;
    public static event Action OnPlayerAttemptsEnded;
    public GameObject WinGamePanel;
    public GameObject LoseGamePanel;


    private List <GameObject> _blocks = new List <GameObject>();

    private int _playerAttempts = 5;


    private void Start()
    {
        StartCoroutine(CheckBlocksCount());

        Ball.OnBallFalledDestroyBorder += HandleAttempts;
        OnPlayerAttemptsChanged?.Invoke(_playerAttempts);
    }

    private void OnDestroy() 
    {
        Ball.OnBallFalledDestroyBorder -= HandleAttempts;
    }

    public void SetBlocks(List <GameObject> blocks)
    {
        _blocks = blocks;
        OnBlocksCountChanged?.Invoke(_blocks.Count);
    }

    private void HandleAttempts()
    {
        if(_playerAttempts == 1)
        {
            OnPlayerAttemptsChanged?.Invoke(_playerAttempts);
            OnPlayerAttemptsEnded?.Invoke();
            ActivateLoseGamePanel();
            return;
        }
        _playerAttempts--;
        OnPlayerAttemptsChanged?.Invoke(_playerAttempts);
    }

    private IEnumerator CheckBlocksCount()
    {
        yield return new WaitForSeconds(5);
        
        while(_blocks.Count > 0)
        {
            for(int i = 0; i < _blocks.Count; i++)
            {
                if(_blocks[i] == null)
                {
                    _blocks.RemoveAt(i);
                    OnBlocksCountChanged?.Invoke(_blocks.Count);
                }
            }

            yield return null;
        }

        if(_blocks.Count == 0)
        {
            OnBlocksCountEnded?.Invoke();
            ActivateWinGamePanel();

            if (SceneManager.GetActiveScene().buildIndex == 9)
            {
                var text = WinGamePanel.GetComponentInChildren<TMP_Text>();
                text.fontSize = 55f;
                text.text = $"CONGRATS, YOU COMPLETE THE GAME <3";
            }
        }       
    }

    private void ActivateWinGamePanel()
    {
        OnPanelActivated?.Invoke();
        WinGamePanel.SetActive(true);
    }

    private void ActivateLoseGamePanel()
    {
        OnPanelActivated?.Invoke();
        LoseGamePanel.SetActive(true);
    }

}