using UnityEngine;

public class SnakeBody : MonoBehaviour,IPoolingObject
{
    [SerializeField] private GameObject parent;
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float maxDistance = 1f;
    [SerializeField] private float rotationSmooth = 10f;

    private void FixedUpdate()
    {
        Vector2 direction = (parent.transform.position - transform.position);
        float distance = direction.magnitude;

        if (distance > 0.01f)
        {
            Vector2 targetPosition = (Vector2)parent.transform.position - direction.normalized * maxDistance;
            Vector2 newPos = Vector2.Lerp(transform.position, targetPosition, moveSpeed * Time.fixedDeltaTime);
            rb.MovePosition(newPos);
        }

        RotateTowards(direction);
    }

    private void RotateTowards(Vector2 dir)
    {
        if (dir.sqrMagnitude < 0.001f) return;

        float targetAngle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        float currentAngle = transform.eulerAngles.z;
        float smoothedAngle = Mathf.LerpAngle(currentAngle, targetAngle, rotationSmooth * Time.fixedDeltaTime);

        transform.rotation = Quaternion.Euler(0, 0, smoothedAngle);
    }

    public void SetParent(GameObject _parent)
    {
        parent = _parent;
    }

    public void OnBirth()
    {
        
    }

    public void OnDeathInit()
    {
        
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Wall") || other.CompareTag("Player")) tag = "Wall";
    }
}