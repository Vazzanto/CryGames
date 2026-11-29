using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] private StaminaSystem stamina;
    [SerializeField] private Behaviour playerMovement;
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private GameObject victoryPanel;

    [SerializeField] private WinningSystem winSys;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        stamina.StaminaDepleted += GameOver;
        winSys.GoalReached += Win;
    }

    private void GameOver()
    {
        gameOverPanel.SetActive(true);
    }

    private void Win()
    {
        victoryPanel.SetActive(true);
    }
}
