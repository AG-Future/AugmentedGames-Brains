using System.Collections;
using csScripts;
using UnityEngine;

namespace Player
{
    public class PlayerMove : MonoBehaviour
    {
        [SerializeField] private Rigidbody2D rb;
        private int _direction = 8;
        private string _dir;
        private bool _isIdling;
        private float _speed;

        private void Start()
        {
            _speed = gameObject.GetComponent<PlayerStatus>().moveSpeed;
            //StartCoroutine(SyncDirectionCoroutine());
        }

        private void Update()
        {
            if (Input.GetKey(KeyCode.W))
            {
                _direction = 0;
                Move();
            }
            else if (Input.GetKey(KeyCode.A))
            {
                _direction = 6;
                Move();
            }
            else if (Input.GetKey(KeyCode.S))
            {
                _direction = 4;
                Move();
            }
            else if (Input.GetKey(KeyCode.D))
            {
                _direction = 2;
                Move();
            }
        }

        public void MoveByEnum(Direction.Position position)
        {
            _direction = (int)position;
            Move();
        }
        public void Move()
        {
            switch (_direction)
            {
                case 0:
                    _dir = "up";
                    rb.linearVelocity = new Vector2(0f, _speed);
                    break;
                case 2:
                    _dir = "right";
                    rb.linearVelocity = new Vector2(_speed, 0f);
                    break;
                case 4:
                    _dir = "down";
                    rb.linearVelocity = new Vector2(0f, -_speed);
                    break;
                case 6:
                    _dir = "left";
                    rb.linearVelocity = new Vector2(-_speed, 0f);
                    break;
                case 8:
                    _dir = "stay";
                    rb.linearVelocity = Vector2.zero;
                    break;
            }
        }
    }
}
