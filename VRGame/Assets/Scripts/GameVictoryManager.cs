using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class GameVictoryManager : MonoBehaviour
{
    [SerializeField] public int victoryConditionsNum;
    [SerializeField] public int currentNum;

    [Header("UI References")]
    [SerializeField] private GameObject winScreen;

    public void IncreaseConditionNum()
    {
        currentNum++;

        if (currentNum == victoryConditionsNum)
        {
            winScreen.SetActive(true);

            //spawn win screen
            StartCoroutine(WinEvent());
        }
    }

     IEnumerator WinEvent()
    {
        yield return new WaitForSeconds(5);

        CrashGame();
    }

    private void CrashGame()
    {
        Application.Quit();
        Debug.Log("application quit");
    }
}

