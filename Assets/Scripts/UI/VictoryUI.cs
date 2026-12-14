using TMPro;
using UnityEngine;

public class VictoryUI : MonoBehaviour
{
    [SerializeField] private MatchController matchController;
    private TextMeshProUGUI gameOverUIText;
    private void Awake()
    {
        gameOverUIText = GetComponentInChildren<TextMeshProUGUI>();
    }
    private void OnEnable()
    {
        matchController.OnMatchEnded += OnGameOver;
        matchController.OnMatchStarted += OnMatchStarted;
    }

    private void OnDisable()
    {
        matchController.OnMatchEnded -= OnGameOver;
        matchController.OnMatchStarted -= OnMatchStarted;
    }

    private void OnMatchStarted()
    {
        gameObject.SetActive(false);
    }

    private void OnGameOver(string winner)
    {
        gameOverUIText.SetText("Game Over - Winner: " + winner);
        gameObject.SetActive(true);
    }
}
