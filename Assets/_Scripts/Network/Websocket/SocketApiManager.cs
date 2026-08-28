using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;

public delegate void SocketMessageReceivedHandler(short messageType, byte[] messageData);

public class SocketApiManager : MonoBehaviour
{
    public static SocketApiManager Instance { get; private set; }
    
    [SerializeField] private DynamicURL socketServer;
    
    //Represent for socket connection client side
    private TcpClient _client;
    //Stream for sending and receiving data
    private NetworkStream _stream;
    //Optional thread for receiving data
    private Thread _receiveThread;
    private bool _isConnected;
    //Mechanic for safely quit _receiveThread when application disconnected
    private CancellationTokenSource _cancellationTokenSource;
    //Safe concurrency queue for storing message which received from _receiveThread before it being handled in Unity main thread
    private ConcurrentQueue<(short type, byte[] data)> _incomingMessageQueue = new ConcurrentQueue<(short, byte[])>();
    
    //Dictionary for storing method for processing message, with key is a type of message and value is a list of methods
    //which want to receive and handle that message. This is a mechanic for dispatcher, when a message was received, all
    //the methods which register for that message will be call and handle
    private Dictionary<short, List<SocketMessageReceivedHandler>> _messageHandlers =
        new Dictionary<short, List<SocketMessageReceivedHandler>>();
    //Object used as a lock for accessing _messageHandlers. _messageHandlers can be access from main thread (Unity) and
    //sub threadd (_receiveThread), _handlersLock make sure that all process will happen correctly and safely, avoid some
    //error like race condition (Dictionary's data can be change while another thread is seeking for its data) 
    private readonly object _handlersLock = new object();
    
    public bool IsConnected => _isConnected;
    
    //Events
    public event Action<string> OnSocketError;  
    
    //Services
    public SocketAuthService SocketAuthService { get; private set; }
    public SocketRoomService SocketRoomService { get; private set; }
    public SocketLobbyService SocketLobbyService { get; private set; }
    public SocketLoadMapService SocketLoadMapService { get; private set; }
    public SocketPositionService SocketPositionService { get; private set; }
    public SocketTestService SocketTestService { get; private set; }
    public SocketActionService SocketActionService { get; private set; }
    public SocketSyncAttributeService SocketSyncAttributeService { get; private set; }
    public SocketHPService SocketHpService { get; private set; }
    public SocketIncomeService SocketIncomeService { get; private set; }
    public SocketRespawnService SocketRespawnService { get; private set; }
    public SocketMinionService SocketMinionService { get; private set; }
    public SocketGameStatService SocketGameStatService { get; private set; }
    public SocketEndGameService SocketEndGameService { get; private set; }
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }

        InitializeServices();
    }

    private void InitializeServices()
    {
        SocketAuthService = GetComponent<SocketAuthService>();
        SocketRoomService = GetComponent<SocketRoomService>();
        SocketLobbyService = GetComponent<SocketLobbyService>();
        SocketLoadMapService = GetComponent<SocketLoadMapService>();
        SocketPositionService = GetComponent<SocketPositionService>();
        SocketTestService = GetComponent<SocketTestService>();
        SocketActionService = GetComponent<SocketActionService>();
        SocketSyncAttributeService = GetComponent<SocketSyncAttributeService>();
        SocketHpService = GetComponent<SocketHPService>();
        SocketRespawnService = GetComponent<SocketRespawnService>();
        SocketIncomeService = GetComponent<SocketIncomeService>();
        SocketMinionService = GetComponent<SocketMinionService>();
        SocketGameStatService = GetComponent<SocketGameStatService>();
        SocketEndGameService = GetComponent<SocketEndGameService>();
    }
    
    public async Task Connect()
    {
        if (_isConnected)
        {
            return;
        }

        _cancellationTokenSource = new CancellationTokenSource();

        try
        {
            _client = new TcpClient();
            await _client.ConnectAsync(socketServer.PrefixUrl, int.Parse(socketServer.SuffixUrl)); 

            _stream = _client.GetStream();
            _isConnected = true;
            
            _receiveThread = new Thread(() => ReceiveLoop(_cancellationTokenSource.Token));
            //Make sure _receiveThread is sub thread and will be destroyed when main thread ends
            _receiveThread.IsBackground = true;
            _receiveThread.Start();
        }
        catch (Exception e)
        {
            Debug.Log("Connect to socket error");
            OnSocketError?.Invoke($"{e.Message}");
            Disconnect();
        }
    }
    
    public void Disconnect()
    {
        if (!_isConnected)
        {
            return;
        }

        _isConnected = false;
        _cancellationTokenSource?.Cancel();

        if (_receiveThread != null && _receiveThread.IsAlive)
        {
            //Waiting for _receiveThread auto disconnect after 500ms
            if (!_receiveThread.Join(500))
            {
                //Directly abort _receivedThread (maybe cause error)
                _receiveThread.Abort();
            }
        }
        _receiveThread = null;
        
        _stream?.Close();
        _stream?.Dispose();
        _stream = null;

        _client?.Close();
        _client?.Dispose();
        _client = null;
    }
    
    private void ReceiveLoop(CancellationToken cancellationToken)
    {
        //Variable for reading 2 bytes of message type
        byte[] typeBuffer = new byte[2];
        //Variable for reading 4 bytes of data length
        byte[] lengthBuffer = new byte[4];

        while (_isConnected && !cancellationToken.IsCancellationRequested)
        {
            try
            {
                //Amount of bytes got from 1 times calling _stream.Read
                int bytesRead = _stream.Read(typeBuffer, 0, 2);
                if (bytesRead == 0)
                {
                    break;
                }
                if (bytesRead < 2)
                {
                    int remaining = 2 - bytesRead;
                    int additionalBytes = _stream.Read(typeBuffer, bytesRead, remaining);
                    if (additionalBytes < remaining)
                    {
                        break;
                    }
                }
                short messageType = IPAddress.NetworkToHostOrder(BitConverter.ToInt16(typeBuffer, 0));
                
                bytesRead = _stream.Read(lengthBuffer, 0, 4);
                if (bytesRead == 0)
                {
                    break;
                }
                if (bytesRead < 4)
                {
                    int remaining = 4 - bytesRead;
                    int additionalBytes = _stream.Read(lengthBuffer, bytesRead, remaining);
                    if (additionalBytes < remaining)
                    {
                        break;
                    }
                }
                int messageLength = IPAddress.NetworkToHostOrder(BitConverter.ToInt32(lengthBuffer, 0));

                if (messageLength < 0 || messageLength > 1024 * 1024 * 4)
                {
                    break;
                }
                
                byte[] messageData = new byte[messageLength];
                int totalBytesRead = 0;
                while (totalBytesRead < messageLength && !cancellationToken.IsCancellationRequested)
                {
                    bytesRead = _stream.Read(messageData, totalBytesRead, messageLength - totalBytesRead);
                    if (bytesRead == 0)
                    {
                        break;
                    }
                    totalBytesRead += bytesRead;
                }

                if (totalBytesRead < messageLength)
                {
                    break;
                }
                
                _incomingMessageQueue.Enqueue((messageType, messageData));
            }
            catch (ObjectDisposedException)
            {
                break;
            }
            catch (SocketException)
            {
                break;
            }
            catch (Exception)
            {
                break;
            }
        }
        
        if (_isConnected)
        {
            Debug.Log("Socket disconnected, cannot receive message");
            Disconnect();
        }
    }
    
    void Update()
    {
        //Continuously get message from dictionary and dispatch them to their service base on their type
        while (_incomingMessageQueue.TryDequeue(out var message))
        {
            DispatchMessage(message.type, message.data);
        }
    }
    
    public async Task SendMessage(short messageType, byte[] data)
    {
        if (_stream == null || !_stream.CanWrite || !_isConnected)
        {
            OnSocketError?.Invoke("Socket not connected. Cannot send binary message.");
            return;
        }

        try
        {
            using (var ms = new MemoryStream())
            using (var writer = new BinaryWriter(ms))
            {
                writer.Write(IPAddress.HostToNetworkOrder(messageType));
                writer.Write(IPAddress.HostToNetworkOrder(data.Length));
                writer.Write(data);
            
                byte[] fullMessage = ms.ToArray();
            
                await _stream.WriteAsync(fullMessage, 0, fullMessage.Length);   
            }
        }
        catch (Exception e)
        {
            Debug.Log("Send message error");
            OnSocketError?.Invoke($"Send Error: {e.Message}");
            Disconnect();
        }
    }
    
    public void RegisterMessageHandler(short messageType, SocketMessageReceivedHandler handler)
    {
        lock (_handlersLock)
        {
            if (!_messageHandlers.ContainsKey(messageType))
            {
                _messageHandlers.Add(messageType, new List<SocketMessageReceivedHandler>());
            }
            _messageHandlers[messageType].Add(handler);
        }
    }
    
    public void UnregisterMessageHandler(short messageType, SocketMessageReceivedHandler handler)
    {
        lock (_handlersLock)
        {
            if (_messageHandlers.ContainsKey(messageType))
            {
                _messageHandlers[messageType].Remove(handler);
                if (_messageHandlers[messageType].Count == 0)
                {
                    _messageHandlers.Remove(messageType);
                }
            }
        }
    }
    
    //Dispatch message to correct service which need handle these messages
    private void DispatchMessage(short messageType, byte[] messageData)
    {
        lock (_handlersLock)
        {
            if (_messageHandlers.TryGetValue(messageType, out List<SocketMessageReceivedHandler> handlers))
            {
                foreach (var handler in handlers)
                {
                    handler?.Invoke(messageType, messageData);
                }
            }
        }
    }
}
