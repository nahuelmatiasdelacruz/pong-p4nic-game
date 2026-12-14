using UnityEngine;

public class PauseUI : MonoBehaviour
{
    [SerializeField] private MatchController matchController;
    [SerializeField] private GameObject pauseContainer;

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
        pauseContainer.SetActive(!pauseContainer.activeSelf);
    }
}
