using UnityEngine;
using UnityEngine.Events;

public class Trigger_Behavior : MonoBehaviour
{
    [Header("TRIGGER ENTER")]
    [SerializeField]private UnityEvent m_events;
    private void OnTriggerEnter(Collider other)
    {
        m_events.Invoke();
    }
}
