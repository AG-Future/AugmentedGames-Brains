using System;
using csScripts;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;

public class SnakeMove : MonoBehaviour
{
    [SerializeField] private Rigidbody2D rb;
    [FormerlySerializedAs("_speed")] [SerializeField] private float speed;

    private int _direction = 8;
    private float _targetRotation;
    private bool _isMoving;

    private void Update()
    {
        HandleInput();
        Rotate();
    }

    private void FixedUpdate()
    {
        if (_isMoving)
            rb.linearVelocity = transform.up * speed;
        else
            rb.linearVelocity = Vector2.zero;
    }

    private void HandleInput()
    {
        if (Input.GetKey(KeyCode.W))
        {
            SetDirection(0);
        }
        else if (Input.GetKey(KeyCode.D))
        {
            SetDirection(2);
        }
        else if (Input.GetKey(KeyCode.S))
        {
            SetDirection(4);
        }
        else if (Input.GetKey(KeyCode.A))
        {
            SetDirection(6);
        }
    }

    public void MoveByEnum(Direction.Position position)
    {
        SetDirection((int)position);
    }

    private void SetDirection(int dir)
    {
        if (_direction == dir) return;

        _direction = dir;
        _isMoving = true;

        switch (_direction)
        {
            case 0:
                _targetRotation = 0;
                break;
            case 2:
                _targetRotation = 270;
                break;
            case 4:
                _targetRotation = 180;
                break;
            case 6:
                _targetRotation = 90;
                break;
            case 8:
                _isMoving = false;
                break;
        }
    }

    private void Rotate()
    {
        float currentZ = transform.rotation.eulerAngles.z;
        float newZ = Mathf.LerpAngle(currentZ, _targetRotation, Time.deltaTime *speed);
        transform.rotation = Quaternion.Euler(0, 0, newZ);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Wall")) SceneManager.LoadScene("AGSnake");
    }
}