using UnityEngine;
using UnityEngine.UI;


public class StaminaUI : MonoBehaviour
{

    [SerializeField] private StaminaSystem stamina;
    [SerializeField] private Image fill;
    public float FillAmount;

    private void LateUpdate()
    {
        fill.fillAmount = stamina.NormalizedStamina;
        FillAmount = fill.fillAmount;
    }
}
