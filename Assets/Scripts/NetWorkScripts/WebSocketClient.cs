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
        private static WebSocket _websocket;
        private const string ServerUrl = "ws://localhost:8080/ws";

        public bool IsConnected { get; private set; }
        public bool IsConnecting { get; private set; }

        public async void ConnectOn()
        {
            try
            {
                if (_websocket == null) await Connect();
            }
            catch (Exception e)
            {
                Debug.LogError(e);
            }
        }

        private async void OnApplicationPause(bool pauseStatus)
        {
            try
            {
                if (pauseStatus) await DisconnectAsync();
                else ConnectOn();
            }
            catch (Exception e)
            {
                Debug.LogError(e);
            }
        }

        public async Task Connect(string authToken = "")
        {
            if (IsConnected || IsConnecting) return;

            IsConnecting = true;

            var dictionary = new Dictionary<string, string>();
            if (!authToken.Equals("")) dictionary.Add("Authorization", $"Bearer {authToken}");

            _websocket = new WebSocket(ServerUrl, dictionary);

            _websocket.OnOpen += () =>
            {
                Debug.Log("Connection open");
                IsConnected = true;
                IsConnecting = false;
            };

            _websocket.OnError += e =>
            {
                Debug.LogError($"Error: {e}");
                IsConnected = false;
                IsConnecting = false;
            };

            _websocket.OnClose += _ =>
            {
                Debug.Log("Connection closed");
                IsConnected = false;
                IsConnecting = false;
            };

            _websocket.OnMessage += bytes =>
            {
                var message = Encoding.UTF8.GetString(bytes);
                HandleMessage(message);
            };

            await _websocket.Connect();
        }

        private async Task DisconnectAsync()
        {
            if (_websocket != null)
            {
                await _websocket.Close();
                _websocket = null;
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
            //Debug.Log($"Received message: {message}");
            try
            {
                var direction = JsonConvert.DeserializeObject<Direction>(message);
                if (direction != null)
                {
                    onMoveDirSend?.Invoke(direction.position);
                    //Debug.Log(direction.position);
                    //Debug.Log(direction.idlingTimeout);
                }
                else
                {
                    Debug.LogWarning("Failed to parse direction data");
                }
            }
            catch (Exception e)
            {
                Debug.LogError($"JSON Parse Error: {e.Message}");
            }
        }

        public async Task Message(string message)
        {
            Debug.Log($"Send: {message}");
            if (_websocket.State == WebSocketState.Open)
            {
                await _websocket.SendText(message);
            }
        }
    }
}
