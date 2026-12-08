using System;

namespace ControllerTest.Models
{
    [Serializable]
    public class StepProfile
    {
        public string ProfileName { get; set; }
        public string ComPort { get; set; }
        public bool AutoWriteAfterConnect { get; set; }
        public int StepCount { get; set; }
        public ushort StepDuration { get; set; }
        public ushort LightDuration { get; set; }
        public ushort Ch1 { get; set; }
        public ushort Ch2 { get; set; }
        public ushort Ch3 { get; set; }
        public ushort Ch4 { get; set; }
        public ushort Ch5 { get; set; }
        public ushort Ch6 { get; set; }
        public byte BindOutput { get; set; }
        public DateTime SavedAt { get; set; }
    }
}
