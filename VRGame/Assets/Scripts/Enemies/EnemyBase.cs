using UnityEngine;

public class EnemyBase : MonoBehaviour, IDamageable
{
    [Header("Components")]
    AudioSource audioSource;
    ParticleSystem footstepFx;

    [Header("Setting")]
    public AudioClip[] footstepSounds;
    [SerializeField] private AudioClip deathSound;
    [SerializeField] private AudioClip hurtSound;

    public bool visualize = false;

    [Header("State")]
    [SerializeField] Animator enemyAnimator;
    [SerializeField] ParticleSystem takeDamageEffect;

    [Header("Core Stats")]
    [SerializeField] protected float maxHealth = 100f;
    protected float currentHealth;

    [Header("Movement & combat stats")]
    [SerializeField] protected float moveSpeed = 2.0f;
    [SerializeField] protected float attackDamage = 10f;
    [SerializeField] protected float attackCooldown = 1.5f;
    [SerializeField] protected float deathDestroyDelay = 3.0f;

    [Header("Armour & resistance")]
    [Range(0f, 1f)]
    [SerializeField] protected float damageTakenMultiplier = 1.0f; // 1.0 will be the normal, and 0.5 will be 50% in armour reduction 

    bool isDead = false;
    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        footstepFx = GetComponent<ParticleSystem>();
    }

    public void Footstep()
    {
        if (isDead || footstepSounds == null || footstepSounds.Length == 0) return;

        if (audioSource != null)
        {
            int random = Random.Range(0, footstepSounds.Length);
            AudioClip clip = footstepSounds[random];

            if (clip != null)
            {
                audioSource.pitch = Random.Range(0.92f, 1.08f);
                audioSource.PlayOneShot(clip);
            }
        }

        if (visualize && footstepFx != null)
        {
            footstepFx.Emit(1);
        }
    }

    protected virtual void Start()
    {
        currentHealth = maxHealth;
    }

    //this method will handle the incoming damage from a weapon
    public virtual void TakeDamage(float damage, WeaponBase.WeaponTypes damageType)
    {
        if (isDead) return;
        //Apply any armor or damage resistance if any
        float finalDamage = damage * damageTakenMultiplier;
        currentHealth -= finalDamage;

        if (takeDamageEffect != null)
        {
            takeDamageEffect.Play();
        }

        Debug.Log($"{gameObject.name} took {finalDamage} damage. Remaining Health:{currentHealth}");

        if (currentHealth <= 0)
        {
            Death();
        }
        else if (audioSource != null && hurtSound != null)
        {
            audioSource.pitch = Random.Range(0.95f, 1.05f);
            audioSource.PlayOneShot(hurtSound);
        }
    }
    
    protected virtual void Death()
    {
        if (isDead) return;
        isDead = true;

        if (audioSource != null && deathSound !=null)
        {
            audioSource.pitch = 1f;
            audioSource.PlayOneShot(deathSound);
        }

        if(enemyAnimator != null)
        {
            enemyAnimator.SetTrigger("Death");
        }

        foreach (Collider col in GetComponentsInChildren<Collider>())
        {
            col.enabled = false;
        }

        Destroy(gameObject, deathDestroyDelay); 
    }

    //Called when the enemy is aware of the player
    void EnemyAgro()
    {
        if (isDead || enemyAnimator == null) return;
        enemyAnimator.SetTrigger("Moving");
    }

    void Attack()
    {
        if (isDead || enemyAnimator == null) return;
        enemyAnimator.SetTrigger("Attack");
    }
}
