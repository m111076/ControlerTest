using ControllerTest.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControllerTest.Models
{
    public class DeviceConfig
    {
        public DeviceWorkMode WorkMode { get; set; }

        public ProgramConfig Program { get; set; } = new ProgramConfig();
    }
}
