using UnityEngine;
using TMPro;
using NUnit.Framework.Constraints;
using System;

public class HUD : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _scoreText;
    [SerializeField] private TextMeshProUGUI _healthText;

    [SerializeField] private HealthEventChannelSO _onHealthChange;
    [SerializeField] private IntEventChannelSO _onScoreUpdate;
 


    private void OnEnable()
    {
        if(_onHealthChange)
        {
            _onHealthChange.OnHeatlhChanged += OnHeathChange;
        }

        if(_onScoreUpdate)
        {
            _onScoreUpdate.OnEventRaised += OnScoreUpdate;
        }
    }

    private void OnDisable()
    {
        if(_onHealthChange)
        {
            _onHealthChange.OnHeatlhChanged -= OnHeathChange;
        }

        if(_onScoreUpdate)
        {
            _onScoreUpdate.OnEventRaised -= OnScoreUpdate;
        }
    }

    private void OnHeathChange(int currentHealth, int maxHealth)
    {
        _healthText.text = $"Health: {currentHealth}/{maxHealth}";
    }

    private void OnScoreUpdate(int score)
    {
        _scoreText.text = $"Score: {score}";
    }

}
