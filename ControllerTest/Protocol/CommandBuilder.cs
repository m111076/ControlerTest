using ControllerTest.Models;
using System;
using System.Collections.Generic;

namespace ControllerTest.Protocol
{
    public static class CommandBuilder
    {
        public static byte[] ReadVersion()
        {
            return new byte[]
            {
                0x14,
                0x6F,
                0x03,
                0x01,
                0xF4,
                0xF9
            };
        }

        public static byte[] ReadConfig()
        {
            return new byte[]
            {
                0x14,
                0x6F,
                0x03,
                0x02,
                0xB4,
                0xF8
            };
        }

        public static byte[] ReadIp()
        {
            return new byte[]
            {
                0x14,
                0x6F,
                0x03,
                0x04,
                0x34,
                0xFA
            };
        }

        public static byte[] TriggerOnce()
        {
            return new byte[]
            {
                0x14,
                0x6F,
                0x03,
                0xA1,
                0xF4,
                0x81
            };
        }

        public static byte[] SetBrightness(
            byte channel,
            ushort brightness)
        {
            List<byte> cmd =
                new List<byte>()
                {
                    0x14,
                    0x6F,
                    0x06,
                    0x21,

                    channel,

                    (byte)(brightness >> 8),
                    (byte)(brightness & 0xFF)
                };

            AppendCrc(cmd);

            return cmd.ToArray();
        }

        public static byte[] SetEnable(
            byte channel,
            bool enable)
        {
            List<byte> cmd =
                new List<byte>()
                {
                    0x14,
                    0x6F,
                    0x06,
                    0x25,

                    channel,

                    0x00,
                    (byte)(enable ? 1 : 0)
                };

            AppendCrc(cmd);

            return cmd.ToArray();
        }

        public static byte[] SetNormalMode()
        {
            // 原廠已驗證封包
            return new byte[]
            {
                0x14,
                0x6F,
                0x06,
                0x20,
                0x00,
                0x00,
                0x00,
                0xC5,
                0x9E
            };
        }

        public static byte[] SetProgramMode()
        {
            // 原廠已驗證封包
            return new byte[]
            {
                0x14,
                0x6F,
                0x06,
                0x20,
                0x00,
                0x00,
                0x01,
                0x04,
                0x5E
            };
        }

        public static byte[] WriteStep(
            ProgramStep step)
        {
            if (step == null)
                throw new ArgumentNullException(
                    nameof(step));

            List<byte> cmd =
                new List<byte>()
                {
                    0x14,
                    0x6F,
                    0x16,
                    0x36,

                    // Step Index
                    step.StepIndex,

                    // CH1
                    (byte)(step.Ch1 >> 8),
                    (byte)(step.Ch1 & 0xFF),

                    // CH2
                    (byte)(step.Ch2 >> 8),
                    (byte)(step.Ch2 & 0xFF),

                    // CH3
                    (byte)(step.Ch3 >> 8),
                    (byte)(step.Ch3 & 0xFF),

                    // CH4
                    (byte)(step.Ch4 >> 8),
                    (byte)(step.Ch4 & 0xFF),

                    // CH5
                    (byte)(step.Ch5 >> 8),
                    (byte)(step.Ch5 & 0xFF),

                    // CH6
                    (byte)(step.Ch6 >> 8),
                    (byte)(step.Ch6 & 0xFF),

                    (byte)(step.LightDuration >> 8),
                    (byte)(step.LightDuration & 0xFF),

                    // Step duration
                    (byte)(step.StepDuration >> 8),
                    (byte)(step.StepDuration & 0xFF),

                    // Enable
                    (byte)(step.Enable ? 1 : 0),

                    // Camera output
                    step.BindOutput
                };

            AppendCrc(cmd);

            return cmd.ToArray();
        }

        public static byte[] ResetDevice()
        {
            return new byte[]
            {
        0x14,
        0x6F,
        0x03,
        0x0F,
        0x75,
        0x3D
            };
        }

        private static void AppendCrc(
            List<byte> command)
        {
            ushort crc =
                Crc16.Calculate(
                    command.ToArray());

            // Modbus CRC：Low Byte First
            command.Add(
                (byte)(crc & 0xFF));

            command.Add(
                (byte)((crc >> 8) & 0xFF));
        }
    }
}