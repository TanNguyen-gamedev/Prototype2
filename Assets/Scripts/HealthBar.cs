using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    [Tooltip("For Player: Use the global SO channel.")]
    [SerializeField] private HealthEventChannelSO _healthChangeChannel;
    
    [Tooltip("For Enemies: Assign the local Health component (e.g. on the parent object).")]
    [SerializeField] private Health _localHealth;

    [SerializeField] private Color _redColor = Color.red;
    [SerializeField] private Color _yellowColor = Color.yellow;
    [SerializeField] private Color _greenColor = Color.green;

    [SerializeField] private Slider _healthBar;
    [SerializeField] private Image _fillImage;


    private void OnEnable()
    {
        // Subscribe to Global SO if assigned
        if(_healthChangeChannel != null)
        {
            _healthChangeChannel.OnHeatlhChanged += OnHealthChange;
        }

        // Subscribe to Local Health Event if assigned
        if (_localHealth != null)
        {
            _localHealth.OnHealthChanged += OnHealthChange;
        }
    }

    private void OnDisable()
    {
        if(_healthChangeChannel != null)
        {
            _healthChangeChannel.OnHeatlhChanged -= OnHealthChange;
        }

        if (_localHealth != null)
        {
            _localHealth.OnHealthChanged -= OnHealthChange;
        }
    }

    private void OnHealthChange(int currentHealth, int maxHealth)
    {
        _healthBar.value = (float)currentHealth / maxHealth;
        if(_healthBar.value > 0.7f)
        {
            _fillImage.color = _greenColor;
        }
        else if(_healthBar.value <= 0.7 && _healthBar.value > 0.3f)
        {
            _fillImage.color = _yellowColor;
        }
        else
        {
            _fillImage.color = _redColor;
        }
        
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
