using ControllerTest.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControllerTest.Models
{
    public class ProgramConfig
    {
        public ProgrammableMode Mode { get; set; }

        public int TimeMultiplier { get; set; }

        public int UserSet { get; set; }

        public List<ProgramStep> Steps { get; set; } = new List<ProgramStep>();
    }
}
