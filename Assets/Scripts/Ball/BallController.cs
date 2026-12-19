using System;
using UnityEditor;
using UnityEngine;

public class BallController : MonoBehaviour
{
    [SerializeField] MatchConfigSO matchConfig;
    private Vector3 initialBallPosition;
    private Rigidbody2D rb;
    private float currentSpeed;
    private bool isActive = false;

    public event Action OnHitPaddle;
    public event Action OnHitWall;

    private void Awake()
    {
        initialBallPosition = transform.position;
        rb = GetComponent<Rigidbody2D>();
        currentSpeed = matchConfig.InitialSpeed;
    }

    public void ResetBallPosition()
    {
        DisableBall();
        transform.position = initialBallPosition;
    }
    public void LaunchBall()
    {
        isActive = true;
        currentSpeed = matchConfig.InitialSpeed;
        float randomAngle = UnityEngine.Random.Range(-matchConfig.MaxAngle, matchConfig.MaxAngle) * Mathf.Deg2Rad;
        int randomHorizontalDir = UnityEngine.Random.Range(0, 2) == 0 ? -1 : 1;

        float xComponent = Mathf.Cos(randomAngle) * randomHorizontalDir;
        float yComponent = Mathf.Sin(randomAngle);

        Vector2 direction = new Vector2(xComponent, yComponent).normalized;
        rb.linearVelocity = direction * currentSpeed;
    }

    public void DisableBall()
    {
        isActive = false;
        rb.linearVelocity = Vector2.zero;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!isActive) return;
        if (collision.gameObject.CompareTag("Paddle"))
        {
            HandleHitPaddle(collision);
        }
        else if (collision.gameObject.CompareTag("Wall"))
        {
            HandleHitWall(collision);
        }
    }
    private void HandleHitPaddle(Collision2D collision)
    {
        OnHitPaddle?.Invoke();
        float angle = GetHitFactor(collision) * matchConfig.MaxAngle * Mathf.Deg2Rad;
        float horizontalDir = (collision.transform.position.x > transform.position.x) ? -1 : 1;
        float x = Mathf.Cos(angle) * horizontalDir;
        float y = Mathf.Sin(angle);
        Vector2 dir = new Vector2(x,y).normalized;
        currentSpeed = Mathf.Clamp(currentSpeed + matchConfig.SpeedIncrement,matchConfig.InitialSpeed,matchConfig.MaxSpeed);
        rb.linearVelocity = dir * currentSpeed;
    }

    private void HandleHitWall(Collision2D collision)
    {
        OnHitWall?.Invoke();
        bool isBallBellowWall = transform.position.y < collision.transform.position.y;
        float xSpeed = rb.linearVelocityX;
        float ySpeed = rb.linearVelocityY;
        if(Mathf.Abs(ySpeed) > 0.15f)
        {
            ySpeed *= -1f;
        }
        else
        {
            if (isBallBellowWall)
            {
                ySpeed *= 0.25f * -1;
            }
            else
            {
                ySpeed *= 0.25f * 1;
            }
        }
        Vector2 newVector = new Vector2(xSpeed, ySpeed);
        rb.linearVelocity = newVector.normalized * currentSpeed;
    }

    private float GetHitFactor(Collision2D paddleCollision)
    {
        float factor = transform.position.y - paddleCollision.transform.position.y;
        float hit = factor / (paddleCollision.collider.bounds.size.y * 0.5f);
        return Mathf.Clamp(hit, -1, 1);
    }
}