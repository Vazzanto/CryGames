using UnityEngine;

public class StaminaRecoverItem : MonoBehaviour
{
    public float RecoverAmount = 30;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.TryGetComponent<StaminaSystem>(out StaminaSystem character))
        {
            character.Recover(RecoverAmount);
            Destroy(gameObject);
        }
        
    }
}
