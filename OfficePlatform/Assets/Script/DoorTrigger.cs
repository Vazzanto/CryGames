using UnityEngine;

public class DoorTrigger : MonoBehaviour
{
    private Animator animator;
    private bool isOpen;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animator = this.GetComponent<Animator>();
        isOpen = false;
    }

    // Update is called once per frame
    public void OpenDoor()
    {
        if (isOpen)
        {
            return;
        }

        isOpen = true;
        animator.SetTrigger("BadgerActivated");
    }
}
