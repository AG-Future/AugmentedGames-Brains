using System;
using NetworkScripts;
using Player;
using UnityEngine;

public class SnakeNetworkConnecter : MonoBehaviour
{
    [SerializeField] private WebSocketClient  _websocket;
    [SerializeField] private SnakeMove _playerMove;
    [SerializeField] private TimeOutPannelManager _timeOutPannel;
    

    private void Start()
    {
        _websocket.onMoveDirSend += _playerMove.MoveByEnum;
        _websocket.onCheckTimeout+=_timeOutPannel.CheckTimeout;
    }

    private void OnDestroy()
    {
        _websocket.onMoveDirSend -= _playerMove.MoveByEnum;
        _websocket.onCheckTimeout-=_timeOutPannel.CheckTimeout;
    }
}
