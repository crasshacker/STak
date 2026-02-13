using System;
using STak.TakEngine;

namespace STak.TakHub.Interop.Dto
{
    [Serializable]
    public class GameTimerDto
    {
        public static readonly GameTimerDto Unlimited = new GameTimerDto();

        public double   GameLimit   { get; set; }
        public double   Increment   { get; set; }
        public double[] Remaining   { get; set; }
        public double[] TimeLimits  { get; set; }
        public bool     StartOnMove { get; set; }
    }
}
