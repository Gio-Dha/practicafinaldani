using System;
using System.Drawing;
using System.IO.Ports;
using System.Windows.Forms;
using System.Globalization;
using System.Text;

namespace HuertoMonitor
{
    public partial class Form1 : Form
    {
        private SerialPort arduinoPort;
        private bool isConnected = false;
        private float currentTemp = 0;
        private float currentHumidity = 0;
        private int currentSoilMoisture = 0;
        private string currentStatus = "Desconectado";
        private Color statusColor = Color.Gray;
        private int currentMood = 0;

        public Form1()
        {
            InitializeComponent();
            InitializeSerialPort();
            // No llamar UpdateMoodFace aquí - se llamará en Form1_Load
        }

        private void InitializeSerialPort()
        {
            arduinoPort = new SerialPort();
            arduinoPort.BaudRate = 9600;
            arduinoPort.Parity = Parity.None;
            arduinoPort.DataBits = 8;
            arduinoPort.StopBits = StopBits.One;
            arduinoPort.Handshake = Handshake.None;
            arduinoPort.Encoding = Encoding.UTF8;
            arduinoPort.NewLine = "\n";
            arduinoPort.ReadTimeout = 1000;
            arduinoPort.WriteTimeout = 500;
            arduinoPort.DataReceived += DataReceivedHandler;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Cargar puertos COM disponibles
            CargarPuertosCOM();

            // Inicializar controles
            UpdateMoodFace();
            UpdateStatus();
        }

        private void CargarPuertosCOM()
        {
            try
            {
                cmbPorts.Items.Clear();
                string[] ports = SerialPort.GetPortNames();
                cmbPorts.Items.AddRange(ports);

                if (ports.Length > 0)
                {
                    cmbPorts.SelectedIndex = 0;
                }
                else
                {
                    cmbPorts.Text = "No hay puertos disponibles";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar puertos COM: " + ex.Message,
                              "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnConnect_Click(object sender, EventArgs e)
        {
            if (!isConnected)
            {
                ConectarArduino();
            }
            else
            {
                DesconectarArduino();
            }
        }

        private void ConectarArduino()
        {
            try
            {
                if (string.IsNullOrEmpty(cmbPorts.Text) ||
                    cmbPorts.Text.Contains("No hay puertos"))
                {
                    MessageBox.Show("Selecciona un puerto COM válido",
                                  "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                arduinoPort.PortName = cmbPorts.Text;
                arduinoPort.Open();
                isConnected = true;

                // Actualizar interfaz
                btnConnect.Text = "Desconectar";
                cmbPorts.Enabled = false;
                currentStatus = "Conectado";
                statusColor = Color.Blue;
                UpdateStatus();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al conectar: " + ex.Message,
                              "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DesconectarArduino()
        {
            try
            {
                if (arduinoPort.IsOpen)
                {
                    // Apagar LEDs antes de desconectar
                    SendLEDCommand('R', 0);
                    SendLEDCommand('Y', 0);
                    SendLEDCommand('G', 0);
                    System.Threading.Thread.Sleep(100);

                    arduinoPort.Close();
                }

                isConnected = false;
                btnConnect.Text = "Conectar";
                cmbPorts.Enabled = true;
                currentStatus = "Desconectado";
                statusColor = Color.Gray;
                UpdateStatus();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al desconectar: " + ex.Message,
                              "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DataReceivedHandler(object sender, SerialDataReceivedEventArgs e)
        {
            try
            {
                string data = arduinoPort.ReadLine();
                if (!string.IsNullOrWhiteSpace(data))
                {
                    // Invocar en el hilo principal para actualizar UI
                    this.Invoke(new Action<string>(ProcessData), data.Trim());
                }
            }
            catch (Exception)
            {
                // Ignorar errores de lectura cuando se cierra el puerto
            }
        }

        private void ProcessData(string data)
        {
            try
            {
                if (data.StartsWith("DATA,"))
                {
                    string[] values = data.Split(',');
                    if (values.Length >= 4)
                    {
                        // Parsear datos con manejo de errores
                        if (float.TryParse(values[1], NumberStyles.Float,
                            CultureInfo.InvariantCulture, out float temp) &&
                            float.TryParse(values[2], NumberStyles.Float,
                            CultureInfo.InvariantCulture, out float humidity) &&
                            int.TryParse(values[3], out int soil))
                        {
                            currentTemp = temp;
                            currentHumidity = humidity;
                            currentSoilMoisture = soil;

                            // Actualizar interfaz
                            UpdateSensorReadings();
                            EvaluateConditions();
                            UpdateMoodFace();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error procesando datos: " + ex.Message);
            }
        }

        private void UpdateSensorReadings()
        {
            // Actualizar etiquetas de valores
            lblTempValue.Text = currentTemp.ToString("0.0") + " °C";
            lblHumidityValue.Text = currentHumidity.ToString("0.0") + " %";
            lblSoilValue.Text = currentSoilMoisture.ToString();

            // Actualizar barras de progreso (ajustando escalas)
            progressBarTemp.Value = (int)Math.Min(Math.Max(currentTemp, 0), 100);
            progressBarHumidity.Value = (int)Math.Min(Math.Max(currentHumidity, 0), 100);

            // Convertir humedad del suelo (0-1024) a porcentaje (0-100)
            int soilPercent = (int)Math.Min(Math.Max((currentSoilMoisture * 100) / 1024, 0), 100);
            progressBarSoil.Value = soilPercent;
        }

        private void EvaluateConditions()
        {
            int goodConditions = 0;

            // Verificar condiciones óptimas
            if (currentTemp >= 15 && currentTemp <= 30) goodConditions++;
            if (currentHumidity >= 40 && currentHumidity <= 70) goodConditions++;
            if (currentSoilMoisture >= 400 && currentSoilMoisture <= 800) goodConditions++;

            // Determinar estado general
            if (goodConditions == 3)
            {
                currentStatus = "ÓPTIMO";
                statusColor = Color.Green;
                currentMood = 1; // Feliz
            }
            else if (goodConditions >= 1)
            {
                currentStatus = "REGULAR";
                statusColor = Color.Orange;
                currentMood = 0; // Neutral
            }
            else
            {
                currentStatus = "CRÍTICO";
                statusColor = Color.Red;
                currentMood = 3; // Enojado
            }

            UpdateStatus();
        }

        private void UpdateStatus()
        {
            lblStatus.Text = currentStatus;
            lblStatus.ForeColor = statusColor;
            pnlStatus.BackColor = statusColor;
        }

        private void UpdateMoodFace()
        {
            // Verificar que el control existe antes de actualizar
            if (lblMood == null || lblMood.IsDisposed)
                return;

            switch (currentMood)
            {
                case 0: // Neutral
                    lblMood.Text = "㋡";
                    lblMood.ForeColor = Color.Blue;
                    break;
                case 1: // Feliz
                    lblMood.Text = "☺";
                    lblMood.ForeColor = Color.Green;
                    break;
                case 2: // Triste (no se usa actualmente, pero lo dejamos)
                    lblMood.Text = "☹";
                    lblMood.ForeColor = Color.Blue;
                    break;
                case 3: // Enojado
                    lblMood.Text = "☠";
                    lblMood.ForeColor = Color.Red;
                    break;
                default: // Por defecto neutral
                    lblMood.Text = "㋡";
                    lblMood.ForeColor = Color.Blue;
                    break;
            }
        }

        #region Control de LEDs

        private void btnRedOn_Click(object sender, EventArgs e)
        {
            SendLEDCommand('R', trackBarRed.Value);
        }

        private void btnRedOff_Click(object sender, EventArgs e)
        {
            SendLEDCommand('R', 0);
        }

        private void btnYellowOn_Click(object sender, EventArgs e)
        {
            SendLEDCommand('Y', trackBarYellow.Value);
        }

        private void btnYellowOff_Click(object sender, EventArgs e)
        {
            SendLEDCommand('Y', 0);
        }

        private void btnGreenOn_Click(object sender, EventArgs e)
        {
            SendLEDCommand('G', trackBarGreen.Value);
        }

        private void btnGreenOff_Click(object sender, EventArgs e)
        {
            SendLEDCommand('G', 0);
        }

        private void trackBarRed_Scroll(object sender, EventArgs e)
        {
            lblRedValue.Text = trackBarRed.Value.ToString();
            if (isConnected && chkAutoUpdate.Checked)
            {
                SendLEDCommand('R', trackBarRed.Value);
            }
        }

        private void trackBarYellow_Scroll(object sender, EventArgs e)
        {
            lblYellowValue.Text = trackBarYellow.Value.ToString();
            if (isConnected && chkAutoUpdate.Checked)
            {
                SendLEDCommand('Y', trackBarYellow.Value);
            }
        }

        private void trackBarGreen_Scroll(object sender, EventArgs e)
        {
            lblGreenValue.Text = trackBarGreen.Value.ToString();
            if (isConnected && chkAutoUpdate.Checked)
            {
                SendLEDCommand('G', trackBarGreen.Value);
            }
        }

        private void SendLEDCommand(char color, int value)
        {
            if (isConnected && arduinoPort != null && arduinoPort.IsOpen)
            {
                try
                {
                    // Limitar valor entre 0-255
                    value = Math.Max(0, Math.Min(value, 255));

                    // Enviar comando al Arduino
                    string command = $"LED,{color},{value}";
                    arduinoPort.WriteLine(command);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al enviar comando LED: " + ex.Message,
                                  "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        #endregion

        #region Modos de operación

        private void btnManualMode_Click(object sender, EventArgs e)
        {
            if (isConnected)
            {
                try
                {
                    arduinoPort.WriteLine("MODE,1");
                    currentStatus = "MODO MANUAL";
                    statusColor = Color.Purple;
                    UpdateStatus();
                    currentMood = 0;
                    UpdateMoodFace();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al cambiar a modo manual: " + ex.Message,
                                  "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnAutoMode_Click(object sender, EventArgs e)
        {
            if (isConnected)
            {
                try
                {
                    arduinoPort.WriteLine("MODE,0");
                    currentStatus = "MODO AUTOMÁTICO";
                    statusColor = Color.Blue;
                    UpdateStatus();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al cambiar a modo automático: " + ex.Message,
                                  "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        #endregion

        #region Métodos auxiliares

        private void btnRefreshPorts_Click(object sender, EventArgs e)
        {
            CargarPuertosCOM();
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            // Asegurarse de cerrar el puerto serial al salir
            if (isConnected && arduinoPort != null && arduinoPort.IsOpen)
            {
                try
                {
                    DesconectarArduino();
                }
                catch
                {
                    // Ignorar errores al cerrar
                }
            }
        }

        #endregion
    }
}