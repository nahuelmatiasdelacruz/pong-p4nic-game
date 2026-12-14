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
    }

    private void OnDisable()
    {
        matchController.OnMatchEnded -= OnGameOver;
    }

    private void OnGameOver(string winner)
    {
        Debug.Log("Winner");
        gameOverUIText.SetText("Game Over - Winner: " + winner);
        gameObject.SetActive(true);
    }
}
