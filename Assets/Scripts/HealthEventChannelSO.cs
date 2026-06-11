using UnityEngine;
using UnityEngine.Events;

[CreateAssetMenu(fileName = "HealthChangeChannel", menuName = "Events/HealthEventChannel")]
public class HealthEventChannelSO : ScriptableObject
{
    public UnityAction<int,int> OnHeatlhChanged;

    public void RaiseEvent(int value1, int value2)
    {
        OnHeatlhChanged?.Invoke(value1, value2);
    }
    
}
