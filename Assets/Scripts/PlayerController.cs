using UnityEngine;

public class PlayerController
{
    private PlayerModel _model;
    private PlayerView _view;
    private InputHandler _inputHandler;

    private float _moveSpeed = 5f;
    private Vector2 _movementInput;

    public PlayerController(PlayerModel model, PlayerView view, InputHandler inputHandler)
    {
        _model = model;
        _view = view;
        _inputHandler = inputHandler;

        Initialize();
    }

    private void Initialize()
    {
        // Подписка на события модели
        _model.OnHealthChanged += OnHealthChanged;
        _model.OnPlayerDeath += OnPlayerDeath;

        // Подписка на события ввода
        if (_inputHandler != null)
        {
            _inputHandler.OnMovementInput += OnMovementInput;
        }

        // Инициализация здоровья
        _model.Initialize(100);
    }

    private void OnHealthChanged(int currentHealth, int maxHealth)
    {
        _view.UpdateHealthDisplay(currentHealth, maxHealth);
        Debug.Log($"Health changed: {currentHealth}/{maxHealth}");
    }

    private void OnPlayerDeath()
    {
        _view.OnPlayerDeath();
        Debug.Log("PlayerController: Player died");
    }

    private void OnMovementInput(Vector2 input)
    {
        _movementInput = input;
    }

    public void Update()
    {
        HandleMovement();
    }

    private void HandleMovement()
    {
        if (!_model.IsAlive) return;

        Vector2 velocity = _movementInput * _moveSpeed;
        _view.Move(velocity);
    }

    public void TakeDamage(int damage)
    {
        _model.ChangeHealth(-damage);
    }

    public void Heal(int amount)
    {
        _model.ChangeHealth(amount);
    }

    public void Dispose()
    {
        if (_model != null)
        {
            _model.OnHealthChanged -= OnHealthChanged;
            _model.OnPlayerDeath -= OnPlayerDeath;
        }

        if (_inputHandler != null)
        {
            _inputHandler.OnMovementInput -= OnMovementInput;
        }
    }
}