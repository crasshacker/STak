using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using STak.TakEngine;

namespace STak.TakHub.Interop.Dto
{
    [Serializable]
    public class StoneDto
    {
        public int       Id       { get; set; }
        public int       PlayerId { get; set; }
        public StoneType Type     { get; set; }
    }
}
