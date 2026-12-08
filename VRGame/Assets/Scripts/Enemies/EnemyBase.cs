using UnityEngine;

public class EnemyBase : MonoBehaviour, IDamageable
{
    [SerializeField] Animator enemyAnimator;
    [SerializeField] ParticleSystem takeDamageEffect;

    [Header("Core Stats")]
    [SerializeField] protected float maxHealth = 100f;
    protected float currentHealth;

    [Header("Movement & combat stats")]
    [SerializeField] protected float moveSpeed = 2.0f;
    [SerializeField] protected float attackDamage = 10f;
    [SerializeField] protected float attackCooldown = 1.5f;

    [Header("Armour & resistance")]
    [Range(0f, 1f)]
    [SerializeField] protected float damageTakenMultiplier = 1.0f; // 1.0 will be the normal, and 0.5 will be 50% in armour reduction 

    protected virtual void Start()
    {
        currentHealth = maxHealth;
    }

    //this method will handle the incoming damage from a weapon
    public virtual void TakeDamage(float damage, WeaponBase.WeaponTypes damageType)
    {
        //Apply any armor or damage resistance if any
        float finalDamage = damage * damageTakenMultiplier;
        currentHealth -= finalDamage;

        takeDamageEffect.Play();

        Debug.Log($"{gameObject.name} took {finalDamage} damage. Remaining Health:{currentHealth}");

        if (currentHealth <= 0)
        {
            Death();
        }
    }
    
    protected virtual void Death()
    {
        enemyAnimator.SetTrigger("Death");
        Destroy(gameObject); 
    }

    //Called when the enemy is aware of the player
    void EnemyAgro()
    {
        enemyAnimator.SetTrigger("Moving");
    }

    void Attack()
    {
        enemyAnimator.SetTrigger("Attack");
    }
}
