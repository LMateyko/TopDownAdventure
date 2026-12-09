using System;
using UnityEngine;
using Adventure.Tools;

public class EnemyController : BaseCharacterController, IRoomObject
{
    [Header("Enemy Settings")]
    [SerializeField, PrefabEditOnly] private EnemyMovementSetting m_movementBehavior;
    [SerializeField, PrefabEditOnly] private int m_enemyContactDamage = 1;
    [SerializeField, PrefabEditOnly] private float m_enemyKnockbackForce = 5f;
    [SerializeField, PrefabEditOnly] private bool m_alwaysSpawnInRoom = false;

    public override int Damage => m_enemyContactDamage;
    public override float KnockbackForce => m_enemyKnockbackForce;
    private bool m_wasHurt = false;
    private Vector3 m_spawnLocation;

    #region IRoomObject Implementation
    public bool IsEnabled { get; private set; }
    public bool PersistantRespawn => m_alwaysSpawnInRoom;
    public Action<IRoomObject> OnDestroy { get; set; }

    public void EnableObject()
    {
        IsEnabled = true;
        m_currentHealth = m_maxHealth;
        transform.position = m_spawnLocation;
        PlayAnimation("Run", restart: true);
        m_movementBehavior?.RestartMovement();

        m_renderer.gameObject.SetActive(true);
    }

    public void DisableObject()
    {
        IsEnabled = false;
        m_renderer.gameObject.SetActive(false);
    }
    #endregion

    protected void Awake()
    {
        m_movementBehavior?.InitializeMovement();
        m_spawnLocation = transform.position;
    }

    // Update is called once per frame
    protected override void Update()
    {
        // Currently not in the active room
        if (!IsEnabled) return;

        base.Update();

        if (!IsAlive)
        {
            return;
        }

        if (IsFalling)
        {
            if (IsAnimComplete())
            {
                m_currentHealth = 0;
                KillCharacter(null, instant: true);
                DestroyCharacter();
            }

            return;
        }

        if (IsHurting)
        {
            m_wasHurt = true;
            return;
        }
        else if(m_wasHurt)
        {
            m_wasHurt = false;
            PlayAnimation("Idle");
            SetVelocity(Vector2.zero, false);
            m_movementBehavior?.RestartMovement();
        }

        if(m_movementBehavior != null)
            m_movementBehavior?.OnUpdate();
        else
            PlayAnimation("Idle");
    }

    public override bool DamageTarget(IDamageable defender)
    {
        bool validDamage = base.DamageTarget(defender);
        
        if(validDamage)
            m_movementBehavior?.OnDamageTarget(defender);

        return validDamage;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!IsAlive)
            return;

        m_movementBehavior?.OnCollision(collision);
    }

    protected override void DestroyCharacter()
    {
        if (PersistantRespawn)
            DisableObject();
        else
        {
            OnDestroy?.Invoke(this);
            base.DestroyCharacter();
        } 
    }
}
