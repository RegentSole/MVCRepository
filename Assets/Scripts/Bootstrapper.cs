using UnityEngine;

public class Bootstrapper : MonoBehaviour
{
    [SerializeField] private GameObject _playerPrefab;
    [SerializeField] private Transform _spawnPoint;
    [SerializeField] private Camera _mainCamera;

    private PlayerModel _playerModel;
    private PlayerView _playerView;
    private PlayerController _playerController;
    private InputHandler _inputHandler;

    private void Awake()
    {
        Initialize();
    }

    private void Initialize()
    {
        // Создаем InputHandler
        _inputHandler = gameObject.AddComponent<InputHandler>();

        // Создаем модель
        _playerModel = new PlayerModel();

        // Инстанцируем игрока из префаба
        if (_playerPrefab != null && _spawnPoint != null)
        {
            GameObject playerObj = Instantiate(_playerPrefab, _spawnPoint.position, Quaternion.identity);
            _playerView = playerObj.GetComponent<PlayerView>();

            if (_playerView == null)
            {
                Debug.LogError("PlayerView component not found on player prefab!");
                return;
            }
        }
        else
        {
            Debug.LogError("Player prefab or spawn point not set in Bootstrapper!");
            return;
        }

        // Создаем контроллер
        _playerController = new PlayerController(_playerModel, _playerView, _inputHandler);

        // Настраиваем камеру для следования за игроком
        if (_mainCamera != null)
        {
            CameraFollow cameraFollow = _mainCamera.gameObject.AddComponent<CameraFollow>();
            cameraFollow.Initialize(_playerView.ViewTransform);
        }
    }

    private void Update()
    {
        _playerController?.Update();

        // Тестовые клавиши для урона/лечения
        if (Input.GetKeyDown(KeyCode.Space))
        {
            _playerController?.TakeDamage(10);
        }

        if (Input.GetKeyDown(KeyCode.H))
        {
            _playerController?.Heal(5);
        }
    }

    public void ApplyDamageToPlayer(int damage)
    {
        _playerController?.TakeDamage(damage);
    }

    private void OnDestroy()
    {
        _playerController?.Dispose();
    }
}