namespace ControllerTest.Controls
{
    partial class Bsv4820Control
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing &&
                (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.button1 =
                new System.Windows.Forms.Button();

            this.button2 =
                new System.Windows.Forms.Button();

            this.button3 =
                new System.Windows.Forms.Button();

            this.button4 =
                new System.Windows.Forms.Button();



            this.btn_SetNormalMode =
                new System.Windows.Forms.Button();

            this.btn_SetProgranMode =
                new System.Windows.Forms.Button();

            this.btn_Set10Steps =
                new System.Windows.Forms.Button();

            this.btn_TriggerOnce =
                new System.Windows.Forms.Button();


            this.btn_Reset =
                new System.Windows.Forms.Button();

            this.textBox1 =
                new System.Windows.Forms.TextBox();

            this.grp_StepSetting =
                new System.Windows.Forms.GroupBox();

            this.lbl_StepCount =
                new System.Windows.Forms.Label();

            this.lbl_StepDuration =
                new System.Windows.Forms.Label();

            this.lbl_LightDuration =
                new System.Windows.Forms.Label();

            this.lbl_CH1 =
                new System.Windows.Forms.Label();

            this.lbl_CH2 =
                new System.Windows.Forms.Label();

            this.lbl_CH3 =
                new System.Windows.Forms.Label();

            this.lbl_CH4 =
                new System.Windows.Forms.Label();

            this.lbl_CH5 =
                new System.Windows.Forms.Label();

            this.lbl_CH6 =
                new System.Windows.Forms.Label();

            this.lbl_BindOutput =
                new System.Windows.Forms.Label();

            this.nud_Steps =
                new System.Windows.Forms.NumericUpDown();

            this.nud_StepDuration =
                new System.Windows.Forms.NumericUpDown();

            this.nud_LightDuration =
                new System.Windows.Forms.NumericUpDown();

            this.nud_CH1 =
                new System.Windows.Forms.NumericUpDown();

            this.nud_CH2 =
                new System.Windows.Forms.NumericUpDown();

            this.nud_CH3 =
                new System.Windows.Forms.NumericUpDown();

            this.nud_CH4 =
                new System.Windows.Forms.NumericUpDown();

            this.nud_CH5 =
                new System.Windows.Forms.NumericUpDown();

            this.nud_CH6 =
                new System.Windows.Forms.NumericUpDown();

            this.cmb_BindOutput =
                new System.Windows.Forms.ComboBox();

            this.grp_Profile =
                new System.Windows.Forms.GroupBox();

            this.lbl_ProfileName =
                new System.Windows.Forms.Label();

            this.cmb_Profiles =
                new System.Windows.Forms.ComboBox();

            this.btn_SaveProfile =
                new System.Windows.Forms.Button();

            this.btn_LoadProfile =
                new System.Windows.Forms.Button();

            this.btn_DeleteProfile =
                new System.Windows.Forms.Button();

            this.btn_SetStartupProfile =
                new System.Windows.Forms.Button();

            this.btn_ClearStartupProfile =
                new System.Windows.Forms.Button();

            this.lbl_StartupProfile =
                new System.Windows.Forms.Label();

            this.lbl_ComPort =
                new System.Windows.Forms.Label();

            this.cmb_ComPort =
                new System.Windows.Forms.ComboBox();

            this.btn_RefreshCom =
                new System.Windows.Forms.Button();

            this.chk_AutoWriteAfterConnect =
                new System.Windows.Forms.CheckBox();

            ((System.ComponentModel.ISupportInitialize)(
                this.nud_Steps)).BeginInit();

            ((System.ComponentModel.ISupportInitialize)(
                this.nud_StepDuration)).BeginInit();

            ((System.ComponentModel.ISupportInitialize)(
                this.nud_LightDuration)).BeginInit();

            ((System.ComponentModel.ISupportInitialize)(
                this.nud_CH1)).BeginInit();

            ((System.ComponentModel.ISupportInitialize)(
                this.nud_CH2)).BeginInit();

            ((System.ComponentModel.ISupportInitialize)(
                this.nud_CH3)).BeginInit();

            ((System.ComponentModel.ISupportInitialize)(
                this.nud_CH4)).BeginInit();

            ((System.ComponentModel.ISupportInitialize)(
                this.nud_CH5)).BeginInit();

            ((System.ComponentModel.ISupportInitialize)(
                this.nud_CH6)).BeginInit();

            this.grp_StepSetting.SuspendLayout();
            this.grp_Profile.SuspendLayout();

            this.SuspendLayout();

            // ============================================================
            // Connect
            // ============================================================

            this.button1.Location =
                new System.Drawing.Point(12, 12);

            this.button1.Name =
                "button1";

            this.button1.Size =
                new System.Drawing.Size(110, 32);

            this.button1.TabIndex = 0;
            this.button1.Text = "Connect";
            this.button1.UseVisualStyleBackColor = true;

            this.button1.Click +=
                new System.EventHandler(
                    this.button1_Click);

            // ============================================================
            // Read Version
            // ============================================================

            this.button2.Location =
                new System.Drawing.Point(128, 12);

            this.button2.Name =
                "button2";

            this.button2.Size =
                new System.Drawing.Size(110, 32);

            this.button2.TabIndex = 1;
            this.button2.Text = "讀取版本";
            this.button2.UseVisualStyleBackColor = true;

            this.button2.Click +=
                new System.EventHandler(
                    this.button2_Click);

            // ============================================================
            // Read Config
            // ============================================================

            this.button3.Location =
                new System.Drawing.Point(244, 12);

            this.button3.Name =
                "button3";

            this.button3.Size =
                new System.Drawing.Size(110, 32);

            this.button3.TabIndex = 2;
            this.button3.Text = "查看配置";
            this.button3.UseVisualStyleBackColor = true;

            this.button3.Click +=
                new System.EventHandler(
                    this.button3_Click);

            // ============================================================
            // Read IP
            // ============================================================

            this.button4.Location =
                new System.Drawing.Point(360, 12);

            this.button4.Name =
                "button4";

            this.button4.Size =
                new System.Drawing.Size(110, 32);

            this.button4.TabIndex = 3;
            this.button4.Text = "查看 IP";
            this.button4.UseVisualStyleBackColor = true;

            this.button4.Click +=
                new System.EventHandler(
                    this.button4_Click);

            // ============================================================
            // Reset
            // ============================================================

            this.btn_Reset.Location =
                new System.Drawing.Point(476, 12);

            this.btn_Reset.Name =
                "btn_Reset";

            this.btn_Reset.Size =
                new System.Drawing.Size(110, 32);

            this.btn_Reset.TabIndex = 4;
            this.btn_Reset.Text = "Reset";
            this.btn_Reset.UseVisualStyleBackColor = true;

            this.btn_Reset.Click +=
                new System.EventHandler(
                    this.btn_Reset_Click);

            // ============================================================
            // Normal Mode
            // ============================================================

            this.btn_SetNormalMode.Location =
                new System.Drawing.Point(12, 51);

            this.btn_SetNormalMode.Name =
                "btn_SetNormalMode";

            this.btn_SetNormalMode.Size =
                new System.Drawing.Size(150, 32);

            this.btn_SetNormalMode.TabIndex = 7;

            this.btn_SetNormalMode.Text =
                "Set Normal Mode";

            this.btn_SetNormalMode.UseVisualStyleBackColor = true;

            this.btn_SetNormalMode.Click +=
                new System.EventHandler(
                    this.btn_SetNormalMode_Click);

            // ============================================================
            // Program Mode
            // ============================================================

            this.btn_SetProgranMode.Location =
                new System.Drawing.Point(168, 51);

            this.btn_SetProgranMode.Name =
                "btn_SetProgranMode";

            this.btn_SetProgranMode.Size =
                new System.Drawing.Size(150, 32);

            this.btn_SetProgranMode.TabIndex = 8;

            this.btn_SetProgranMode.Text =
                "Set Program Mode";

            this.btn_SetProgranMode.UseVisualStyleBackColor = true;

            this.btn_SetProgranMode.Click +=
                new System.EventHandler(
                    this.btn_SetProgranMode_Click);

            // ============================================================
            // Trigger Once
            // ============================================================

            this.btn_TriggerOnce.Location =
                new System.Drawing.Point(324, 51);

            this.btn_TriggerOnce.Name =
                "btn_TriggerOnce";

            this.btn_TriggerOnce.Size =
                new System.Drawing.Size(140, 32);

            this.btn_TriggerOnce.TabIndex = 9;

            this.btn_TriggerOnce.Text =
                "Trigger Once";

            this.btn_TriggerOnce.UseVisualStyleBackColor = true;

            this.btn_TriggerOnce.Click +=
                new System.EventHandler(
                    this.btn_TriggerOnce_Click);

            // ============================================================
            // Step Setting GroupBox
            // ============================================================

            this.grp_StepSetting.Location =
                new System.Drawing.Point(12, 260);

            this.grp_StepSetting.Name =
                "grp_StepSetting";

            this.grp_StepSetting.Size =
                new System.Drawing.Size(810, 235);

            this.grp_StepSetting.TabIndex = 11;
            this.grp_StepSetting.TabStop = false;

            this.grp_StepSetting.Text =
                "Program Step 共用設定";

            // ============================================================
            // Step Count
            // ============================================================

            this.lbl_StepCount.AutoSize = true;

            this.lbl_StepCount.Location =
                new System.Drawing.Point(20, 37);

            this.lbl_StepCount.Name =
                "lbl_StepCount";

            this.lbl_StepCount.Size =
                new System.Drawing.Size(72, 18);

            this.lbl_StepCount.Text =
                "Step 數量";

            this.nud_Steps.Location =
                new System.Drawing.Point(115, 32);

            this.nud_Steps.Maximum =
                new decimal(
                    new int[]
                    {
                        256,
                        0,
                        0,
                        0
                    });

            this.nud_Steps.Minimum =
                new decimal(
                    new int[]
                    {
                        1,
                        0,
                        0,
                        0
                    });

            this.nud_Steps.Name =
                "nud_Steps";

            this.nud_Steps.Size =
                new System.Drawing.Size(100, 29);

            this.nud_Steps.TabIndex = 12;

            this.nud_Steps.TextAlign =
                System.Windows.Forms.HorizontalAlignment.Center;

            this.nud_Steps.Value =
                new decimal(
                    new int[]
                    {
                        1,
                        0,
                        0,
                        0
                    });

            // ============================================================
            // Step Duration
            // ============================================================

            this.lbl_StepDuration.AutoSize = true;

            this.lbl_StepDuration.Location =
                new System.Drawing.Point(245, 37);

            this.lbl_StepDuration.Name =
                "lbl_StepDuration";

            this.lbl_StepDuration.Text =
                "Step Duration";

            this.nud_StepDuration.Location =
                new System.Drawing.Point(365, 32);

            this.nud_StepDuration.Maximum =
                new decimal(
                    new int[]
                    {
                        65535,
                        0,
                        0,
                        0
                    });

            this.nud_StepDuration.Minimum =
                new decimal(
                    new int[]
                    {
                        1,
                        0,
                        0,
                        0
                    });

            this.nud_StepDuration.Name =
                "nud_StepDuration";

            this.nud_StepDuration.Size =
                new System.Drawing.Size(110, 29);

            this.nud_StepDuration.TabIndex = 13;

            this.nud_StepDuration.TextAlign =
                System.Windows.Forms.HorizontalAlignment.Center;

            this.nud_StepDuration.Value =
                new decimal(
                    new int[]
                    {
                        13000,
                        0,
                        0,
                        0
                    });

            // ============================================================
            // Light Duration
            // ============================================================

            this.lbl_LightDuration.AutoSize = true;

            this.lbl_LightDuration.Location =
                new System.Drawing.Point(510, 37);

            this.lbl_LightDuration.Name =
                "lbl_LightDuration";

            this.lbl_LightDuration.Text =
                "Light Duration";

            this.nud_LightDuration.Location =
                new System.Drawing.Point(630, 32);

            this.nud_LightDuration.Maximum =
                new decimal(
                    new int[]
                    {
                        65535,
                        0,
                        0,
                        0
                    });

            this.nud_LightDuration.Minimum =
                new decimal(
                    new int[]
                    {
                        0,
                        0,
                        0,
                        0
                    });

            this.nud_LightDuration.Name =
                "nud_LightDuration";

            this.nud_LightDuration.Size =
                new System.Drawing.Size(110, 29);

            this.nud_LightDuration.TabIndex = 14;

            this.nud_LightDuration.TextAlign =
                System.Windows.Forms.HorizontalAlignment.Center;

            this.nud_LightDuration.Value =
                new decimal(
                    new int[]
                    {
                        100,
                        0,
                        0,
                        0
                    });

            // ============================================================
            // CH1
            // ============================================================

            this.lbl_CH1.AutoSize = true;

            this.lbl_CH1.Location =
                new System.Drawing.Point(20, 90);

            this.lbl_CH1.Name =
                "lbl_CH1";

            this.lbl_CH1.Text =
                "CH1";

            this.nud_CH1.Location =
                new System.Drawing.Point(70, 85);

            this.nud_CH1.Maximum =
                new decimal(
                    new int[]
                    {
                        255,
                        0,
                        0,
                        0
                    });

            this.nud_CH1.Name =
                "nud_CH1";

            this.nud_CH1.Size =
                new System.Drawing.Size(80, 29);

            this.nud_CH1.TabIndex = 15;

            this.nud_CH1.TextAlign =
                System.Windows.Forms.HorizontalAlignment.Center;

            this.nud_CH1.Value =
                new decimal(
                    new int[]
                    {
                        30,
                        0,
                        0,
                        0
                    });

            // ============================================================
            // CH2
            // ============================================================

            this.lbl_CH2.AutoSize = true;

            this.lbl_CH2.Location =
                new System.Drawing.Point(170, 90);

            this.lbl_CH2.Name =
                "lbl_CH2";

            this.lbl_CH2.Text =
                "CH2";

            this.nud_CH2.Location =
                new System.Drawing.Point(220, 85);

            this.nud_CH2.Maximum =
                new decimal(
                    new int[]
                    {
                        255,
                        0,
                        0,
                        0
                    });

            this.nud_CH2.Name =
                "nud_CH2";

            this.nud_CH2.Size =
                new System.Drawing.Size(80, 29);

            this.nud_CH2.TabIndex = 16;

            this.nud_CH2.TextAlign =
                System.Windows.Forms.HorizontalAlignment.Center;

            // ============================================================
            // CH3
            // ============================================================

            this.lbl_CH3.AutoSize = true;

            this.lbl_CH3.Location =
                new System.Drawing.Point(320, 90);

            this.lbl_CH3.Name =
                "lbl_CH3";

            this.lbl_CH3.Text =
                "CH3";

            this.nud_CH3.Location =
                new System.Drawing.Point(370, 85);

            this.nud_CH3.Maximum =
                new decimal(
                    new int[]
                    {
                        255,
                        0,
                        0,
                        0
                    });

            this.nud_CH3.Name =
                "nud_CH3";

            this.nud_CH3.Size =
                new System.Drawing.Size(80, 29);

            this.nud_CH3.TabIndex = 17;

            this.nud_CH3.TextAlign =
                System.Windows.Forms.HorizontalAlignment.Center;

            // ============================================================
            // CH4
            // ============================================================

            this.lbl_CH4.AutoSize = true;

            this.lbl_CH4.Location =
                new System.Drawing.Point(470, 90);

            this.lbl_CH4.Name =
                "lbl_CH4";

            this.lbl_CH4.Text =
                "CH4";

            this.nud_CH4.Location =
                new System.Drawing.Point(520, 85);

            this.nud_CH4.Maximum =
                new decimal(
                    new int[]
                    {
                        255,
                        0,
                        0,
                        0
                    });

            this.nud_CH4.Name =
                "nud_CH4";

            this.nud_CH4.Size =
                new System.Drawing.Size(80, 29);

            this.nud_CH4.TabIndex = 18;

            this.nud_CH4.TextAlign =
                System.Windows.Forms.HorizontalAlignment.Center;

            // ============================================================
            // CH5
            // ============================================================

            this.lbl_CH5.AutoSize = true;

            this.lbl_CH5.Location =
                new System.Drawing.Point(620, 90);

            this.lbl_CH5.Name =
                "lbl_CH5";

            this.lbl_CH5.Text =
                "CH5";

            this.nud_CH5.Location =
                new System.Drawing.Point(670, 85);

            this.nud_CH5.Maximum =
                new decimal(
                    new int[]
                    {
                        255,
                        0,
                        0,
                        0
                    });

            this.nud_CH5.Name =
                "nud_CH5";

            this.nud_CH5.Size =
                new System.Drawing.Size(80, 29);

            this.nud_CH5.TabIndex = 19;

            this.nud_CH5.TextAlign =
                System.Windows.Forms.HorizontalAlignment.Center;

            // ============================================================
            // CH6
            // ============================================================

            this.lbl_CH6.AutoSize = true;

            this.lbl_CH6.Location =
                new System.Drawing.Point(20, 140);

            this.lbl_CH6.Name =
                "lbl_CH6";

            this.lbl_CH6.Text =
                "CH6";

            this.nud_CH6.Location =
                new System.Drawing.Point(70, 135);

            this.nud_CH6.Maximum =
                new decimal(
                    new int[]
                    {
                        255,
                        0,
                        0,
                        0
                    });

            this.nud_CH6.Name =
                "nud_CH6";

            this.nud_CH6.Size =
                new System.Drawing.Size(80, 29);

            this.nud_CH6.TabIndex = 20;

            this.nud_CH6.TextAlign =
                System.Windows.Forms.HorizontalAlignment.Center;

            // ============================================================
            // Bind Output
            // ============================================================

            this.lbl_BindOutput.AutoSize = true;

            this.lbl_BindOutput.Location =
                new System.Drawing.Point(180, 140);

            this.lbl_BindOutput.Name =
                "lbl_BindOutput";

            this.lbl_BindOutput.Text =
                "Bind Output";

            this.cmb_BindOutput.DropDownStyle =
                System.Windows.Forms.ComboBoxStyle.DropDownList;

            this.cmb_BindOutput.FormattingEnabled = true;

            this.cmb_BindOutput.Items.AddRange(
                new object[]
                {
                    "0 - 無關聯",
                    "1 - 相機1",
                    "2 - 相機2",
                    "3 - 全部"
                });

            this.cmb_BindOutput.Location =
                new System.Drawing.Point(290, 135);

            this.cmb_BindOutput.Name =
                "cmb_BindOutput";

            this.cmb_BindOutput.Size =
                new System.Drawing.Size(160, 26);

            this.cmb_BindOutput.TabIndex = 21;

            this.cmb_BindOutput.SelectedIndex = 3;

            // ============================================================
            // Write Steps
            // ============================================================

            this.btn_Set10Steps.Location =
                new System.Drawing.Point(570, 130);

            this.btn_Set10Steps.Name =
                "btn_Set10Steps";

            this.btn_Set10Steps.Size =
                new System.Drawing.Size(180, 42);

            this.btn_Set10Steps.TabIndex = 22;

            this.btn_Set10Steps.Text =
                "寫入 Steps";

            this.btn_Set10Steps.UseVisualStyleBackColor = true;

            this.btn_Set10Steps.Click +=
                new System.EventHandler(
                    this.btn_Set10Steps_Click);

            // ============================================================
            // Add Step controls
            // ============================================================

            this.grp_StepSetting.Controls.Add(
                this.lbl_StepCount);

            this.grp_StepSetting.Controls.Add(
                this.nud_Steps);

            this.grp_StepSetting.Controls.Add(
                this.lbl_StepDuration);

            this.grp_StepSetting.Controls.Add(
                this.nud_StepDuration);

            this.grp_StepSetting.Controls.Add(
                this.lbl_LightDuration);

            this.grp_StepSetting.Controls.Add(
                this.nud_LightDuration);

            this.grp_StepSetting.Controls.Add(
                this.lbl_CH1);

            this.grp_StepSetting.Controls.Add(
                this.nud_CH1);

            this.grp_StepSetting.Controls.Add(
                this.lbl_CH2);

            this.grp_StepSetting.Controls.Add(
                this.nud_CH2);

            this.grp_StepSetting.Controls.Add(
                this.lbl_CH3);

            this.grp_StepSetting.Controls.Add(
                this.nud_CH3);

            this.grp_StepSetting.Controls.Add(
                this.lbl_CH4);

            this.grp_StepSetting.Controls.Add(
                this.nud_CH4);

            this.grp_StepSetting.Controls.Add(
                this.lbl_CH5);

            this.grp_StepSetting.Controls.Add(
                this.nud_CH5);

            this.grp_StepSetting.Controls.Add(
                this.lbl_CH6);

            this.grp_StepSetting.Controls.Add(
                this.nud_CH6);

            this.grp_StepSetting.Controls.Add(
                this.lbl_BindOutput);

            this.grp_StepSetting.Controls.Add(
                this.cmb_BindOutput);

            this.grp_StepSetting.Controls.Add(
                this.btn_Set10Steps);

            // ============================================================
            // Profile GroupBox
            // ============================================================

            this.grp_Profile.Location =
                new System.Drawing.Point(12, 100);

            this.grp_Profile.Name =
                "grp_Profile";

            this.grp_Profile.Size =
                new System.Drawing.Size(810, 145);

            this.grp_Profile.TabIndex = 30;
            this.grp_Profile.TabStop = false;

            this.grp_Profile.Text =
                "設定檔管理";

            // ============================================================
            // Profile Name
            // ============================================================

            this.lbl_ProfileName.AutoSize = true;

            this.lbl_ProfileName.Location =
                new System.Drawing.Point(20, 37);

            this.lbl_ProfileName.Name =
                "lbl_ProfileName";

            this.lbl_ProfileName.Text =
                "設定檔名稱";

            this.cmb_Profiles.FormattingEnabled = true;

            this.cmb_Profiles.Location =
                new System.Drawing.Point(120, 32);

            this.cmb_Profiles.Name =
                "cmb_Profiles";

            this.cmb_Profiles.Size =
                new System.Drawing.Size(190, 26);

            this.cmb_Profiles.TabIndex = 31;

            // ============================================================
            // Save Profile
            // ============================================================

            this.btn_SaveProfile.Location =
                new System.Drawing.Point(325, 30);

            this.btn_SaveProfile.Name =
                "btn_SaveProfile";

            this.btn_SaveProfile.Size =
                new System.Drawing.Size(90, 32);

            this.btn_SaveProfile.TabIndex = 32;

            this.btn_SaveProfile.Text =
                "儲存";

            this.btn_SaveProfile.UseVisualStyleBackColor = true;

            this.btn_SaveProfile.Click +=
                new System.EventHandler(
                    this.btn_SaveProfile_Click);

            // ============================================================
            // Load Profile
            // ============================================================

            this.btn_LoadProfile.Location =
                new System.Drawing.Point(421, 30);

            this.btn_LoadProfile.Name =
                "btn_LoadProfile";

            this.btn_LoadProfile.Size =
                new System.Drawing.Size(90, 32);

            this.btn_LoadProfile.TabIndex = 33;

            this.btn_LoadProfile.Text =
                "載入";

            this.btn_LoadProfile.UseVisualStyleBackColor = true;

            this.btn_LoadProfile.Click +=
                new System.EventHandler(
                    this.btn_LoadProfile_Click);

            // ============================================================
            // Delete Profile
            // ============================================================

            this.btn_DeleteProfile.Location =
                new System.Drawing.Point(517, 30);

            this.btn_DeleteProfile.Name =
                "btn_DeleteProfile";

            this.btn_DeleteProfile.Size =
                new System.Drawing.Size(90, 32);

            this.btn_DeleteProfile.TabIndex = 34;

            this.btn_DeleteProfile.Text =
                "刪除";

            this.btn_DeleteProfile.UseVisualStyleBackColor = true;

            this.btn_DeleteProfile.Click +=
                new System.EventHandler(
                    this.btn_DeleteProfile_Click);

            // ============================================================
            // Set Startup Profile
            // ============================================================

            this.btn_SetStartupProfile.Location =
                new System.Drawing.Point(613, 30);

            this.btn_SetStartupProfile.Name =
                "btn_SetStartupProfile";

            this.btn_SetStartupProfile.Size =
                new System.Drawing.Size(170, 32);

            this.btn_SetStartupProfile.TabIndex = 35;

            this.btn_SetStartupProfile.Text =
                "設為啟動設定檔";

            this.btn_SetStartupProfile.UseVisualStyleBackColor = true;

            this.btn_SetStartupProfile.Click +=
                new System.EventHandler(
                    this.btn_SetStartupProfile_Click);

            // ============================================================
            // Startup profile label
            // ============================================================

            this.lbl_StartupProfile.AutoSize = true;

            this.lbl_StartupProfile.Location =
                new System.Drawing.Point(20, 85);

            this.lbl_StartupProfile.Name =
                "lbl_StartupProfile";

            this.lbl_StartupProfile.Size =
                new System.Drawing.Size(150, 18);

            this.lbl_StartupProfile.TabIndex = 36;

            this.lbl_StartupProfile.Text =
                "啟動設定檔：未指定";

            // ============================================================
            // COM Port
            // ============================================================

            this.lbl_ComPort.AutoSize = true;
            this.lbl_ComPort.Location =
                new System.Drawing.Point(250, 85);
            this.lbl_ComPort.Name =
                "lbl_ComPort";
            this.lbl_ComPort.Text =
                "COM Port";

            this.cmb_ComPort.DropDownStyle =
                System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_ComPort.FormattingEnabled = true;
            this.cmb_ComPort.Location =
                new System.Drawing.Point(335, 80);
            this.cmb_ComPort.Name =
                "cmb_ComPort";
            this.cmb_ComPort.Size =
                new System.Drawing.Size(120, 26);
            this.cmb_ComPort.TabIndex = 37;

            this.btn_RefreshCom.Location =
                new System.Drawing.Point(465, 77);
            this.btn_RefreshCom.Name =
                "btn_RefreshCom";
            this.btn_RefreshCom.Size =
                new System.Drawing.Size(120, 32);
            this.btn_RefreshCom.TabIndex = 38;
            this.btn_RefreshCom.Text =
                "重新掃描 COM";
            this.btn_RefreshCom.UseVisualStyleBackColor = true;
            this.btn_RefreshCom.Click +=
                new System.EventHandler(
                    this.btn_RefreshCom_Click);

            // ============================================================
            // Auto Write After Connect
            // ============================================================

            this.chk_AutoWriteAfterConnect.AutoSize = true;

            this.chk_AutoWriteAfterConnect.Location =
                new System.Drawing.Point(20, 112);

            this.chk_AutoWriteAfterConnect.Name =
                "chk_AutoWriteAfterConnect";

            this.chk_AutoWriteAfterConnect.Size =
                new System.Drawing.Size(330, 22);

            this.chk_AutoWriteAfterConnect.TabIndex = 39;

            this.chk_AutoWriteAfterConnect.Text =
                "啟動自動連線成功後，將目前設定寫入控制器";

            this.chk_AutoWriteAfterConnect.UseVisualStyleBackColor = true;

            // ============================================================
            // Clear Startup Profile
            // ============================================================

            this.btn_ClearStartupProfile.Location =
                new System.Drawing.Point(613, 75);

            this.btn_ClearStartupProfile.Name =
                "btn_ClearStartupProfile";

            this.btn_ClearStartupProfile.Size =
                new System.Drawing.Size(170, 32);

            this.btn_ClearStartupProfile.TabIndex = 37;

            this.btn_ClearStartupProfile.Text =
                "取消啟動設定檔";

            this.btn_ClearStartupProfile.UseVisualStyleBackColor = true;

            this.btn_ClearStartupProfile.Click +=
                new System.EventHandler(
                    this.btn_ClearStartupProfile_Click);

            // ============================================================
            // Add Profile Controls
            // ============================================================

            this.grp_Profile.Controls.Add(
                this.lbl_ProfileName);

            this.grp_Profile.Controls.Add(
                this.cmb_Profiles);

            this.grp_Profile.Controls.Add(
                this.btn_SaveProfile);

            this.grp_Profile.Controls.Add(
                this.btn_LoadProfile);

            this.grp_Profile.Controls.Add(
                this.btn_DeleteProfile);

            this.grp_Profile.Controls.Add(
                this.btn_SetStartupProfile);

            this.grp_Profile.Controls.Add(
                this.lbl_StartupProfile);

            this.grp_Profile.Controls.Add(
                this.lbl_ComPort);

            this.grp_Profile.Controls.Add(
                this.cmb_ComPort);

            this.grp_Profile.Controls.Add(
                this.btn_RefreshCom);

            this.grp_Profile.Controls.Add(
                this.chk_AutoWriteAfterConnect);

            this.grp_Profile.Controls.Add(
                this.btn_ClearStartupProfile);

            // ============================================================
            // Log TextBox
            // ============================================================

            this.textBox1.Location =
                new System.Drawing.Point(12, 505);

            this.textBox1.Multiline = true;

            this.textBox1.Name =
                "textBox1";

            this.textBox1.ScrollBars =
                System.Windows.Forms.ScrollBars.Both;

            this.textBox1.Size =
                new System.Drawing.Size(810, 240);

            this.textBox1.TabIndex = 40;

            this.textBox1.WordWrap = false;

            // ============================================================
            // Form
            // ============================================================

            this.AutoScaleDimensions =
                new System.Drawing.SizeF(9F, 18F);

            this.AutoScaleMode =
                System.Windows.Forms.AutoScaleMode.Font;

            this.ClientSize =
                new System.Drawing.Size(840, 760);

            this.Controls.Add(this.button1);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.button4);

            this.Controls.Add(
                this.btn_SetNormalMode);

            this.Controls.Add(
                this.btn_SetProgranMode);

            this.Controls.Add(
                this.btn_TriggerOnce);


            this.Controls.Add(
                this.btn_Reset);

            this.Controls.Add(
                this.grp_StepSetting);

            this.Controls.Add(
                this.grp_Profile);

            this.Controls.Add(
                this.textBox1);

            this.Name = "Bsv4820Control";
            this.Size =
                new System.Drawing.Size(840, 760);

            this.grp_StepSetting.ResumeLayout(false);
            this.grp_StepSetting.PerformLayout();

            this.grp_Profile.ResumeLayout(false);
            this.grp_Profile.PerformLayout();

            ((System.ComponentModel.ISupportInitialize)(
                this.nud_Steps)).EndInit();

            ((System.ComponentModel.ISupportInitialize)(
                this.nud_StepDuration)).EndInit();

            ((System.ComponentModel.ISupportInitialize)(
                this.nud_LightDuration)).EndInit();

            ((System.ComponentModel.ISupportInitialize)(
                this.nud_CH1)).EndInit();

            ((System.ComponentModel.ISupportInitialize)(
                this.nud_CH2)).EndInit();

            ((System.ComponentModel.ISupportInitialize)(
                this.nud_CH3)).EndInit();

            ((System.ComponentModel.ISupportInitialize)(
                this.nud_CH4)).EndInit();

            ((System.ComponentModel.ISupportInitialize)(
                this.nud_CH5)).EndInit();

            ((System.ComponentModel.ISupportInitialize)(
                this.nud_CH6)).EndInit();

            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button4;

        private System.Windows.Forms.Button btn_SetNormalMode;
        private System.Windows.Forms.Button btn_SetProgranMode;
        private System.Windows.Forms.Button btn_Set10Steps;
        private System.Windows.Forms.Button btn_TriggerOnce;
        private System.Windows.Forms.Button btn_Reset;

        private System.Windows.Forms.TextBox textBox1;

        private System.Windows.Forms.GroupBox grp_StepSetting;

        private System.Windows.Forms.Label lbl_StepCount;
        private System.Windows.Forms.Label lbl_StepDuration;
        private System.Windows.Forms.Label lbl_LightDuration;

        private System.Windows.Forms.Label lbl_CH1;
        private System.Windows.Forms.Label lbl_CH2;
        private System.Windows.Forms.Label lbl_CH3;
        private System.Windows.Forms.Label lbl_CH4;
        private System.Windows.Forms.Label lbl_CH5;
        private System.Windows.Forms.Label lbl_CH6;

        private System.Windows.Forms.Label lbl_BindOutput;

        private System.Windows.Forms.NumericUpDown nud_Steps;
        private System.Windows.Forms.NumericUpDown nud_StepDuration;
        private System.Windows.Forms.NumericUpDown nud_LightDuration;

        private System.Windows.Forms.NumericUpDown nud_CH1;
        private System.Windows.Forms.NumericUpDown nud_CH2;
        private System.Windows.Forms.NumericUpDown nud_CH3;
        private System.Windows.Forms.NumericUpDown nud_CH4;
        private System.Windows.Forms.NumericUpDown nud_CH5;
        private System.Windows.Forms.NumericUpDown nud_CH6;

        private System.Windows.Forms.ComboBox cmb_BindOutput;

        private System.Windows.Forms.GroupBox grp_Profile;
        private System.Windows.Forms.Label lbl_ProfileName;
        private System.Windows.Forms.ComboBox cmb_Profiles;
        private System.Windows.Forms.Button btn_SaveProfile;
        private System.Windows.Forms.Button btn_LoadProfile;
        private System.Windows.Forms.Button btn_DeleteProfile;
        private System.Windows.Forms.Button btn_SetStartupProfile;
        private System.Windows.Forms.Button btn_ClearStartupProfile;
        private System.Windows.Forms.Label lbl_StartupProfile;
        private System.Windows.Forms.Label lbl_ComPort;
        private System.Windows.Forms.ComboBox cmb_ComPort;
        private System.Windows.Forms.Button btn_RefreshCom;
        private System.Windows.Forms.CheckBox chk_AutoWriteAfterConnect;
    }
}