using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] private int _damage = 20;
    [SerializeField] private float _collisionCooldown = 1f;

    private float _lastCollisionTime;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (Time.time - _lastCollisionTime < _collisionCooldown) return;

        PlayerView playerView = collision.gameObject.GetComponent<PlayerView>();
        if (playerView != null)
        {
            // Получаем контроллер через Bootstrapper или другой способ
            // В реальном проекте лучше использовать Service Locator или Dependency Injection
            Bootstrapper bootstrapper = FindObjectOfType<Bootstrapper>();
            if (bootstrapper != null)
            {
                // Здесь нужно получить доступ к контроллеру
                // Для простоты сделаем публичный метод в Bootstrapper
                bootstrapper.ApplyDamageToPlayer(_damage);
            }

            _lastCollisionTime = Time.time;
        }
    }
}