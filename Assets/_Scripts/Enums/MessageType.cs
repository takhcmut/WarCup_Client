public static class MessageType
{
    //Authenticate Message
    public const short AuthRequest = 1;
    public const short AuthResponse = 2;

    //Room message
    public const short RoomMessageRequest = 3;
    public const short RoomMessageResponse = 4;

    //Lobby message
    public const short LobbyMessageResponse = 5;
    public const short LobbyEntryRequest = -1;
    public const short LobbyEntryResponse = -2;

    //Picking message
    public const short PickRequest = 6;
    public const short PickResponse = 7;

    //Ready Message
    public const short ReadyRequest = 8;
    public const short ReadyResponse = 9;

    //Load map message
    public const short LoadMapResponse = 11;

    //Player Attribute Message
    public const short SyncAttributeResponse = 13;

    //Position Message
    public const short MinionPositionRequest = 18;
    public const short PositionRequest = 19;
    public const short PositionResponse = 20;

    //Playground and gold Message
    public const short InPlayGroundResponse = 22;
    public const short PlayerGoldResponse = 23;
    public const short SpawnResourceResponse = -23;

    //Skill Message
    public const short CastSkillRequest = 24;
    public const short CastSkillResponse = 25;

    //Normal Attack Message
    public const short NormalAttackRequest = 100;
    public const short NormalAttackAnimationResponse = 104;

    public const short HealthUpdate = 105;

    public const short DieResponse = 203;
    public const short RespawnTimeResponse = 107;
    public const short PlayerRespawnResponse = 108;

    //Spawning Message
    public const short SpawnMinionRequest = 200;
    public const short SpawnMinionResponse = 201;
    public const short MinionDieResponse = 202;
    public const short MinionCoolDown = 204;

    //Position Sync Testing
    public const short SyncTestRequest = 2025;
    public const short SyncTestResponse = 2026;

    //Ping Pong
    public const short PingRequest = -3;
    public const short PongResponse = -4;

    //End Game
    public const short PlayerDefeat = 205;
    public const short PlayerWin = 206;
    public const short PlayerLose = 207;

}
