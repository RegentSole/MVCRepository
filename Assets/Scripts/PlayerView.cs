using UnityEngine;
using TMPro;

public class PlayerView : MonoBehaviour
{
    [SerializeField] private SpriteRenderer _spriteRenderer;
    [SerializeField] private TMP_Text _healthText;
    [SerializeField] private Sprite[] _healthSprites;
    [SerializeField] private Color _fullHealthColor = Color.white;
    [SerializeField] private Color _lowHealthColor = Color.red;

    private Transform _transform;
    private Rigidbody2D _rb;

    public Transform ViewTransform => _transform;
    public Rigidbody2D Rigidbody => _rb;

    private void Awake()
    {
        _transform = transform;
        _rb = GetComponent<Rigidbody2D>();
    }

    public void UpdateHealthDisplay(int currentHealth, int maxHealth)
    {
        if (_healthText != null)
        {
            _healthText.text = $"HP: {currentHealth}/{maxHealth}";
        }

        UpdateSpriteBasedOnHealth(currentHealth, maxHealth);
    }

    private void UpdateSpriteBasedOnHealth(int currentHealth, int maxHealth)
    {
        if (_spriteRenderer == null) return;

        float healthPercentage = (float)currentHealth / maxHealth;

        // Изменение цвета
        _spriteRenderer.color = Color.Lerp(_lowHealthColor, _fullHealthColor, healthPercentage);

        // Изменение спрайта (если есть варианты)
        if (_healthSprites != null && _healthSprites.Length > 0)
        {
            int spriteIndex = Mathf.Clamp(
                Mathf.FloorToInt((1 - healthPercentage) * (_healthSprites.Length - 1)),
                0,
                _healthSprites.Length - 1
            );
            _spriteRenderer.sprite = _healthSprites[spriteIndex];
        }
    }

    public void OnPlayerDeath()
    {
        if (_spriteRenderer != null)
        {
            _spriteRenderer.color = Color.gray;
            _spriteRenderer.enabled = false;
        }

        if (_rb != null)
        {
            _rb.simulated = false;
        }

        Debug.Log("Player died!");
    }

    public void Move(Vector2 velocity)
    {
        if (_rb != null)
        {
            _rb.velocity = velocity;
        }
    }

    public void SetPosition(Vector2 position)
    {
        if (_transform != null)
        {
            _transform.position = position;
        }
    }
}