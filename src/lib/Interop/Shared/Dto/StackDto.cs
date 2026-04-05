using System;
using System.Linq;
using System.Collections.Generic;
using STak.TakEngine;

namespace STak.TakHub.Interop.Dto
{
    [Serializable]
    public class StackDto
    {
        public CellDto    Cell   { get; set; }
        public StoneDto[] Stones { get; set; }
    }
}
