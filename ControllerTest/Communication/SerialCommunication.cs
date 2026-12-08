using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ControllerTest.Communication
{
    public class SerialCommunication
    {
        private readonly SerialPort _port;

        public SerialCommunication(string portName)
        {
            _port = new SerialPort(
                portName,
                19200,
                Parity.None,
                8,
                StopBits.One);

            _port.ReadTimeout = 3000;
            _port.WriteTimeout = 3000;
        }

        public void Open()
        {
            if (!_port.IsOpen)
                _port.Open();
        }

        public bool IsOpen => _port.IsOpen;

        public byte[] Send(
    byte[] command)
        {
            if (!_port.IsOpen)
                throw new Exception("COM Port未開啟");

            _port.DiscardInBuffer();
            _port.DiscardInBuffer();

            _port.Write(
                command,
                0,
                command.Length);

            List<byte> receiveBuffer = new List<byte>();

            DateTime start =
                DateTime.Now;

            // 等待第一個Byte進來
            while (_port.BytesToRead == 0)
            {
                if ((DateTime.Now - start)
                    .TotalMilliseconds > 1000)
                {
                    return Array.Empty<byte>();
                }

                Thread.Sleep(1);
            }

            DateTime lastReceive =
                DateTime.Now;

            while (true)
            {
                while (_port.BytesToRead > 0)
                {
                    receiveBuffer.Add(
                        (byte)_port.ReadByte());

                    lastReceive =
                        DateTime.Now;
                }

                if ((DateTime.Now - lastReceive)
                    .TotalMilliseconds > 100)
                {
                    break;
                }

                Thread.Sleep(1);
            }

            return receiveBuffer.ToArray();
        }
    }
}
