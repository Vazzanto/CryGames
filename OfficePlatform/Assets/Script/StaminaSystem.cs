using UnityEngine;

public class StaminaSystem : MonoBehaviour
{
    public float Stamina;
    private float _maxStamina = 100;
    public float DrainPerSecond = 1;
    public float NormalizedStamina =>
    _maxStamina > 0f ? Mathf.Clamp01(Stamina / _maxStamina) : 0f;

    public System.Action StaminaDepleted;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Stamina = _maxStamina;
    }

    // Update is called once per frame
    void Update()
    {
        Stamina = Mathf.Max(0f, Stamina - DrainPerSecond * Time.deltaTime);

        if (Stamina <= 0f)
        {
            StaminaDepleted?.Invoke();
        }
    }


    public void Recover(float recoverValue)
    {
        Stamina = Mathf.Min(_maxStamina, Stamina + recoverValue);
    }
}
