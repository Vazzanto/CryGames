using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class PlayerCollectedKeys : MonoBehaviour
{

    private List<int> HeldKeys = new List<int>();
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        HeldKeys.Add(0);
    }

    public void AddKeys(int keyId)
    {
        HeldKeys.Add(keyId);
    }

    public void ClearKeys()
    {
        HeldKeys.Clear();
        HeldKeys.Add(0);
    }

    public List<int> GetHeldKeys()
    {
        return HeldKeys;
    }
}
