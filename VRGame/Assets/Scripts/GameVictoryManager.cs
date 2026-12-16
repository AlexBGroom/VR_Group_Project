using UnityEngine;

public class GameVictoryManager : MonoBehaviour
{
    [SerializeField] public int victoryConditionsNum;
    [SerializeField] public int currentNum;

    public void IncreaseConditionNum()
    {
        currentNum++;

        if (currentNum == victoryConditionsNum)
        {
            //spawn win screen
        }
    }
}
