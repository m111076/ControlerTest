using ControllerTest.Communication;
using ControllerTest.Models;
using ControllerTest.Protocol;
using System;
using System.Text;

namespace ControllerTest.Controllers
{
    public class Bsv4820Controller
    {
        private readonly SerialCommunication _com;

        public Bsv4820Controller(
            string portName)
        {
            _com =
                new SerialCommunication(
                    portName);

            _com.Open();
        }

        public byte[] ReadVersion()
        {
            return _com.Send(
                CommandBuilder.ReadVersion());
        }

        public byte[] ReadConfig()
        {
            return _com.Send(
                CommandBuilder.ReadConfig());
        }

        public byte[] ReadIp()
        {
            return _com.Send(
                CommandBuilder.ReadIp());
        }

        public byte[] TriggerOnce()
        {
            return _com.Send(
                CommandBuilder.TriggerOnce());
        }

        public byte[] SetBrightness(
            byte channel,
            ushort brightness)
        {
            return _com.Send(
                CommandBuilder.SetBrightness(
                    channel,
                    brightness));
        }

        public byte[] SetEnable(
            byte channel,
            bool enable)
        {
            return _com.Send(
                CommandBuilder.SetEnable(
                    channel,
                    enable));
        }

        public byte[] SetNormalMode()
        {
            return _com.Send(
                CommandBuilder.SetNormalMode());
        }

        public byte[] SetProgramMode()
        {
            return _com.Send(
                CommandBuilder.SetProgramMode());
        }

        public byte[] WriteStep(
            ProgramStep step)
        {
            return _com.Send(
                CommandBuilder.WriteStep(step));
        }

        // 保留這個是為了目前 Form1 Debug 使用
        public byte[] BuildWriteStepPacket(
            ProgramStep step)
        {
            return CommandBuilder.WriteStep(step);
        }

        public byte[] ResetDevice()
        {
            return _com.Send(
                CommandBuilder.ResetDevice());
        }

        public int GetOpenStep()
        {
            byte[] result =
                ReadConfig();

            string text =
                Encoding.ASCII.GetString(result);

            const string key =
                "opendstep=";

            int start =
                text.IndexOf(
                    key,
                    StringComparison.OrdinalIgnoreCase);

            if (start < 0)
                throw new Exception(
                    "ReadConfig 回傳資料找不到 opendstep。");

            start += key.Length;

            int end =
                text.IndexOf(
                    ';',
                    start);

            if (end < 0)
                throw new Exception(
                    "opendstep 格式錯誤。");

            string value =
                text.Substring(
                    start,
                    end - start)
                .Trim();

            if (!int.TryParse(
                value,
                out int openStep))
            {
                throw new Exception(
                    $"opendstep 無法解析：{value}");
            }

            return openStep;
        }
    }
}
