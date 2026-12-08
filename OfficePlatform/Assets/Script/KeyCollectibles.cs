using UnityEngine;

public class KeyCollectibles : MonoBehaviour
{
    [SerializeField]
    private int KeyId = 1;

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent<PlayerCollectedKeys>(out PlayerCollectedKeys character))
        {
            character.AddKeys(KeyId);
            Destroy(gameObject);
        }

    }
}
