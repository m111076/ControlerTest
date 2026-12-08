using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControllerTest.Protocol
{
    public static class ModbusCrc16
    {
        public static ushort Compute(byte[] data)
        {
            if (data == null)
                throw new ArgumentNullException(nameof(data));

            return Compute(data, 0, data.Length);
        }

        public static ushort Compute(
            byte[] data,
            int offset,
            int count)
        {
            if (data == null)
                throw new ArgumentNullException(nameof(data));

            if (offset < 0 ||
                count < 0 ||
                offset + count > data.Length)
            {
                throw new ArgumentOutOfRangeException();
            }

            ushort crc = 0xFFFF;

            for (int i = offset; i < offset + count; i++)
            {
                crc ^= data[i];

                for (int bit = 0; bit < 8; bit++)
                {
                    if ((crc & 0x0001) != 0)
                    {
                        crc = (ushort)(
                            (crc >> 1) ^ 0xA001);
                    }
                    else
                    {
                        crc >>= 1;
                    }
                }
            }

            return crc;
        }

        public static byte[] GetBytes(byte[] data)
        {
            ushort crc = Compute(data);

            // Modbus CRC：Low Byte 在前
            return new byte[]
            {
                (byte)(crc & 0x00FF),
                (byte)((crc >> 8) & 0x00FF)
            };
        }
    }
}
