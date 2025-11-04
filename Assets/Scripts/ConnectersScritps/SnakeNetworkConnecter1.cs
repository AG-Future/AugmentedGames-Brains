using System;
using NetworkScripts;
using Player;
using UnityEngine;

public class SnakeNetworkConnecter : MonoBehaviour
{
    [SerializeField] private WebSocketClient  _websocket;
    [SerializeField] private SnakeMove _playerMove;

    private void Start()
    {
        _websocket.onMoveDirSend += _playerMove.MoveByEnum;
    }

    private void OnDestroy()
    {
        _websocket.onMoveDirSend -= _playerMove.MoveByEnum;
    }
}
