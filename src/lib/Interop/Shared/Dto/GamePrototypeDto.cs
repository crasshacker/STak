using System;
using System.Linq;
using System.Collections.Generic;
using STak.TakEngine;

namespace STak.TakHub.Interop.Dto
{
    [Serializable]
    public class GamePrototypeDto
    {
        public Guid         Id        { get; set; }
        public int          BoardSize { get; set; }
        public PlayerDto    PlayerOne { get; set; }
        public PlayerDto    PlayerTwo { get; set; }
        public GameTimerDto GameTimer { get; set; }
        public MoveDto[]    Moves     { get; set; }
    }
}
