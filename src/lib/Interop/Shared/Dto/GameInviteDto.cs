using System;
using System.Collections.Generic;
using NodaTime;
using STak.TakEngine;

namespace STak.TakHub.Interop.Dto
{
    [Serializable]
    public class GameInviteDto
    {
        public Guid           Id           { get; set; }
        public string         Inviter      { get; set; }
        public string         ConnectionId { get; set; }
        public int[]          PlayerNumber { get; set; }
        public int[]          BoardSize    { get; set; }
        public string[]       Opponent     { get; set; }
        public bool           IsInviterAI  { get; set; }
        public bool           WillPlayAI   { get; set; }
        public HubGameTypeDto GameType     { get; set; }
        public long           CreateTime   { get; set; }
        // The System.Text.Json serializer doesn't support ValueTuples,
        // so we extract the individual values from these two tuples.
        public int            TimeLimitMin { get; set; }
        public int            TimeLimitMax { get; set; }
        public int            IncrementMin { get; set; }
        public int            IncrementMax { get; set; }
    }
}
