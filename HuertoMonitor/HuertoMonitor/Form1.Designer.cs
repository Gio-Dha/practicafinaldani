namespace HuertoMonitor
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.gbConnection = new System.Windows.Forms.GroupBox();
            this.btnRefreshPorts = new System.Windows.Forms.Button();
            this.cmbPorts = new System.Windows.Forms.ComboBox();
            this.btnConnect = new System.Windows.Forms.Button();
            this.gbSensors = new System.Windows.Forms.GroupBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.progressBarSoil = new System.Windows.Forms.ProgressBar();
            this.progressBarHumidity = new System.Windows.Forms.ProgressBar();
            this.progressBarTemp = new System.Windows.Forms.ProgressBar();
            this.lblSoilValue = new System.Windows.Forms.Label();
            this.lblHumidityValue = new System.Windows.Forms.Label();
            this.lblTempValue = new System.Windows.Forms.Label();
            this.lblSoil = new System.Windows.Forms.Label();
            this.lblHumidity = new System.Windows.Forms.Label();
            this.lblTemp = new System.Windows.Forms.Label();
            this.gbStatus = new System.Windows.Forms.GroupBox();
            this.pnlStatus = new System.Windows.Forms.Panel();
            this.lblStatus = new System.Windows.Forms.Label();
            this.gbLEDControl = new System.Windows.Forms.GroupBox();
            this.btnAutoMode = new System.Windows.Forms.Button();
            this.btnManualMode = new System.Windows.Forms.Button();
            this.chkAutoUpdate = new System.Windows.Forms.CheckBox();
            this.lblGreenValue = new System.Windows.Forms.Label();
            this.lblYellowValue = new System.Windows.Forms.Label();
            this.lblRedValue = new System.Windows.Forms.Label();
            this.lblGreen = new System.Windows.Forms.Label();
            this.lblYellow = new System.Windows.Forms.Label();
            this.lblRed = new System.Windows.Forms.Label();
            this.trackBarGreen = new System.Windows.Forms.TrackBar();
            this.trackBarYellow = new System.Windows.Forms.TrackBar();
            this.trackBarRed = new System.Windows.Forms.TrackBar();
            this.btnGreenOff = new System.Windows.Forms.Button();
            this.btnGreenOn = new System.Windows.Forms.Button();
            this.btnYellowOff = new System.Windows.Forms.Button();
            this.btnYellowOn = new System.Windows.Forms.Button();
            this.btnRedOff = new System.Windows.Forms.Button();
            this.btnRedOn = new System.Windows.Forms.Button();
            this.gbMood = new System.Windows.Forms.GroupBox();
            this.lblMood = new System.Windows.Forms.Label();
            this.gbConnection.SuspendLayout();
            this.gbSensors.SuspendLayout();
            this.gbStatus.SuspendLayout();
            this.gbLEDControl.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarRed)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarYellow)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarGreen)).BeginInit();
            this.gbMood.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("Arial", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.DarkGreen;
            this.lblTitle.Location = new System.Drawing.Point(12, 9);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(776, 40);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "SISTEMA DE MONITOREO DE HUERTO";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // gbConnection
            // 
            this.gbConnection.Controls.Add(this.btnRefreshPorts);
            this.gbConnection.Controls.Add(this.cmbPorts);
            this.gbConnection.Controls.Add(this.btnConnect);
            this.gbConnection.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbConnection.Location = new System.Drawing.Point(12, 62);
            this.gbConnection.Name = "gbConnection";
            this.gbConnection.Size = new System.Drawing.Size(776, 70);
            this.gbConnection.TabIndex = 1;
            this.gbConnection.TabStop = false;
            this.gbConnection.Text = "Conexión Arduino";
            // 
            // btnRefreshPorts
            // 
            this.btnRefreshPorts.Location = new System.Drawing.Point(460, 26);
            this.btnRefreshPorts.Name = "btnRefreshPorts";
            this.btnRefreshPorts.Size = new System.Drawing.Size(120, 27);
            this.btnRefreshPorts.TabIndex = 2;
            this.btnRefreshPorts.Text = "Actualizar Puertos";
            this.btnRefreshPorts.UseVisualStyleBackColor = true;
            this.btnRefreshPorts.Click += new System.EventHandler(this.btnRefreshPorts_Click);
            // 
            // cmbPorts
            // 
            this.cmbPorts.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPorts.FormattingEnabled = true;
            this.cmbPorts.Location = new System.Drawing.Point(20, 28);
            this.cmbPorts.Name = "cmbPorts";
            this.cmbPorts.Size = new System.Drawing.Size(200, 23);
            this.cmbPorts.TabIndex = 0;
            // 
            // btnConnect
            // 
            this.btnConnect.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnConnect.Location = new System.Drawing.Point(240, 26);
            this.btnConnect.Name = "btnConnect";
            this.btnConnect.Size = new System.Drawing.Size(200, 27);
            this.btnConnect.TabIndex = 1;
            this.btnConnect.Text = "Conectar";
            this.btnConnect.UseVisualStyleBackColor = true;
            this.btnConnect.Click += new System.EventHandler(this.btnConnect_Click);
            // 
            // gbSensors
            // 
            this.gbSensors.Controls.Add(this.label3);
            this.gbSensors.Controls.Add(this.label2);
            this.gbSensors.Controls.Add(this.label1);
            this.gbSensors.Controls.Add(this.progressBarSoil);
            this.gbSensors.Controls.Add(this.progressBarHumidity);
            this.gbSensors.Controls.Add(this.progressBarTemp);
            this.gbSensors.Controls.Add(this.lblSoilValue);
            this.gbSensors.Controls.Add(this.lblHumidityValue);
            this.gbSensors.Controls.Add(this.lblTempValue);
            this.gbSensors.Controls.Add(this.lblSoil);
            this.gbSensors.Controls.Add(this.lblHumidity);
            this.gbSensors.Controls.Add(this.lblTemp);
            this.gbSensors.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbSensors.Location = new System.Drawing.Point(12, 150);
            this.gbSensors.Name = "gbSensors";
            this.gbSensors.Size = new System.Drawing.Size(380, 220);
            this.gbSensors.TabIndex = 2;
            this.gbSensors.TabStop = false;
            this.gbSensors.Text = "Lecturas de Sensores";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(230, 87);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(15, 13);
            this.label3.TabIndex = 11;
            this.label3.Text = "%";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(230, 35);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(18, 13);
            this.label2.TabIndex = 10;
            this.label2.Text = "°C";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(230, 139);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(46, 13);
            this.label1.TabIndex = 9;
            this.label1.Text = "(0-1024)";
            // 
            // progressBarSoil
            // 
            this.progressBarSoil.Location = new System.Drawing.Point(20, 165);
            this.progressBarSoil.Name = "progressBarSoil";
            this.progressBarSoil.Size = new System.Drawing.Size(200, 23);
            this.progressBarSoil.TabIndex = 8;
            // 
            // progressBarHumidity
            // 
            this.progressBarHumidity.Location = new System.Drawing.Point(20, 105);
            this.progressBarHumidity.Name = "progressBarHumidity";
            this.progressBarHumidity.Size = new System.Drawing.Size(200, 23);
            this.progressBarHumidity.TabIndex = 7;
            // 
            // progressBarTemp
            // 
            this.progressBarTemp.Location = new System.Drawing.Point(20, 50);
            this.progressBarTemp.Name = "progressBarTemp";
            this.progressBarTemp.Size = new System.Drawing.Size(200, 23);
            this.progressBarTemp.TabIndex = 6;
            // 
            // lblSoilValue
            // 
            this.lblSoilValue.AutoSize = true;
            this.lblSoilValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSoilValue.Location = new System.Drawing.Point(140, 139);
            this.lblSoilValue.Name = "lblSoilValue";
            this.lblSoilValue.Size = new System.Drawing.Size(15, 15);
            this.lblSoilValue.TabIndex = 5;
            this.lblSoilValue.Text = "0";
            // 
            // lblHumidityValue
            // 
            this.lblHumidityValue.AutoSize = true;
            this.lblHumidityValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHumidityValue.Location = new System.Drawing.Point(170, 87);
            this.lblHumidityValue.Name = "lblHumidityValue";
            this.lblHumidityValue.Size = new System.Drawing.Size(39, 15);
            this.lblHumidityValue.TabIndex = 4;
            this.lblHumidityValue.Text = "0.0 %";
            // 
            // lblTempValue
            // 
            this.lblTempValue.AutoSize = true;
            this.lblTempValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTempValue.Location = new System.Drawing.Point(140, 35);
            this.lblTempValue.Name = "lblTempValue";
            this.lblTempValue.Size = new System.Drawing.Size(47, 15);
            this.lblTempValue.TabIndex = 3;
            this.lblTempValue.Text = "0.0 °C";
            // 
            // lblSoil
            // 
            this.lblSoil.AutoSize = true;
            this.lblSoil.Location = new System.Drawing.Point(20, 139);
            this.lblSoil.Name = "lblSoil";
            this.lblSoil.Size = new System.Drawing.Size(106, 15);
            this.lblSoil.TabIndex = 2;
            this.lblSoil.Text = "Humedad Suelo:";
            // 
            // lblHumidity
            // 
            this.lblHumidity.AutoSize = true;
            this.lblHumidity.Location = new System.Drawing.Point(20, 87);
            this.lblHumidity.Name = "lblHumidity";
            this.lblHumidity.Size = new System.Drawing.Size(129, 15);
            this.lblHumidity.TabIndex = 1;
            this.lblHumidity.Text = "Humedad Ambiente:";
            // 
            // lblTemp
            // 
            this.lblTemp.AutoSize = true;
            this.lblTemp.Location = new System.Drawing.Point(20, 35);
            this.lblTemp.Name = "lblTemp";
            this.lblTemp.Size = new System.Drawing.Size(82, 15);
            this.lblTemp.TabIndex = 0;
            this.lblTemp.Text = "Temperatura:";
            // 
            // gbStatus
            // 
            this.gbStatus.Controls.Add(this.pnlStatus);
            this.gbStatus.Controls.Add(this.lblStatus);
            this.gbStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbStatus.Location = new System.Drawing.Point(408, 150);
            this.gbStatus.Name = "gbStatus";
            this.gbStatus.Size = new System.Drawing.Size(380, 100);
            this.gbStatus.TabIndex = 3;
            this.gbStatus.TabStop = false;
            this.gbStatus.Text = "Estado del Huerto";
            // 
            // pnlStatus
            // 
            this.pnlStatus.BackColor = System.Drawing.Color.Gray;
            this.pnlStatus.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlStatus.Location = new System.Drawing.Point(20, 65);
            this.pnlStatus.Name = "pnlStatus";
            this.pnlStatus.Size = new System.Drawing.Size(340, 10);
            this.pnlStatus.TabIndex = 1;
            // 
            // lblStatus
            // 
            this.lblStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStatus.Location = new System.Drawing.Point(20, 25);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(340, 35);
            this.lblStatus.TabIndex = 0;
            this.lblStatus.Text = "DESCONECTADO";
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // gbLEDControl
            // 
            this.gbLEDControl.Controls.Add(this.btnAutoMode);
            this.gbLEDControl.Controls.Add(this.btnManualMode);
            this.gbLEDControl.Controls.Add(this.chkAutoUpdate);
            this.gbLEDControl.Controls.Add(this.lblGreenValue);
            this.gbLEDControl.Controls.Add(this.lblYellowValue);
            this.gbLEDControl.Controls.Add(this.lblRedValue);
            this.gbLEDControl.Controls.Add(this.lblGreen);
            this.gbLEDControl.Controls.Add(this.lblYellow);
            this.gbLEDControl.Controls.Add(this.lblRed);
            this.gbLEDControl.Controls.Add(this.trackBarGreen);
            this.gbLEDControl.Controls.Add(this.trackBarYellow);
            this.gbLEDControl.Controls.Add(this.trackBarRed);
            this.gbLEDControl.Controls.Add(this.btnGreenOff);
            this.gbLEDControl.Controls.Add(this.btnGreenOn);
            this.gbLEDControl.Controls.Add(this.btnYellowOff);
            this.gbLEDControl.Controls.Add(this.btnYellowOn);
            this.gbLEDControl.Controls.Add(this.btnRedOff);
            this.gbLEDControl.Controls.Add(this.btnRedOn);
            this.gbLEDControl.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbLEDControl.Location = new System.Drawing.Point(12, 390);
            this.gbLEDControl.Name = "gbLEDControl";
            this.gbLEDControl.Size = new System.Drawing.Size(776, 220);
            this.gbLEDControl.TabIndex = 4;
            this.gbLEDControl.TabStop = false;
            this.gbLEDControl.Text = "Control Manual de LEDs";
            // 
            // btnAutoMode
            // 
            this.btnAutoMode.Location = new System.Drawing.Point(600, 160);
            this.btnAutoMode.Name = "btnAutoMode";
            this.btnAutoMode.Size = new System.Drawing.Size(150, 35);
            this.btnAutoMode.TabIndex = 17;
            this.btnAutoMode.Text = "Modo Automático";
            this.btnAutoMode.UseVisualStyleBackColor = true;
            this.btnAutoMode.Click += new System.EventHandler(this.btnAutoMode_Click);
            // 
            // btnManualMode
            // 
            this.btnManualMode.Location = new System.Drawing.Point(600, 110);
            this.btnManualMode.Name = "btnManualMode";
            this.btnManualMode.Size = new System.Drawing.Size(150, 35);
            this.btnManualMode.TabIndex = 16;
            this.btnManualMode.Text = "Modo Manual";
            this.btnManualMode.UseVisualStyleBackColor = true;
            this.btnManualMode.Click += new System.EventHandler(this.btnManualMode_Click);
            // 
            // chkAutoUpdate
            // 
            this.chkAutoUpdate.AutoSize = true;
            this.chkAutoUpdate.Checked = true;
            this.chkAutoUpdate.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkAutoUpdate.Location = new System.Drawing.Point(20, 180);
            this.chkAutoUpdate.Name = "chkAutoUpdate";
            this.chkAutoUpdate.Size = new System.Drawing.Size(250, 19);
            this.chkAutoUpdate.TabIndex = 15;
            this.chkAutoUpdate.Text = "Actualizar automáticamente al mover barra";
            this.chkAutoUpdate.UseVisualStyleBackColor = true;
            // 
            // lblGreenValue
            // 
            this.lblGreenValue.AutoSize = true;
            this.lblGreenValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGreenValue.Location = new System.Drawing.Point(480, 135);
            this.lblGreenValue.Name = "lblGreenValue";
            this.lblGreenValue.Size = new System.Drawing.Size(15, 15);
            this.lblGreenValue.TabIndex = 14;
            this.lblGreenValue.Text = "0";
            // 
            // lblYellowValue
            // 
            this.lblYellowValue.AutoSize = true;
            this.lblYellowValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblYellowValue.Location = new System.Drawing.Point(480, 85);
            this.lblYellowValue.Name = "lblYellowValue";
            this.lblYellowValue.Size = new System.Drawing.Size(15, 15);
            this.lblYellowValue.TabIndex = 13;
            this.lblYellowValue.Text = "0";
            // 
            // lblRedValue
            // 
            this.lblRedValue.AutoSize = true;
            this.lblRedValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRedValue.Location = new System.Drawing.Point(480, 35);
            this.lblRedValue.Name = "lblRedValue";
            this.lblRedValue.Size = new System.Drawing.Size(15, 15);
            this.lblRedValue.TabIndex = 12;
            this.lblRedValue.Text = "0";
            // 
            // lblGreen
            // 
            this.lblGreen.AutoSize = true;
            this.lblGreen.Location = new System.Drawing.Point(20, 135);
            this.lblGreen.Name = "lblGreen";
            this.lblGreen.Size = new System.Drawing.Size(74, 15);
            this.lblGreen.TabIndex = 11;
            this.lblGreen.Text = "LED Verde:";
            // 
            // lblYellow
            // 
            this.lblYellow.AutoSize = true;
            this.lblYellow.Location = new System.Drawing.Point(20, 85);
            this.lblYellow.Name = "lblYellow";
            this.lblYellow.Size = new System.Drawing.Size(87, 15);
            this.lblYellow.TabIndex = 10;
            this.lblYellow.Text = "LED Amarillo:";
            // 
            // lblRed
            // 
            this.lblRed.AutoSize = true;
            this.lblRed.Location = new System.Drawing.Point(20, 35);
            this.lblRed.Name = "lblRed";
            this.lblRed.Size = new System.Drawing.Size(68, 15);
            this.lblRed.TabIndex = 9;
            this.lblRed.Text = "LED Rojo:";
            // 
            // trackBarGreen
            // 
            this.trackBarGreen.Location = new System.Drawing.Point(300, 130);
            this.trackBarGreen.Maximum = 255;
            this.trackBarGreen.Name = "trackBarGreen";
            this.trackBarGreen.Size = new System.Drawing.Size(170, 45);
            this.trackBarGreen.TabIndex = 8;
            this.trackBarGreen.TickFrequency = 32;
            this.trackBarGreen.Scroll += new System.EventHandler(this.trackBarGreen_Scroll);
            // 
            // trackBarYellow
            // 
            this.trackBarYellow.Location = new System.Drawing.Point(300, 80);
            this.trackBarYellow.Maximum = 255;
            this.trackBarYellow.Name = "trackBarYellow";
            this.trackBarYellow.Size = new System.Drawing.Size(170, 45);
            this.trackBarYellow.TabIndex = 7;
            this.trackBarYellow.TickFrequency = 32;
            this.trackBarYellow.Scroll += new System.EventHandler(this.trackBarYellow_Scroll);
            // 
            // trackBarRed
            // 
            this.trackBarRed.Location = new System.Drawing.Point(300, 30);
            this.trackBarRed.Maximum = 255;
            this.trackBarRed.Name = "trackBarRed";
            this.trackBarRed.Size = new System.Drawing.Size(170, 45);
            this.trackBarRed.TabIndex = 6;
            this.trackBarRed.TickFrequency = 32;
            this.trackBarRed.Scroll += new System.EventHandler(this.trackBarRed_Scroll);
            // 
            // btnGreenOff
            // 
            this.btnGreenOff.Location = new System.Drawing.Point(200, 130);
            this.btnGreenOff.Name = "btnGreenOff";
            this.btnGreenOff.Size = new System.Drawing.Size(80, 30);
            this.btnGreenOff.TabIndex = 5;
            this.btnGreenOff.Text = "OFF";
            this.btnGreenOff.UseVisualStyleBackColor = true;
            this.btnGreenOff.Click += new System.EventHandler(this.btnGreenOff_Click);
            // 
            // btnGreenOn
            // 
            this.btnGreenOn.BackColor = System.Drawing.Color.LightGreen;
            this.btnGreenOn.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGreenOn.Location = new System.Drawing.Point(110, 130);
            this.btnGreenOn.Name = "btnGreenOn";
            this.btnGreenOn.Size = new System.Drawing.Size(80, 30);
            this.btnGreenOn.TabIndex = 4;
            this.btnGreenOn.Text = "ON";
            this.btnGreenOn.UseVisualStyleBackColor = false;
            this.btnGreenOn.Click += new System.EventHandler(this.btnGreenOn_Click);
            // 
            // btnYellowOff
            // 
            this.btnYellowOff.Location = new System.Drawing.Point(200, 80);
            this.btnYellowOff.Name = "btnYellowOff";
            this.btnYellowOff.Size = new System.Drawing.Size(80, 30);
            this.btnYellowOff.TabIndex = 3;
            this.btnYellowOff.Text = "OFF";
            this.btnYellowOff.UseVisualStyleBackColor = true;
            this.btnYellowOff.Click += new System.EventHandler(this.btnYellowOff_Click);
            // 
            // btnYellowOn
            // 
            this.btnYellowOn.BackColor = System.Drawing.Color.LightYellow;
            this.btnYellowOn.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnYellowOn.Location = new System.Drawing.Point(110, 80);
            this.btnYellowOn.Name = "btnYellowOn";
            this.btnYellowOn.Size = new System.Drawing.Size(80, 30);
            this.btnYellowOn.TabIndex = 2;
            this.btnYellowOn.Text = "ON";
            this.btnYellowOn.UseVisualStyleBackColor = false;
            this.btnYellowOn.Click += new System.EventHandler(this.btnYellowOn_Click);
            // 
            // btnRedOff
            // 
            this.btnRedOff.Location = new System.Drawing.Point(200, 30);
            this.btnRedOff.Name = "btnRedOff";
            this.btnRedOff.Size = new System.Drawing.Size(80, 30);
            this.btnRedOff.TabIndex = 1;
            this.btnRedOff.Text = "OFF";
            this.btnRedOff.UseVisualStyleBackColor = true;
            this.btnRedOff.Click += new System.EventHandler(this.btnRedOff_Click);
            // 
            // btnRedOn
            // 
            this.btnRedOn.BackColor = System.Drawing.Color.LightCoral;
            this.btnRedOn.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRedOn.Location = new System.Drawing.Point(110, 30);
            this.btnRedOn.Name = "btnRedOn";
            this.btnRedOn.Size = new System.Drawing.Size(80, 30);
            this.btnRedOn.TabIndex = 0;
            this.btnRedOn.Text = "ON";
            this.btnRedOn.UseVisualStyleBackColor = false;
            this.btnRedOn.Click += new System.EventHandler(this.btnRedOn_Click);
            // 
            // gbMood
            // 
            this.gbMood.Controls.Add(this.lblMood);
            this.gbMood.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbMood.Location = new System.Drawing.Point(408, 270);
            this.gbMood.Name = "gbMood";
            this.gbMood.Size = new System.Drawing.Size(380, 100);
            this.gbMood.TabIndex = 5;
            this.gbMood.TabStop = false;
            this.gbMood.Text = "Estado de Ánimo";
            // 
            // lblMood
            // 
            this.lblMood.Font = new System.Drawing.Font("Arial", 48F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMood.Location = new System.Drawing.Point(20, 20);
            this.lblMood.Name = "lblMood";
            this.lblMood.Size = new System.Drawing.Size(340, 70);
            this.lblMood.TabIndex = 0;
            this.lblMood.Text = "㋡";
            this.lblMood.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(800, 630);
            this.Controls.Add(this.gbMood);
            this.Controls.Add(this.gbLEDControl);
            this.Controls.Add(this.gbStatus);
            this.Controls.Add(this.gbSensors);
            this.Controls.Add(this.gbConnection);
            this.Controls.Add(this.lblTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Monitoreo de Huerto - Arduino + C#";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
            this.gbConnection.ResumeLayout(false);
            this.gbSensors.ResumeLayout(false);
            this.gbSensors.PerformLayout();
            this.gbStatus.ResumeLayout(false);
            this.gbLEDControl.ResumeLayout(false);
            this.gbLEDControl.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarRed)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarYellow)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarGreen)).EndInit();
            this.gbMood.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.GroupBox gbConnection;
        private System.Windows.Forms.ComboBox cmbPorts;
        private System.Windows.Forms.Button btnConnect;
        private System.Windows.Forms.Button btnRefreshPorts;
        private System.Windows.Forms.GroupBox gbSensors;
        private System.Windows.Forms.ProgressBar progressBarSoil;
        private System.Windows.Forms.ProgressBar progressBarHumidity;
        private System.Windows.Forms.ProgressBar progressBarTemp;
        private System.Windows.Forms.Label lblSoilValue;
        private System.Windows.Forms.Label lblHumidityValue;
        private System.Windows.Forms.Label lblTempValue;
        private System.Windows.Forms.Label lblSoil;
        private System.Windows.Forms.Label lblHumidity;
        private System.Windows.Forms.Label lblTemp;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.GroupBox gbStatus;
        private System.Windows.Forms.Panel pnlStatus;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.GroupBox gbLEDControl;
        private System.Windows.Forms.Button btnRedOn;
        private System.Windows.Forms.Button btnRedOff;
        private System.Windows.Forms.Button btnYellowOn;
        private System.Windows.Forms.Button btnYellowOff;
        private System.Windows.Forms.Button btnGreenOn;
        private System.Windows.Forms.Button btnGreenOff;
        private System.Windows.Forms.TrackBar trackBarRed;
        private System.Windows.Forms.TrackBar trackBarYellow;
        private System.Windows.Forms.TrackBar trackBarGreen;
        private System.Windows.Forms.Label lblRed;
        private System.Windows.Forms.Label lblYellow;
        private System.Windows.Forms.Label lblGreen;
        private System.Windows.Forms.Label lblRedValue;
        private System.Windows.Forms.Label lblYellowValue;
        private System.Windows.Forms.Label lblGreenValue;
        private System.Windows.Forms.CheckBox chkAutoUpdate;
        private System.Windows.Forms.Button btnManualMode;
        private System.Windows.Forms.Button btnAutoMode;
        private System.Windows.Forms.GroupBox gbMood;
        private System.Windows.Forms.Label lblMood;
    }
}