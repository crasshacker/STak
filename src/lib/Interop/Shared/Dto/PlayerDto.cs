using System;
using STak.TakEngine;
using STak.TakEngine.AI;

namespace STak.TakHub.Interop.Dto
{
    [Serializable]
    public class PlayerDto
    {
        public int    Id       { get; set; }
        public string Name     { get; set; }
        public bool   IsAI     { get; set; }
        public bool   WasAI    { get; set; }
        public bool   IsRemote { get; set; }
        public bool   IsPaused { get; set; }
     // [IgnoreMember] public ITakAI AI       { get; set; }
    }
}
