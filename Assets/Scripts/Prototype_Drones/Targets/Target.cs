using UnityEngine;
using UnityEngine.Events;
using Sirenix.OdinInspector;
using LGD.Core;
using System;

public class Target : BaseBehaviour
{
    [FoldoutGroup("Health Settings")]
    [SerializeField] private float _maxHealth = 100f;

    [FoldoutGroup("Health Settings")]
    [SerializeField, ReadOnly] private float _currentHealth;

    [FoldoutGroup("Events")]
    [SerializeField] private UnityEvent _onDeath;
    [FoldoutGroup("Events")]
    [SerializeField] private UnityEvent _onTakeDamage;

    public event Action OnDeath;
    public event Action OnTakeDamage;

    private bool _isDead;

    private void Awake()
    {
        _currentHealth = _maxHealth;
        _isDead = false;
    }

    public void TakeDamage(float damage)
    {
        if (_isDead)
            return;

        _currentHealth -= damage;
        OnTakeDamage?.Invoke();
        _onTakeDamage?.Invoke();

        if (_currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        if (_isDead)
            return;

        OnDeath?.Invoke();

        _isDead = true;
        _currentHealth = 0;

        Debug.Log($"{gameObject.name} has died!");
        Publish(TargetEventIds.ON_TARGET_DEATH, this);
        _onDeath?.Invoke();
    }

    public bool IsDead()
    {
        return _isDead;
    }

    public float GetCurrentHealth()
    {
        return _currentHealth;
    }

    public float GetMaxHealth()
    {
        return _maxHealth;
    }

    [FoldoutGroup("Testing")]
    [Button("Take 10 Damage")]
    private void TestDamage()
    {
        TakeDamage(10f);
    }

    [FoldoutGroup("Testing")]
    [Button("Kill Instantly")]
    private void TestKill()
    {
        TakeDamage(_currentHealth);
    }
}