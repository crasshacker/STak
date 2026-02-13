using System;
using STak.TakEngine;

namespace STak.TakHub.Interop.Dto
{
    [Serializable]
    public class StoneMoveDto
    {
        public CellDto  TargetCell  { get; set; }
        public StoneDto Stone       { get; set; }
        public bool     HasExecuted { get; set; }
    }
}
