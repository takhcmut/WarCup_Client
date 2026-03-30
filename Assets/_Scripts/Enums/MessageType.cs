public static class MessageType
{
    //Authenticate Mesage
    public const short AuthRequest = 1;
    public const short AuthResponse = 2;
    
    //Room message
    public const short RoomMessageRequest = 3;
    public const short RoomMessageResponse = 4;
    
    //Loby message
    public const short LobbyMessageResponse = 5;
    
    //Picking message
    public const short PickRequest = 6;
    public const short PickResponse = 7;
    
    //Ready Message
    public const short ReadyRequest = 8;
    public const short ReadyResponse = 9;
}
