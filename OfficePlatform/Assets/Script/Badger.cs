using UnityEngine;

public class Badger : MonoBehaviour
{
    [SerializeField] private DoorTrigger door;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            var heldKeys = other.GetComponent<PlayerCollectedKeys>().GetHeldKeys(); 
            door.OpenDoor(heldKeys);
        }
    }
}
