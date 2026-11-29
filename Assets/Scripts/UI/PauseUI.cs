using UnityEngine;

public class PauseUI : MonoBehaviour
{
    [SerializeField] private MatchController matchController;

    private void OnEnable()
    {
        matchController.OnMatchPaused += OnGamePaused;
    }

    private void OnDisable()
    {
        matchController.OnMatchPaused -= OnGamePaused;
    }

    private void OnGamePaused()
    {
        gameObject.SetActive(!gameObject.activeSelf);
    }
}
