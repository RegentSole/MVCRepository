using System;

public class PlayerModel
{
    public event Action<int, int> OnHealthChanged;
    public event Action OnPlayerDeath;

    private int _maxHealth;
    private int _currentHealth;

    public int CurrentHealth => _currentHealth;
    public int MaxHealth => _maxHealth;
    public bool IsAlive => _currentHealth > 0;

    public void Initialize(int maxHealth)
    {
        _maxHealth = maxHealth;
        _currentHealth = maxHealth;
        OnHealthChanged?.Invoke(_currentHealth, _maxHealth);
    }

    public void ChangeHealth(int amount)
    {
        if (!IsAlive) return;

        int previousHealth = _currentHealth;
        _currentHealth = Math.Clamp(_currentHealth + amount, 0, _maxHealth);

        if (_currentHealth != previousHealth)
        {
            OnHealthChanged?.Invoke(_currentHealth, _maxHealth);

            if (_currentHealth <= 0)
            {
                OnPlayerDeath?.Invoke();
            }
        }
    }
}