
using UnityEngine;

public class SimpleEnemy : MonoBehaviour
{
    public float speed = 1f;
    public float distance = 1f;
    private Vector3 startingPosition;
    public Vector3 rightPosition;
    public Vector3 leftPosition;
    public Vector3 currentPosition;
    public float currentDistance;

    private bool movingRight = true;

    void Start()
    {
        currentPosition = transform.position;
        startingPosition = transform.position;
        rightPosition = startingPosition + Vector3.right * distance;
        leftPosition = startingPosition + Vector3.left * distance;
    }

    void Update()
    {
        if (movingRight)
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                rightPosition,
                speed * Time.deltaTime
            );

            if (transform.position.x >= rightPosition.x)
            {
                movingRight = false;
                Flip();
            }
        }
        else
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                leftPosition,
                speed * Time.deltaTime
            );

            if (transform.position.x <= leftPosition.x)
            {
                movingRight = true;
                Flip();
            }
        }

        currentPosition = transform.position;
        currentDistance = Vector2.Distance(
            transform.position,
            startingPosition
        );
    }

    void Flip()
    {
        Vector3 scale = transform.localScale;
        scale.x *= -1;
        transform.localScale = scale;
    }
}
