using UnityEngine;

public class StaminaRecoverItem : MonoBehaviour
{
    public float RecoverAmount = 30;

    private void OnTriggerEnter(Collider other)
    {
a        if(other.TryGetComponent<StaminaSystem>(out StaminaSystem character))
        {
            character.Recover(RecoverAmount);
            Destroy(gameObject);
        }
        
    }
}
