using UnityEngine;

public class EnemyMove : MonoBehaviour
{
    public Transform[] waypoints;
    public float moveSpeed = 3f;

    private int currentIndex = 1;

    void Start()
    {
        transform.position = waypoints[0].position;
    }

    void Update()
    {
        if (currentIndex >= waypoints.Length)
        {
            Destroy(gameObject);
            return;
        }

        Transform target = waypoints[currentIndex];

        transform.position = Vector3.MoveTowards(
            transform.position,
            target.position,
            moveSpeed * Time.deltaTime
        );

        if (Vector3.Distance(transform.position, target.position) < 0.05f)
        {
            currentIndex++;
        }
    }
}