using ControllerTest.Controllers;
using ControllerTest.Models;
using ControllerTest.Services;
using System;
using System.ComponentModel;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace ControllerTest.Controls
{
    public partial class Bsv4820Control : UserControl
    {
        private Bsv4820Controller _controller;

        private const string WriteStepSuccessAck =
            "14 6F 04 36 00 5F 76";

        private const string TriggerSuccessAck =
            "14 6F 04 A1 00 31 46";

        private const string ResetSuccessAck =
            "14 6F 04 0F 00 4D 26";

        [Browsable(false)]
        public bool IsConnected => _controller != null;

        [Browsable(false)]
        public string SelectedComPort =>
            cmb_ComPort.SelectedItem as string ??
            cmb_ComPort.Text;

        [Browsable(false)]
        public Bsv4820Controller Controller => _controller;

        public event EventHandler Connected;
        public event EventHandler ConnectionFailed;

        public void RefreshPorts()
        {
            RefreshComPorts();
        }

        public void ConnectSelectedPort()
        {
            string portName = GetSelectedComPort();
            ConnectToPort(portName);
        }

        public Bsv4820Control()
        {
            InitializeComponent();

            try
            {
                RefreshComPorts();
                RefreshProfileList();
                LoadStartupProfileAndConnect();
            }
            catch (Exception ex)
            {
                textBox1.Text =
                    "設定檔初始化失敗。\r\n\r\n" +
                    ex;
            }
        }

        // ============================================================
        // Connect
        // ============================================================

        private void button1_Click(
            object sender,
            EventArgs e)
        {
            try
            {
                string portName = GetSelectedComPort();
                ConnectToPort(portName);

                textBox1.Text =
                    $"Connected : {portName}";
            }
            catch (Exception ex)
            {
                _controller = null;
                ConnectionFailed?.Invoke(this, EventArgs.Empty);

                textBox1.Text =
                    "連線失敗，請重新選擇 COM Port。\r\n\r\n" +
                    ex;
            }
        }

        private void btn_RefreshCom_Click(
            object sender,
            EventArgs e)
        {
            try
            {
                RefreshComPorts();

                textBox1.Text =
                    cmb_ComPort.Items.Count > 0
                        ? "COM Port 清單已更新。"
                        : "目前沒有偵測到 COM Port。";
            }
            catch (Exception ex)
            {
                textBox1.Text =
                    "掃描 COM Port 失敗。\r\n\r\n" +
                    ex;
            }
        }

        // ============================================================
        // Read Version
        // ============================================================

        private void button2_Click(
            object sender,
            EventArgs e)
        {
            try
            {
                EnsureConnected();

                byte[] result =
                    _controller.ReadVersion();

                StringBuilder sb =
                    new StringBuilder();

                sb.AppendLine("HEX:");
                sb.AppendLine(
                    ByteArrayToHex(result));

                sb.AppendLine();

                sb.AppendLine("ASCII:");
                sb.AppendLine(
                    Encoding.ASCII.GetString(result));

                textBox1.Text =
                    sb.ToString();
            }
            catch (Exception ex)
            {
                textBox1.Text =
                    ex.ToString();
            }
        }

        // ============================================================
        // Read Config
        // ============================================================

        private void button3_Click(
            object sender,
            EventArgs e)
        {
            try
            {
                EnsureConnected();

                byte[] result =
                    _controller.ReadConfig();

                StringBuilder sb =
                    new StringBuilder();

                sb.AppendLine(
                    $"Length = {result.Length}");

                sb.AppendLine();

                sb.AppendLine("HEX:");
                sb.AppendLine(
                    ByteArrayToHex(result));

                sb.AppendLine();

                sb.AppendLine("ASCII:");
                sb.AppendLine(
                    Encoding.ASCII.GetString(result));

                textBox1.Text =
                    sb.ToString();
            }
            catch (Exception ex)
            {
                textBox1.Text =
                    ex.ToString();
            }
        }

        // ============================================================
        // Read IP
        // ============================================================

        private void button4_Click(
            object sender,
            EventArgs e)
        {
            try
            {
                EnsureConnected();

                byte[] result =
                    _controller.ReadIp();

                StringBuilder sb =
                    new StringBuilder();

                sb.AppendLine("HEX:");
                sb.AppendLine(
                    ByteArrayToHex(result));

                sb.AppendLine();

                sb.AppendLine("ASCII:");
                sb.AppendLine(
                    Encoding.ASCII.GetString(result));

                textBox1.Text =
                    sb.ToString();
            }
            catch (Exception ex)
            {
                textBox1.Text =
                    ex.ToString();
            }
        }

        // ============================================================
        // Set Normal Mode
        // ============================================================

        private void btn_SetNormalMode_Click(
            object sender,
            EventArgs e)
        {
            try
            {
                EnsureConnected();

                byte[] result =
                    _controller.SetNormalMode();

                textBox1.Text =
                    "Set Normal Mode\r\n\r\n" +
                    "Reply:\r\n" +
                    ByteArrayToHex(result);
            }
            catch (Exception ex)
            {
                textBox1.Text =
                    ex.ToString();
            }
        }

        // ============================================================
        // Set Program Mode
        // ============================================================

        private void btn_SetProgranMode_Click(
            object sender,
            EventArgs e)
        {
            try
            {
                EnsureConnected();

                byte[] result =
                    _controller.SetProgramMode();

                textBox1.Text =
                    "Set Program Mode\r\n\r\n" +
                    "Reply:\r\n" +
                    ByteArrayToHex(result);
            }
            catch (Exception ex)
            {
                textBox1.Text =
                    ex.ToString();
            }
        }

        // ============================================================
        // Write Multiple Steps
        // ============================================================

        private void btn_Set10Steps_Click(
            object sender,
            EventArgs e)
        {
            try
            {
                textBox1.Text =
                    WriteCurrentUiSettingsToController();
            }
            catch (Exception ex)
            {
                textBox1.Text =
                    ex.ToString();
            }
        }

        private string WriteCurrentUiSettingsToController()
        {
            EnsureConnected();

            int newStepCount =
                (int)nud_Steps.Value;

            if (newStepCount < 1 ||
                newStepCount > 256)
            {
                throw new InvalidOperationException(
                    "Step 數量必須介於 1～256。");
            }

            if (cmb_BindOutput.SelectedIndex < 0 ||
                cmb_BindOutput.SelectedIndex > 3)
            {
                throw new InvalidOperationException(
                    "請選擇 Bind Output。");
            }

            ushort ch1 = (ushort)nud_CH1.Value;
            ushort ch2 = (ushort)nud_CH2.Value;
            ushort ch3 = (ushort)nud_CH3.Value;
            ushort ch4 = (ushort)nud_CH4.Value;
            ushort ch5 = (ushort)nud_CH5.Value;
            ushort ch6 = (ushort)nud_CH6.Value;
            ushort lightDuration =
                (ushort)nud_LightDuration.Value;
            ushort stepDuration =
                (ushort)nud_StepDuration.Value;
            byte bindOutput =
                (byte)cmb_BindOutput.SelectedIndex;

            int currentOpenStep =
                _controller.GetOpenStep();

            if (currentOpenStep < 0)
                currentOpenStep = 0;

            if (currentOpenStep > 256)
                currentOpenStep = 256;

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("=== Write Program Steps ===");
            sb.AppendLine();
            sb.AppendLine($"目前 opendstep = {currentOpenStep}");
            sb.AppendLine($"新的 Step 數量 = {newStepCount}");
            sb.AppendLine();
            sb.AppendLine(
                $"CH1～CH6 = {ch1}, {ch2}, {ch3}, " +
                $"{ch4}, {ch5}, {ch6}");
            sb.AppendLine($"LightDuration = {lightDuration}");
            sb.AppendLine($"StepDuration = {stepDuration}");
            sb.AppendLine($"BindOutput = {bindOutput}");
            sb.AppendLine();

            int enabledSuccessCount = 0;
            int disabledSuccessCount = 0;

            for (int i = 0; i < newStepCount; i++)
            {
                ProgramStep step = new ProgramStep
                {
                    StepIndex = (byte)i,
                    Ch1 = ch1,
                    Ch2 = ch2,
                    Ch3 = ch3,
                    Ch4 = ch4,
                    Ch5 = ch5,
                    Ch6 = ch6,
                    LightDuration = lightDuration,
                    StepDuration = stepDuration,
                    Enable = true,
                    BindOutput = bindOutput
                };

                byte[] reply =
                    _controller.WriteStep(step);
                string replyHex =
                    ByteArrayToHexOrNoReply(reply);
                bool success =
                    IsWriteStepSuccess(replyHex);

                sb.AppendLine(
                    $"Step {i} ENABLE : " +
                    $"{(success ? "SUCCESS" : "FAILED")}");

                if (!success)
                {
                    throw new InvalidOperationException(
                        $"Step {i} 寫入失敗。\r\n" +
                        $"Reply: {replyHex}");
                }

                enabledSuccessCount++;
                Thread.Sleep(50);
            }

            if (newStepCount < currentOpenStep)
            {
                sb.AppendLine();
                sb.AppendLine(
                    $"Disable Step {newStepCount} ～ " +
                    $"{currentOpenStep - 1}");
                sb.AppendLine();

                for (int i = newStepCount;
                     i < currentOpenStep;
                     i++)
                {
                    ProgramStep disabledStep =
                        CreateDisabledStep((byte)i);
                    byte[] reply =
                        _controller.WriteStep(disabledStep);
                    string replyHex =
                        ByteArrayToHexOrNoReply(reply);
                    bool success =
                        IsWriteStepSuccess(replyHex);

                    sb.AppendLine(
                        $"Step {i} DISABLE : " +
                        $"{(success ? "SUCCESS" : "FAILED")}");

                    if (!success)
                    {
                        throw new InvalidOperationException(
                            $"Step {i} Disable 失敗。\r\n" +
                            $"Reply: {replyHex}");
                    }

                    disabledSuccessCount++;
                    Thread.Sleep(50);
                }
            }
            else
            {
                sb.AppendLine();
                sb.AppendLine(
                    "新 Step 數量未減少，不需要停用後方舊 Step。");
            }

            sb.AppendLine();
            sb.AppendLine("====================");
            sb.AppendLine(
                $"有效 Step 寫入成功：" +
                $"{enabledSuccessCount} / {newStepCount}");
            sb.AppendLine(
                $"舊 Step 停用成功：{disabledSuccessCount}");
            sb.AppendLine();
            sb.AppendLine("設定完成。");

            return sb.ToString();
        }

        // ============================================================
        // Software Trigger
        // ============================================================

        private void btn_TriggerOnce_Click(
            object sender,
            EventArgs e)
        {
            try
            {
                EnsureConnected();

                byte[] reply =
                    _controller.TriggerOnce();

                string replyHex =
                    ByteArrayToHexOrNoReply(
                        reply);

                bool success =
                    string.Equals(
                        replyHex,
                        TriggerSuccessAck,
                        StringComparison.OrdinalIgnoreCase);

                StringBuilder sb =
                    new StringBuilder();

                sb.AppendLine("Software Trigger");
                sb.AppendLine();

                sb.AppendLine("REPLY:");
                sb.AppendLine(replyHex);
                sb.AppendLine();

                sb.AppendLine(
                    success
                        ? "Trigger SUCCESS"
                        : "Trigger FAILED");

                textBox1.Text =
                    sb.ToString();
            }
            catch (Exception ex)
            {
                textBox1.Text =
                    ex.ToString();
            }
        }

        // ============================================================
        // Reset Device
        // ============================================================

        private void btn_Reset_Click(
            object sender,
            EventArgs e)
        {
            try
            {
                EnsureConnected();

                byte[] reply =
                    _controller.ResetDevice();

                string replyHex =
                    ByteArrayToHexOrNoReply(
                        reply);

                bool success =
                    string.Equals(
                        replyHex,
                        ResetSuccessAck,
                        StringComparison.OrdinalIgnoreCase);

                textBox1.Text =
                    "Reset Device\r\n\r\n" +
                    $"Reply:\r\n{replyHex}\r\n\r\n" +
                    $"Result: " +
                    $"{(success ? "SUCCESS" : "FAILED")}";
            }
            catch (Exception ex)
            {
                textBox1.Text =
                    ex.ToString();
            }
        }

        // ============================================================
        // Profile: Save
        // ============================================================

        private void btn_SaveProfile_Click(
            object sender,
            EventArgs e)
        {
            try
            {
                string profileName =
                    cmb_Profiles.Text.Trim();

                if (string.IsNullOrWhiteSpace(
                    profileName))
                {
                    textBox1.Text =
                        "請輸入設定檔名稱。";

                    return;
                }

                StepProfile profile =
                    GetProfileFromUi(
                        profileName);

                ProfileService.Save(
                    profile);

                RefreshProfileList();

                cmb_Profiles.Text =
                    profile.ProfileName;

                textBox1.Text =
                    "設定檔儲存成功。\r\n\r\n" +
                    $"Name: {profile.ProfileName}\r\n" +
                    $"COM Port: {profile.ComPort}\r\n" +
                    $"Auto Write: {profile.AutoWriteAfterConnect}\r\n" +
                    $"StepCount: {profile.StepCount}\r\n" +
                    $"StepDuration: {profile.StepDuration}\r\n" +
                    $"LightDuration: {profile.LightDuration}\r\n" +
                    $"CH1～CH6: " +
                    $"{profile.Ch1}, {profile.Ch2}, " +
                    $"{profile.Ch3}, {profile.Ch4}, " +
                    $"{profile.Ch5}, {profile.Ch6}\r\n" +
                    $"BindOutput: {profile.BindOutput}\r\n\r\n" +
                    $"Folder:\r\n" +
                    ProfileService.ProfileDirectory;
            }
            catch (Exception ex)
            {
                textBox1.Text =
                    ex.ToString();
            }
        }

        // ============================================================
        // Profile: Load
        // ============================================================

        private void btn_LoadProfile_Click(
            object sender,
            EventArgs e)
        {
            try
            {
                string profileName =
                    cmb_Profiles.Text.Trim();

                if (string.IsNullOrWhiteSpace(
                    profileName))
                {
                    textBox1.Text =
                        "請選擇設定檔。";

                    return;
                }

                StepProfile profile =
                    ProfileService.Load(
                        profileName);

                ApplyProfileToUi(
                    profile);

                textBox1.Text =
                    "設定檔載入成功。\r\n\r\n" +
                    $"Name: {profile.ProfileName}\r\n" +
                    $"COM Port: {profile.ComPort}\r\n" +
                    $"Auto Write: {profile.AutoWriteAfterConnect}\r\n" +
                    $"StepCount: {profile.StepCount}\r\n" +
                    $"StepDuration: {profile.StepDuration}\r\n" +
                    $"LightDuration: {profile.LightDuration}\r\n" +
                    $"CH1～CH6: " +
                    $"{profile.Ch1}, {profile.Ch2}, " +
                    $"{profile.Ch3}, {profile.Ch4}, " +
                    $"{profile.Ch5}, {profile.Ch6}\r\n" +
                    $"BindOutput: {profile.BindOutput}\r\n" +
                    $"SavedAt: {profile.SavedAt:yyyy-MM-dd HH:mm:ss}";
            }
            catch (Exception ex)
            {
                textBox1.Text =
                    ex.ToString();
            }
        }

        // ============================================================
        // Profile: Delete
        // ============================================================

        private void btn_DeleteProfile_Click(
            object sender,
            EventArgs e)
        {
            try
            {
                string profileName =
                    cmb_Profiles.Text.Trim();

                if (string.IsNullOrWhiteSpace(
                    profileName))
                {
                    textBox1.Text =
                        "請選擇要刪除的設定檔。";

                    return;
                }

                DialogResult result =
                    MessageBox.Show(
                        $"確定刪除設定檔「{profileName}」？",
                        "刪除設定檔",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning);

                if (result != DialogResult.Yes)
                {
                    return;
                }

                ProfileService.Delete(
                    profileName);

                cmb_Profiles.Text =
                    string.Empty;

                RefreshProfileList();

                textBox1.Text =
                    $"設定檔已刪除：{profileName}";
            }
            catch (Exception ex)
            {
                textBox1.Text =
                    ex.ToString();
            }
        }

        // ============================================================
        // Profile: Set Startup
        // ============================================================

        private void btn_SetStartupProfile_Click(
            object sender,
            EventArgs e)
        {
            try
            {
                string profileName =
                    cmb_Profiles.Text.Trim();

                if (string.IsNullOrWhiteSpace(
                    profileName))
                {
                    textBox1.Text =
                        "請先選擇已儲存的設定檔。";

                    return;
                }

                ProfileService.SetStartupProfile(
                    profileName);

                UpdateStartupProfileLabel();

                textBox1.Text =
                    "啟動設定檔設定成功。\r\n\r\n" +
                    $"程式下次啟動時將載入：{profileName}\r\n\r\n" +
                    "是否自動寫入設備，將依設定檔中的選項執行。";
            }
            catch (Exception ex)
            {
                textBox1.Text =
                    ex.ToString();
            }
        }

        // ============================================================
        // Profile: Clear Startup
        // ============================================================

        private void btn_ClearStartupProfile_Click(
            object sender,
            EventArgs e)
        {
            try
            {
                ProfileService.ClearStartupProfile();

                UpdateStartupProfileLabel();

                textBox1.Text =
                    "已取消啟動設定檔。\r\n\r\n" +
                    "程式下次啟動時將使用 UI 預設值。";
            }
            catch (Exception ex)
            {
                textBox1.Text =
                    ex.ToString();
            }
        }

        // ============================================================
        // Profile Helpers
        // ============================================================

        private StepProfile GetProfileFromUi(
            string profileName)
        {
            if (string.IsNullOrWhiteSpace(
                profileName))
            {
                throw new InvalidOperationException(
                    "設定檔名稱不可空白。");
            }

            if (cmb_BindOutput.SelectedIndex < 0 ||
                cmb_BindOutput.SelectedIndex > 3)
            {
                throw new InvalidOperationException(
                    "請選擇 Bind Output。");
            }

            return new StepProfile
            {
                ProfileName =
                    profileName.Trim(),

                ComPort =
                    cmb_ComPort.SelectedItem as string ??
                    cmb_ComPort.Text.Trim(),

                AutoWriteAfterConnect =
                    chk_AutoWriteAfterConnect.Checked,

                StepCount =
                    (int)nud_Steps.Value,

                StepDuration =
                    (ushort)nud_StepDuration.Value,

                LightDuration =
                    (ushort)nud_LightDuration.Value,

                Ch1 =
                    (ushort)nud_CH1.Value,

                Ch2 =
                    (ushort)nud_CH2.Value,

                Ch3 =
                    (ushort)nud_CH3.Value,

                Ch4 =
                    (ushort)nud_CH4.Value,

                Ch5 =
                    (ushort)nud_CH5.Value,

                Ch6 =
                    (ushort)nud_CH6.Value,

                BindOutput =
                    (byte)cmb_BindOutput.SelectedIndex
            };
        }

        private void ApplyProfileToUi(
            StepProfile profile)
        {
            if (profile == null)
            {
                throw new ArgumentNullException(
                    nameof(profile));
            }

            SelectComPort(profile.ComPort);

            chk_AutoWriteAfterConnect.Checked =
                profile.AutoWriteAfterConnect;

            nud_Steps.Value =
                ClampDecimal(
                    profile.StepCount,
                    nud_Steps.Minimum,
                    nud_Steps.Maximum);

            nud_StepDuration.Value =
                ClampDecimal(
                    profile.StepDuration,
                    nud_StepDuration.Minimum,
                    nud_StepDuration.Maximum);

            nud_LightDuration.Value =
                ClampDecimal(
                    profile.LightDuration,
                    nud_LightDuration.Minimum,
                    nud_LightDuration.Maximum);

            nud_CH1.Value =
                ClampDecimal(
                    profile.Ch1,
                    nud_CH1.Minimum,
                    nud_CH1.Maximum);

            nud_CH2.Value =
                ClampDecimal(
                    profile.Ch2,
                    nud_CH2.Minimum,
                    nud_CH2.Maximum);

            nud_CH3.Value =
                ClampDecimal(
                    profile.Ch3,
                    nud_CH3.Minimum,
                    nud_CH3.Maximum);

            nud_CH4.Value =
                ClampDecimal(
                    profile.Ch4,
                    nud_CH4.Minimum,
                    nud_CH4.Maximum);

            nud_CH5.Value =
                ClampDecimal(
                    profile.Ch5,
                    nud_CH5.Minimum,
                    nud_CH5.Maximum);

            nud_CH6.Value =
                ClampDecimal(
                    profile.Ch6,
                    nud_CH6.Minimum,
                    nud_CH6.Maximum);

            if (profile.BindOutput <= 3)
            {
                cmb_BindOutput.SelectedIndex =
                    profile.BindOutput;
            }
            else
            {
                cmb_BindOutput.SelectedIndex = 0;
            }

            cmb_Profiles.Text =
                profile.ProfileName ?? string.Empty;
        }

        private void RefreshProfileList()
        {
            string currentText =
                cmb_Profiles.Text;

            cmb_Profiles.BeginUpdate();

            try
            {
                cmb_Profiles.Items.Clear();

                foreach (string profileName in
                    ProfileService.GetProfileNames())
                {
                    cmb_Profiles.Items.Add(
                        profileName);
                }
            }
            finally
            {
                cmb_Profiles.EndUpdate();
            }

            if (!string.IsNullOrWhiteSpace(
                currentText))
            {
                cmb_Profiles.Text =
                    currentText;
            }

            UpdateStartupProfileLabel();
        }

        private void LoadStartupProfileAndConnect()
        {
            StepProfile profile =
                ProfileService.LoadStartupProfile();

            if (profile == null)
            {
                UpdateStartupProfileLabel();
                return;
            }

            ApplyProfileToUi(profile);
            UpdateStartupProfileLabel();

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("已自動載入啟動設定檔。");
            sb.AppendLine();
            sb.AppendLine($"Name: {profile.ProfileName}");
            sb.AppendLine($"COM Port: {profile.ComPort}");
            sb.AppendLine(
                $"Auto Write: {profile.AutoWriteAfterConnect}");
            sb.AppendLine($"StepCount: {profile.StepCount}");
            sb.AppendLine($"StepDuration: {profile.StepDuration}");
            sb.AppendLine($"LightDuration: {profile.LightDuration}");
            sb.AppendLine(
                $"CH1～CH6: {profile.Ch1}, {profile.Ch2}, " +
                $"{profile.Ch3}, {profile.Ch4}, {profile.Ch5}, {profile.Ch6}");
            sb.AppendLine($"BindOutput: {profile.BindOutput}");
            sb.AppendLine();

            if (string.IsNullOrWhiteSpace(profile.ComPort))
            {
                sb.AppendLine("設定檔沒有指定 COM Port，請手動選擇後按 Connect。");
                textBox1.Text = sb.ToString();
                return;
            }

            try
            {
                ConnectToPort(profile.ComPort);
                sb.AppendLine($"已自動連線：{profile.ComPort}");

                if (profile.AutoWriteAfterConnect)
                {
                    sb.AppendLine();
                    sb.AppendLine("自動寫入控制器：啟用");
                    sb.AppendLine("開始將啟動設定檔寫入控制器...");
                    sb.AppendLine();
                    sb.AppendLine(
                        WriteCurrentUiSettingsToController());
                }
                else
                {
                    sb.AppendLine();
                    sb.AppendLine("自動寫入控制器：停用");
                    sb.AppendLine("設定已載入 UI，但未寫入控制器。");
                }
            }
            catch (Exception ex)
            {
                _controller = null;
                ConnectionFailed?.Invoke(this, EventArgs.Empty);
                RefreshComPorts();
                sb.AppendLine($"自動連線 {profile.ComPort} 失敗。");
                sb.AppendLine("請從 COM Port 清單重新選擇後按 Connect。");
                sb.AppendLine();
                sb.AppendLine(ex.Message);
            }

            textBox1.Text = sb.ToString();
        }

        private void RefreshComPorts()
        {
            string previousPort =
                cmb_ComPort.SelectedItem as string ??
                cmb_ComPort.Text;

            string[] ports =
                SerialPort.GetPortNames()
                    .OrderBy(GetComPortNumber)
                    .ToArray();

            cmb_ComPort.BeginUpdate();

            try
            {
                cmb_ComPort.Items.Clear();
                cmb_ComPort.Items.AddRange(ports);
            }
            finally
            {
                cmb_ComPort.EndUpdate();
            }

            if (!string.IsNullOrWhiteSpace(previousPort) &&
                ports.Contains(
                    previousPort,
                    StringComparer.OrdinalIgnoreCase))
            {
                cmb_ComPort.SelectedItem =
                    ports.First(
                        port => string.Equals(
                            port,
                            previousPort,
                            StringComparison.OrdinalIgnoreCase));
            }
            else if (ports.Length > 0)
            {
                cmb_ComPort.SelectedIndex = 0;
            }
        }

        private void SelectComPort(string portName)
        {
            if (string.IsNullOrWhiteSpace(portName))
            {
                return;
            }

            foreach (object item in cmb_ComPort.Items)
            {
                if (string.Equals(
                    item?.ToString(),
                    portName,
                    StringComparison.OrdinalIgnoreCase))
                {
                    cmb_ComPort.SelectedItem = item;
                    return;
                }
            }

            cmb_ComPort.Items.Add(portName);
            cmb_ComPort.SelectedItem = portName;
        }

        private string GetSelectedComPort()
        {
            string portName =
                cmb_ComPort.SelectedItem as string ??
                cmb_ComPort.Text.Trim();

            if (string.IsNullOrWhiteSpace(portName))
            {
                throw new InvalidOperationException(
                    "沒有可用的 COM Port，請按重新整理後選擇。");
            }

            return portName;
        }

        private void ConnectToPort(string portName)
        {
            if (string.IsNullOrWhiteSpace(portName))
            {
                throw new ArgumentException(
                    "COM Port 不可空白。",
                    nameof(portName));
            }

            _controller =
                new Bsv4820Controller(portName);

            SelectComPort(portName);
            Connected?.Invoke(this, EventArgs.Empty);
        }

        private static int GetComPortNumber(string portName)
        {
            if (string.IsNullOrWhiteSpace(portName) ||
                !portName.StartsWith(
                    "COM",
                    StringComparison.OrdinalIgnoreCase))
            {
                return int.MaxValue;
            }

            return int.TryParse(
                portName.Substring(3),
                out int number)
                    ? number
                    : int.MaxValue;
        }

        private void UpdateStartupProfileLabel()
        {
            string profileName =
                ProfileService.GetStartupProfileName();

            lbl_StartupProfile.Text =
                string.IsNullOrWhiteSpace(
                    profileName)
                    ? "啟動設定檔：未指定"
                    : $"啟動設定檔：{profileName}";
        }

        private static decimal ClampDecimal(
            decimal value,
            decimal minimum,
            decimal maximum)
        {
            if (value < minimum)
            {
                return minimum;
            }

            if (value > maximum)
            {
                return maximum;
            }

            return value;
        }

        // ============================================================
        // General Helpers
        // ============================================================

        private void EnsureConnected()
        {
            if (_controller == null)
            {
                throw new InvalidOperationException(
                    "尚未連線，請先 Connect。");
            }
        }

        private static ProgramStep CreateDisabledStep(
            byte stepIndex)
        {
            return new ProgramStep
            {
                StepIndex = stepIndex,

                Ch1 = 0,
                Ch2 = 0,
                Ch3 = 0,
                Ch4 = 0,
                Ch5 = 0,
                Ch6 = 0,

                LightDuration = 0,
                StepDuration = 0,

                Enable = false,
                BindOutput = 0
            };
        }

        private static bool IsWriteStepSuccess(
            string replyHex)
        {
            return string.Equals(
                replyHex,
                WriteStepSuccessAck,
                StringComparison.OrdinalIgnoreCase);
        }

        private static string ByteArrayToHexOrNoReply(
            byte[] data)
        {
            if (data == null ||
                data.Length == 0)
            {
                return "(No Reply)";
            }

            return ByteArrayToHex(
                data);
        }

        private static string ByteArrayToHex(
            byte[] data)
        {
            if (data == null)
            {
                return string.Empty;
            }

            return BitConverter
                .ToString(data)
                .Replace("-", " ");
        }
    }
}