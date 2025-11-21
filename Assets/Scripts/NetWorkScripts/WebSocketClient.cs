using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using NativeWebSocket;
using System.Threading.Tasks;
using csScripts;
using Newtonsoft.Json;

namespace NetworkScripts
{
    public class WebSocketClient : MonoBehaviour
    {
        public event Action<Direction.Position> onMoveDirSend;
        public event Action onCheckTimeout;
        private WebSocket _websocket;
        private const string ServerUrl = "ws://localhost:8080/ws";

        public bool IsConnected { get; private set; }
        public bool IsConnecting { get; private set; }


        private async void Start()
        {
           await Connect();
        }

        public async void ConnectOn()
        {
            try
            {
                if (_websocket == null)
                    await Connect();
            }
            catch (Exception e)
            {
                Debug.LogError($"[WebSocket] ConnectOn Error: {e.Message}");
            }
        }

        private async void OnApplicationPause(bool pauseStatus)
        {
            try
            {
                if (pauseStatus)
                    await DisconnectAsync();
                else
                    ConnectOn();
            }
            catch (Exception e)
            {
                Debug.LogError($"[WebSocket] Pause Error: {e.Message}");
            }
        }

        public async Task Connect(string authToken = "")
        {
            if (IsConnected || IsConnecting) return;

            IsConnecting = true;

            var dictionary = new Dictionary<string, string>();
            if (!string.IsNullOrEmpty(authToken))
                dictionary.Add("Authorization", $"Bearer {authToken}");

            _websocket = new WebSocket(ServerUrl, dictionary);

            _websocket.OnOpen += () =>
            {
                Debug.Log("[WebSocket] Connected");
                IsConnected = true;
                IsConnecting = false;
            };

            _websocket.OnError += e =>
            {
                Debug.LogError($"[WebSocket] Error: {e}");
                IsConnected = false;
                IsConnecting = false;
            };

            _websocket.OnClose += _ =>
            {
                Debug.Log("[WebSocket] Closed");
                IsConnected = false;
                IsConnecting = false;
            };

            _websocket.OnMessage += bytes =>
            {
                string message = Encoding.UTF8.GetString(bytes);
                HandleMessage(message);
            };

            try
            {
                await _websocket.Connect();
            }
            catch (Exception e)
            {
                Debug.LogError($"[WebSocket] Connect Failed: {e.Message}");
                _websocket = null;
                IsConnecting = false;
            }
        }

        private async Task DisconnectAsync()
        {
            if (_websocket != null)
            {
                try
                {
                    await _websocket.Close();
                    _websocket = null;
                    IsConnected = false;
                    IsConnecting = false;
                    Debug.Log("[WebSocket] Disconnected safely");
                }
                catch (Exception e)
                {
                    Debug.LogError($"[WebSocket] Disconnect Error: {e.Message}");
                }
            }
        }

        private void Update()
        {
#if !UNITY_WEBGL || UNITY_EDITOR
            _websocket?.DispatchMessageQueue();
#endif
        }

        private void HandleMessage(string message)
        {
            try
            {
                var direction = JsonConvert.DeserializeObject<Direction>(message);
                if (direction != null)
                {
//                    Debug.Log("[WebSocket] Received: " + message);
                    onMoveDirSend?.Invoke(direction.position);
                    onCheckTimeout?.Invoke();
                    
                }
                else
                {
                    Debug.LogWarning("[WebSocket] Invalid data received");
                }
            }
            catch (Exception e)
            {
                Debug.LogError($"[WebSocket] JSON Parse Error: {e.Message}");
            }
        }

        public async Task Message(string message)
        {
            if (_websocket != null && _websocket.State == WebSocketState.Open)
            {
                await _websocket.SendText(message);
            }
            else
            {
                Debug.LogWarning("[WebSocket] Tried to send message but socket is not open");
            }
        }

        private async void OnDestroy()
        {
            await DisconnectAsync();
        }
    }
}
