using System;
using System.Collections.Generic;
using STak.TakEngine;

namespace STak.TakHub.Interop.Dto
{
    [Serializable]
    public class StackMoveDto
    {
        public CellDto      StartingCell   { get; set; }
        public DirectionDto Direction      { get; set; }
        public int          StoneCount     { get; set; }
        public int[]        DropCounts     { get; set; }
        public int          LastDropCount  { get; set; }
        public StackDto     GrabbedStack   { get; set; }
        public StoneDto     FlattenedStone { get; set; }
        public bool         HasExecuted    { get; set; }
    }
}
