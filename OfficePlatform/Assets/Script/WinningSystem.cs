using UnityEngine;

public class WinningSystem : MonoBehaviour
{
    public System.Action GoalReached;


    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.tag == "Player")
        {
            GoalReached?.Invoke();
        }
    }
}
