using ControllerTest.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControllerTest.Models
{
    public class ProgramStep
    {
        public byte StepIndex { get; set; }

        public ushort Ch1 { get; set; }
        public ushort Ch2 { get; set; }
        public ushort Ch3 { get; set; }
        public ushort Ch4 { get; set; }
        public ushort Ch5 { get; set; }
        public ushort Ch6 { get; set; }

        public ushort LightDuration { get; set; }

        public ushort StepDuration { get; set; }

        public bool Enable { get; set; }

        public byte BindOutput { get; set; }
    }
}
