using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] private StaminaSystem stamina;
    [SerializeField] private Behaviour playerMovement;
    [SerializeField] private GameObject gameOverPanel;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        stamina.StaminaDepleted += GameOver;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void GameOver()
    {
        gameOverPanel.SetActive(true);
    }
}
