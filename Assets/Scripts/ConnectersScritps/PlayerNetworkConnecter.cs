using System;
using NetworkScripts;
using Player;
using UnityEngine;

public class PlayerNetworkConnecter : MonoBehaviour
{
    [SerializeField] private WebSocketClient  _websocket;
    [SerializeField] private PlayerMove _playerMove;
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
