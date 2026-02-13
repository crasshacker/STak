using System;
using STak.TakEngine;

namespace STak.TakHub.Interop.Dto
{
    [Serializable]
    public class BoardPositionDto
    {
        public double File { get; set; }
        public double Rank { get; set; }
    }
}
