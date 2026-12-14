using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class MatchController : MonoBehaviour
{
    [SerializeField] MatchConfigSO matchConfig;
    [SerializeField] BallController ballController;
    [SerializeField] GoalZone leftGoalZone;
    [SerializeField] GoalZone rightGoalZone;
    private Input_System_Actions inputSystem;
    private MatchRules matchRules;
    private MatchState matchState = MatchState.MainMenu;
    public MatchState MatchState => matchState;
    public event Action OnMatchStarted;
    public event Action<MatchState> OnMatchStateChanged;
    public event Action OnMatchPaused;
    public event Action<string> OnMatchEnded;
    public event Action OnGoalScored;
    public event Action<int, int> OnScoreChanged;

    private void Awake()
    {
        inputSystem = new Input_System_Actions();
        leftGoalZone.OnGoal += OnGoal;
        rightGoalZone.OnGoal += OnGoal;
        matchRules = new MatchRules();
    }

    private void OnEnable()
    {
        inputSystem.UI.Pause.performed += OnPausePressed;
        inputSystem.UI.Enable();
    }

    private void OnDisable()
    {
        inputSystem.UI.Disable();
    }

    private void Start()
    {
        StartCoroutine(StartGame());
    }

    private void OnPausePressed(InputAction.CallbackContext ctx)
    {
        if(matchState == MatchState.GameOver) return;
        OnMatchPaused?.Invoke();
        if(matchState == MatchState.Playing)
        {
            matchState = MatchState.Paused;
            Time.timeScale = 0f;
        }else if(matchState == MatchState.Paused)
        {
            matchState = MatchState.Playing;
            Time.timeScale = 1f;
        }
    }

    private void OnGoal(bool isPlayerOne)
    {
        OnGoalScored?.Invoke();
        matchRules.AddPlayerGoal(isPlayerOne);
        OnScoreChanged?.Invoke(matchRules.PlayerOneGoals,matchRules.PlayerTwoGoals);
        if(matchRules.Winner != null)
        {
            Debug.Log("We have a winner? " + matchRules.Winner);
            matchState = MatchState.GameOver;
            OnMatchEnded?.Invoke(matchRules.Winner);
            ballController.ResetBallPosition();
        }
        else
        {
            StartCoroutine(ContinueAfterGoal());
        }
    }

    private IEnumerator StartGame()
    {
        matchState = MatchState.Serving;
        OnMatchStateChanged?.Invoke(matchState);
        yield return new WaitForSeconds(3f);
        matchState = MatchState.Playing;
        OnMatchStateChanged?.Invoke(matchState);
        ballController.LaunchBall();
    }

    private IEnumerator ContinueAfterGoal()
    {
        Debug.Log("Continuing after goal");
        matchState = MatchState.Serving;
        OnMatchStateChanged?.Invoke(matchState);
        ballController.DisableBall();
        ballController.ResetBallPosition();
        yield return new WaitForSeconds(2f);
        matchState = MatchState.Playing;
        OnMatchStateChanged?.Invoke(matchState);
        ballController.LaunchBall();
    }

    private void ResetGame()
    {
        matchRules.ResetMatch();
        ballController.ResetBallPosition();
        StartCoroutine(StartGame());
    }
}
