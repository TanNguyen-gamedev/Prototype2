using UnityEngine;
using UnityEngine.Events;

public class Health : MonoBehaviour
{
    [SerializeField] private int _maxHealth;
    [SerializeField] private HealthEventChannelSO _healthChangeChannel;
    [SerializeField] private IntEventChannelSO _takeDamageChannel;
    [SerializeField] private IntEventChannelSO _scoreAddChannel;
    [SerializeField] private int _scorePerTarget = 0;
    private int _currentHealth;

    // Local event for this specific instance's health changes
    public event UnityAction<int, int> OnHealthChanged;

    private void OnEnable()
    {
        if(_takeDamageChannel)
        {
            _takeDamageChannel.OnEventRaised += TakeDamageSO;
        }
    }

    private void OnDisable()
    {
        if(_takeDamageChannel)
        {
            _takeDamageChannel.OnEventRaised -= TakeDamageSO;
        }
    }

    private void Awake()
    {
        _currentHealth = _maxHealth;
    }

    private void Start()
    {
        // Broadcast initial health via both SO and local event
        _healthChangeChannel?.RaiseEvent(_currentHealth, _maxHealth);
        OnHealthChanged?.Invoke(_currentHealth, _maxHealth);
    }

    // Called via ScriptableObject channel (Global)
    private void TakeDamageSO(int amount)
    {
        TakeDamage(amount);
    }

    // Called locally (e.g., from a collision or projectile script)
    public void TakeDamage(int amount)
    {
        _currentHealth = Mathf.Clamp(_currentHealth - amount, 0, _maxHealth);
        
        // Broadcast via global SO (if assigned - usually for player)
        _healthChangeChannel?.RaiseEvent(_currentHealth, _maxHealth);
        
        // Broadcast via local event (for local floating UI)
        OnHealthChanged?.Invoke(_currentHealth, _maxHealth);

        if(_currentHealth <= 0)
        {
            OnDeath();
        }
    }

    private void OnDeath()
    {
        if(gameObject.tag != "Player")
        {
            _scoreAddChannel?.RaiseEvent(_scorePerTarget);
        }
        Destroy(gameObject);
    }
}
