using UnityEngine;
using System.Collections.Generic;

public class DoorTrigger : MonoBehaviour
{
    private Animator animator;
    private bool isOpen;
    [SerializeField]
    public int RequiredKeyId = 0;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animator = this.GetComponent<Animator>();
        isOpen = false;
    }

    // Update is called once per frame
    public void OpenDoor(List<int> heldKeys)
    {
        if (heldKeys.Contains(RequiredKeyId))
        {
            if (isOpen)
            {
                return;
            }

            isOpen = true;
            animator.SetTrigger("BadgerActivated");
        }
    }
}
