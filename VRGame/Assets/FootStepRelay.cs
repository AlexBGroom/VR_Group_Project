using UnityEngine;

public class FootStepRelay : MonoBehaviour
{
    private EnemyBase enemyBase;

    void Awake()
    {
        enemyBase = GetComponentInParent<EnemyBase>();
    }

    public void Footstep()
    {
        if(enemyBase != null)
        {
            enemyBase.Footstep();
        }
    }
}
