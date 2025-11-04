using System;
using UnityEngine;

public class SnakeBody : MonoBehaviour
{
    [SerializeField] private GameObject parent;
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private float moveSpeed;
    [SerializeField] private float maxDistance;

    private void FixedUpdate()
    {
        if (Vector3.Distance(transform.position, parent.transform.position) > maxDistance)
        {
            rb.linearVelocity = gameObject.transform.right * moveSpeed;
        }
        else
        {
            rb.linearVelocity = Vector2.zero;
        }
    }

    private void Update()
    {
        gameObject.transform.rotation = Quaternion.Euler(0,0,Mathf.Lerp(gameObject.transform.rotation.z, parent.transform.rotation.z,3*Time.deltaTime));
    }
}
