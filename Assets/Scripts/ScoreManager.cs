using Unity.VisualScripting;
using Unity.VisualScripting.Dependencies.Sqlite;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    
    [SerializeField] private IntEventChannelSO _scoreAddChannel;
    [SerializeField] private IntEventChannelSO _scoreUpdateChannel;

    private int _score;

    private void OnEnable()
    {
        if(_scoreAddChannel)
        {
            _scoreAddChannel.OnEventRaised += OnScoreAdd;
        }

    }

    private void OnDisable()
    {
        if(_scoreAddChannel)
        {
            _scoreAddChannel.OnEventRaised += OnScoreAdd;
        }
    }

    private void OnScoreAdd(int score)
    {
        _score += score;
        _scoreUpdateChannel?.RaiseEvent(_score);
    }


}
