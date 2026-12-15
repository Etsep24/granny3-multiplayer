using System;
using System.Collections.Generic;

namespace Granny3.Multiplayer
{
    public enum MultiplayerConnectionState
    {
        Disconnected,
        Initializing,
        Authenticating,
        Ready,
        CreatingLobby,
        JoiningLobby,
        InLobby,
        StartingGame,
        InGame,
        Error
    }

    [Serializable]
    public class LobbyPlayerInfo
    {
        public string PlayerId;
        public string DisplayName;
        public bool IsHost;
        public bool IsReady;
    }

    [Serializable]
    public class LobbySummaryInfo
    {
        public string LobbyId;
        public string LobbyName;
        public string LobbyCode;
        public int CurrentPlayers;
        public int MaxPlayers;
        public bool IsPrivate;
    }
}
