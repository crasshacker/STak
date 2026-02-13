using System;
using STak.TakEngine;

namespace STak.TakHub.Interop.Dto
{
    [Serializable]
    public class CellDto
    {
        public int File { get; set; }
        public int Rank { get; set; }
    }
}
