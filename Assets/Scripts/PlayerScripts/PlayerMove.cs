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

        [SerializeField] private float syncInterval = 0.1f;

        private void Start()
        {
            _speed = gameObject.GetComponent<PlayerStatus>().moveSpeed;
            StartCoroutine(SyncDirectionCoroutine());
        }

        private void Update()
        {
            if (Input.GetKey(KeyCode.W)) _direction = 0;
            else if (Input.GetKey(KeyCode.A)) _direction = 6;
            else if (Input.GetKey(KeyCode.S)) _direction = 4;
            else if (Input.GetKey(KeyCode.D)) _direction = 2;

            Move();
        }

        private IEnumerator SyncDirectionCoroutine()
        {
            while (true)
            {
                yield return new WaitForSeconds(syncInterval);

                new Networking.Get<DirectionResponses>("/get-direction?idlingTime=10")
                    .OnResponse(dr =>
                    {
                        _direction = dr.direction;
                        _isIdling = dr.isIdling;
                    })
                    .OnError(_ =>
                    {
                        _direction = 8;
                        _isIdling = false;
                    })
                    .Build();
            }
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
