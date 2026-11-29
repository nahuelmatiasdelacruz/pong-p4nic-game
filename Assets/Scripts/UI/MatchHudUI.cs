using TMPro;
using UnityEngine;

public class MatchHudUI : MonoBehaviour
{
    [SerializeField] private MatchController matchController;
    [SerializeField] private TextMeshProUGUI playerOneText;
    [SerializeField] private TextMeshProUGUI playerTwoText;
    [SerializeField] private TextMeshProUGUI serveText;

    private void OnEnable()
    {
        matchController.OnScoreChanged += OnPointsChange;
        matchController.OnMatchStateChanged += OnMatchStateChanged;
    }
    public void OnDisable()
    {
        matchController.OnScoreChanged -= OnPointsChange;
        matchController.OnMatchStateChanged -= OnMatchStateChanged;
    }

    private void OnMatchStateChanged(MatchState state)
    {
        switch (state)
        {
            case MatchState.Serving:
                ShowServeText();
                break;
            case MatchState.Playing:
                HideServeText();
                break;
            case MatchState.Paused:
                HideServeText();
                break;
            default:
                break;
        }
    }

    private void OnPointsChange(int p1, int p2)
    {
        playerOneText.SetText(p1.ToString());
        playerTwoText.SetText(p2.ToString());
    }

    private void HideServeText()
    {
        serveText.enabled = false;
    }

    private void ShowServeText()
    {
        serveText.enabled = true;
    }
}
