using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.IO.Ports;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace Arayüz_hareket
{
    public partial class Form1 : Form
    {

        private Dictionary<int, bool> ledDurumlari = new Dictionary<int, bool>();
        private Dictionary<int, Button> ledButonlar = new Dictionary<int, Button>();
        private bool grafiğiBoyutlandir = false;
        private Point öncekiFareKonumu;
        private const int tutmaMesafesi = 10;
        private StringBuilder gelenVeriBuffer = new StringBuilder();
        SerialPort serialPort = new SerialPort();

        public Form1()
        {
            InitializeComponent();
            LoadPorts(); // Form açılırken portları yükle
            serialPort.DataReceived += SerialPort_DataReceived;
            sonucChart.MouseDown += Chart_MouseDown;
            sonucChart.MouseMove += Chart_MouseMove;
            sonucChart.MouseUp += Chart_MouseUp;

            var ca = sonucChart.ChartAreas[0];
            ca.AxisX.ScrollBar.Enabled = false;
            ca.AxisY.ScrollBar.Enabled = false;

            // Başlangıçta görünüm tam açılsın
            ca.AxisX.ScaleView.ZoomReset();
            ca.AxisY.ScaleView.ZoomReset();

            ca.AxisX.Interval = 1;
            ca.AxisY.Interval = 10;  // Burayı 10 yaptık

            ca.AxisX.LabelStyle.Format = "0";
            ca.AxisY.LabelStyle.Format = "0";

            // Kullanıcının grafikte seçim ve zoom yapabilmesi için
            ca.CursorX.IsUserEnabled = true;
            ca.CursorX.IsUserSelectionEnabled = true;
            ca.CursorY.IsUserEnabled = true;
            ca.CursorY.IsUserSelectionEnabled = true;

            // Fare tekerleği ile zoom yapmak için event bağla
            sonucChart.MouseWheel += sonucChart_MouseWheel;
        }


        private int zoomLevel = 0;

        private void sonucChart_MouseWheel(object sender, MouseEventArgs e)
        {
            var ca = sonucChart.ChartAreas[0];

            try
            {
                double xCenter = ca.AxisX.PixelPositionToValue(e.Location.X);
                double yCenter = ca.AxisY.PixelPositionToValue(e.Location.Y);

                int rangeX, rangeY;

                if (zoomLevel == 0)
                {
                    rangeX = (int)(ca.AxisX.Maximum - ca.AxisX.Minimum);
                    rangeY = (int)(ca.AxisY.Maximum - ca.AxisY.Minimum);
                }
                else
                {
                    rangeX = (int)(ca.AxisX.ScaleView.ViewMaximum - ca.AxisX.ScaleView.ViewMinimum);
                    rangeY = (int)(ca.AxisY.ScaleView.ViewMaximum - ca.AxisY.ScaleView.ViewMinimum);
                }

                if (e.Delta > 0) // Zoom in
                {
                    zoomLevel++;
                    if (zoomLevel > 10) zoomLevel = 10;

                    rangeX = Math.Max(2, rangeX - 2);
                    rangeY = Math.Max(2, rangeY - 2);

                    ca.AxisY.Interval = Double.NaN; // Zoom sırasında otomatik aralık
                }
                else if (e.Delta < 0) // Zoom out
                {
                    zoomLevel--;
                    if (zoomLevel <= 0)
                    {
                        zoomLevel = 0;
                        ca.AxisX.ScaleView.ZoomReset();
                        ca.AxisY.ScaleView.ZoomReset();

                        ca.AxisY.Interval = 10;  // Zoom sıfırlanınca tekrar 10 aralık
                        return;
                    }

                    rangeX += 2;
                    rangeY += 2;

                    ca.AxisY.Interval = Double.NaN; // Zoom sırasında otomatik aralık
                }

                int newXmin = (int)xCenter - rangeX / 2;
                int newXmax = newXmin + rangeX;
                int newYmin = (int)yCenter - rangeY / 2;
                int newYmax = newYmin + rangeY;

                // Alt sınır kontrolü
                if (newXmin < ca.AxisX.Minimum) newXmin = (int)ca.AxisX.Minimum;
                if (newYmin < ca.AxisY.Minimum) newYmin = (int)ca.AxisY.Minimum;

                // Üst sınır kontrolü
                if (newXmax > ca.AxisX.Maximum) newXmax = (int)ca.AxisX.Maximum;
                if (newYmax > ca.AxisY.Maximum) newYmax = (int)ca.AxisY.Maximum;

                ca.AxisX.ScaleView.Zoom(newXmin, newXmax);
                ca.AxisY.ScaleView.Zoom(newYmin, newYmax);
            }
            catch
            {
                // Hataları sessizce yut
            }
        }


        private void Chart_MouseDown(object sender, MouseEventArgs e)
        {
            // Sağ alt köşeye yakınsa sürüklemeyi başlat
            if (e.X >= sonucChart.Width - tutmaMesafesi && e.Y >= sonucChart.Height - tutmaMesafesi)
            {
                grafiğiBoyutlandir = true;
                öncekiFareKonumu = e.Location;
                sonucChart.Cursor = Cursors.SizeNWSE;
            }
        }

        private void Chart_MouseMove(object sender, MouseEventArgs e)
        {
            if (grafiğiBoyutlandir)
            {
                int farkX = e.X - öncekiFareKonumu.X;
                int farkY = e.Y - öncekiFareKonumu.Y;

                sonucChart.Width += farkX;
                sonucChart.Height += farkY;

                öncekiFareKonumu = e.Location;
            }
            else
            {
                // Sağ alt köşeye yakınsa imleci değiştir
                if (e.X >= sonucChart.Width - tutmaMesafesi && e.Y >= sonucChart.Height - tutmaMesafesi)
                    sonucChart.Cursor = Cursors.SizeNWSE;
                else
                    sonucChart.Cursor = Cursors.Default;
            }
        }

        private void Chart_MouseUp(object sender, MouseEventArgs e)
        {
            grafiğiBoyutlandir = false;
            sonucChart.Cursor = Cursors.Default;
        }

        private int veriSayaci = 1;  // Form seviyesinde, sınıf içinde

        private void SerialPort_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            SerialPort sp = (SerialPort)sender;
            string data = sp.ReadExisting();  // Gelen parçalı veri

            gelenVeriBuffer.Append(data);  // Veriyi biriktir

            while (gelenVeriBuffer.ToString().Contains("\n"))
            {
                string bufferString = gelenVeriBuffer.ToString();
                int index = bufferString.IndexOf('\n');
                string tamVeri = bufferString.Substring(0, index).Trim();

                gelenVeriBuffer.Remove(0, index + 1);

                this.Invoke(new Action(() =>
                {
                    // Numara ve veri beraber yazılıyor
                    sonucTextBox.AppendText($"{veriSayaci}) {tamVeri}{Environment.NewLine}");
                    veriSayaci++;

                    if (double.TryParse(tamVeri.Replace(',', '.'), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out double deger))
                    {
                        sonucChart.Series[0].Points.AddY(deger);
                    }
                }));
            }
        }


        private void LoadPorts()
        {
            portlarToolStripMenuItem.DropDownItems.Clear();
            string[] ports = SerialPort.GetPortNames();
            foreach (string port in ports)
            {
                ToolStripMenuItem item = new ToolStripMenuItem(port);
                item.Click += ToolStripMenuItem_Click;
                portlarToolStripMenuItem.DropDownItems.Add(item);
            }
        }
        private void ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ToolStripMenuItem toolStripPort = sender as ToolStripMenuItem;
            if (toolStripPort == null) return;

            if (!serialPort.IsOpen)
            {
                try
                {
                    serialPort.PortName = toolStripPort.Text;
                    serialPort.BaudRate = 9600;
                    serialPort.DataReceived += SerialPort_DataReceived;
                    serialPort.Open();
                    toolStripPort.Checked = true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Hata: " + ex.Message);
                }
            }
            else
            {
                try
                {
                    serialPort.Close();
                    toolStripPort.Checked = false;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Hata: " + ex.Message);
                }
            }
        }

        private void veriEkranıToolStripMenuItem_Click(object sender, EventArgs e)
        {
            sonucTextBox.Visible = !sonucTextBox.Visible;
            sonucLabel.Visible = !sonucLabel.Visible;
            sonucChart.Visible = !sonucChart.Visible;
            btnBaslat.Visible = !btnBaslat.Visible;
            btnDurdur.Visible = !btnDurdur.Visible;
            btnSifirla.Visible = !btnSifirla.Visible;
            kydtChartBtn.Visible = !kydtChartBtn.Visible;
            kydtTextBtn.Visible = !kydtTextBtn.Visible;
            baglanmaButonu.Visible = !baglanmaButonu.Visible;
        }

        private void btnBaslat_Click(object sender, EventArgs e)
        {
            if (serialPort.IsOpen)
            {
                serialPort.Write("1"); // Arduino'ya başlat komutu gönder
            }
        }

        private void btnDurdur_Click(object sender, EventArgs e)
        {
            if (serialPort.IsOpen)
            {
                serialPort.Write("0"); // Arduino'ya durdur komutu gönder
            }
        }

        private void btnSifirla_Click(object sender, EventArgs e)
        {
            sonucTextBox.Clear();
            sonucChart.Series[0].Points.Clear();
            veriSayaci = 1;

            if (serialPort.IsOpen)
            {
                serialPort.Write("0"); // Ölçüm durdurulsun
            }
        }

        private void kydtTextBtn_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "Text files (*.txt)|*.txt";
            saveFileDialog.Title = "Verileri Kaydet";
            saveFileDialog.FileName = "veriler.txt";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                File.WriteAllText(saveFileDialog.FileName, sonucTextBox.Text);
                MessageBox.Show("Veriler başarıyla kaydedildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void kydtChartBtn_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "PNG Image|*.png";
            saveFileDialog.Title = "Grafiği Kaydet";
            saveFileDialog.FileName = "grafik.png";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                sonucChart.SaveImage(saveFileDialog.FileName, System.Windows.Forms.DataVisualization.Charting.ChartImageFormat.Png);
                MessageBox.Show("Grafik başarıyla kaydedildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void koduYükleToolStripMenuItem_Click(object sender, EventArgs e)

        {
            if (serialPort.IsOpen)
            {
                // Port açık değilse, ilk bulunan COM portuna tıkla
                foreach (ToolStripMenuItem item in portlarToolStripMenuItem.DropDownItems)
                {
                    if (item.Text.StartsWith("COM", StringComparison.OrdinalIgnoreCase))
                    {
                        item.PerformClick(); // Sanki kullanıcı tıklamış gibi çalışır
                        break; // İlk bulunan COM'a tıkla ve çık
                    }
                }
            }
            string arduinoKodu = @"
#define PIN_TRIG 3
#define PIN_ECHO 2
bool veriGonder = false; 
void setup() {
    Serial.begin(9600);
    pinMode(PIN_TRIG, OUTPUT);
    pinMode(PIN_ECHO, INPUT);
}
void loop() {
    if (Serial.available()) {
        char komut = Serial.read();
        if (komut == '1') {
            veriGonder = true;
        } else if (komut == '0') {
            veriGonder = false;
        }
    }
    if (veriGonder) {
        digitalWrite(PIN_TRIG, HIGH);
        delayMicroseconds(10);
        digitalWrite(PIN_TRIG, LOW);
        float duration = pulseIn(PIN_ECHO, HIGH);
        Serial.println(duration / 58); 
        delay(1000); 
    }
}
            "; // Hareket sensörü arduino kodu burada

            // Geçici klasöre yaz
            string tempFolder = Path.Combine(Path.GetTempPath(), "Hareket_Sensoru");
            Directory.CreateDirectory(tempFolder);

            string inoDosyaYolu = Path.Combine(tempFolder, "Hareket_Sensoru.ino");
            File.WriteAllText(inoDosyaYolu, arduinoKodu);

            try
            { // Arduino IDE penceresi aktif değilse, odaklanman gerekebilir (gelişmiş)
                Process arduinoProcess = Process.Start(inoDosyaYolu);


                Thread.Sleep(6000); // 3 saniye bekle (gerekirse artırabilirsin)     // Arduino IDE açılması için bekle



                // Ctrl+U kısayolunu gönder (Yükle komutu)
                SendKeys.SendWait("^u");                  // Ctrl+U kısayolunu gönder (Yükle komutu)
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }// Hareket Kodu

        private void veriEkranıToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            sonucTextBox.Visible = !sonucTextBox.Visible;
            sonucLabel.Visible = !sonucLabel.Visible;
            sonucChart.Visible = !sonucChart.Visible;
            btnBaslat.Visible = !btnBaslat.Visible;
            btnDurdur.Visible = !btnDurdur.Visible;
            btnSifirla.Visible = !btnSifirla.Visible;
            kydtChartBtn.Visible = !kydtChartBtn.Visible;
            kydtTextBtn.Visible = !kydtTextBtn.Visible;
            baglanmaButonu.Visible = !baglanmaButonu.Visible;
        }

        private void scklkKoduYükleToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            if (serialPort.IsOpen)
            {
                // Port açık değilse, ilk bulunan COM portuna tıkla
                foreach (ToolStripMenuItem item in portlarToolStripMenuItem.DropDownItems)
                {
                    if (item.Text.StartsWith("COM", StringComparison.OrdinalIgnoreCase))
                    {
                        item.PerformClick(); // Sanki kullanıcı tıklamış gibi çalışır
                        break; // İlk bulunan COM'a tıkla ve çık
                    }
                }
            }
            string scklkArduinoKodu = @"
const int sensorPin = A0;
bool veriGonder = false;
void setup() {
    Serial.begin(9600); 
}
void loop() {
    if (Serial.available()) {
        char komut = Serial.read();
        if (komut == '1') {
            veriGonder = true;
        } else if (komut == '0') {
            veriGonder = false;
        }
    }
    if (veriGonder){
        int sensorValue = analogRead(sensorPin); 
        float voltage = sensorValue * (5.0 / 1023.0);
        float temperatureC = voltage * 100.0;    
        Serial.println(temperatureC);
        delay(1000);
    }
}
             ";
            string tempFolder = Path.Combine(Path.GetTempPath(), "Sicaklik_Sensoru");
            Directory.CreateDirectory(tempFolder);

            string inoDosyaYolu = Path.Combine(tempFolder, "Sicaklik_Sensoru.ino");
            File.WriteAllText(inoDosyaYolu, scklkArduinoKodu);

            try
            {
                Process arduinoProcess = Process.Start(inoDosyaYolu);

                // Arduino IDE açılması için bekle
                Thread.Sleep(6000); // 3 saniye bekle (gerekirse artırabilirsin)

                // Arduino IDE penceresi aktif değilse, odaklanman gerekebilir (gelişmiş)

                // Ctrl+U kısayolunu gönder (Yükle komutu)
                SendKeys.SendWait("^u");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        } //Sıcaklık Kodu

        private void veriEkranıToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            sonucTextBox.Visible = !sonucTextBox.Visible;
            sonucLabel.Visible = !sonucLabel.Visible;
            sonucChart.Visible = !sonucChart.Visible;
            btnBaslat.Visible = !btnBaslat.Visible;
            btnDurdur.Visible = !btnDurdur.Visible;
            btnSifirla.Visible = !btnSifirla.Visible;
            kydtChartBtn.Visible = !kydtChartBtn.Visible;
            kydtTextBtn.Visible = !kydtTextBtn.Visible;
            baglanmaButonu.Visible = !baglanmaButonu.Visible;
        }

        private void koduYükleToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            if (serialPort.IsOpen)
            {
                foreach (ToolStripMenuItem item in portlarToolStripMenuItem.DropDownItems)
                {
                    if (item.Text.StartsWith("COM", StringComparison.OrdinalIgnoreCase))
                    {
                        item.PerformClick(); // Sanki kullanıcı tıklamış gibi çalışır
                        break; // İlk bulunan COM'a tıkla ve çık
                    }
                }
            }
            string isikArduinoKodu = @"const int ldr=A1;
bool veriGonder = false;
void setup() {
  Serial.begin(9600);
}
void loop() {
  if (Serial.available()) {
    char komut = Serial.read();
    if (komut == '1') {
      veriGonder = true;
    } else if (komut == '0') {
      veriGonder = false;
    }
  }
  float deger=analogRead(ldr);
  if(veriGonder){
    Serial.println(deger);
  }
  delay(2000);
}
             ";
            string tempFolder = Path.Combine(Path.GetTempPath(), "Isik");
            Directory.CreateDirectory(tempFolder);

            string inoDosyaYolu = Path.Combine(tempFolder, "Isik.ino");
            File.WriteAllText(inoDosyaYolu, isikArduinoKodu);

            try
            {
                Process arduinoProcess = Process.Start(inoDosyaYolu);

                // Arduino IDE açılması için bekle
                Thread.Sleep(6000); // 3 saniye bekle (gerekirse artırabilirsin)

                // Arduino IDE penceresi aktif değilse, odaklanman gerekebilir (gelişmiş)

                // Ctrl+U kısayolunu gönder (Yükle komutu)
                SendKeys.SendWait("^u");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        } // Işık kodu

        private void yeniİnoAçToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (serialPort.IsOpen)
            {
                // Port açık değilse, ilk bulunan COM portuna tıkla
                foreach (ToolStripMenuItem item in portlarToolStripMenuItem.DropDownItems)
                {
                    if (item.Text.StartsWith("COM", StringComparison.OrdinalIgnoreCase))
                    {
                        item.PerformClick(); // Sanki kullanıcı tıklamış gibi çalışır
                        break; // İlk bulunan COM'a tıkla ve çık
                    }
                }
            }
            string yeniArduinoKodu = @"
void setup() {
//Yeni bir dosya açtınız. Farklı kaydetmeyi Unutmayınız.
}
void loop() {
//Yeni bir dosya açtınız. Farklı kaydetmeyi Unutmayınız.
}
            ";
            string tempFolder = Path.Combine(Path.GetTempPath(), "Yeni_Dosya");
            Directory.CreateDirectory(tempFolder);

            string inoDosyaYolu = Path.Combine(tempFolder, "Yeni_Dosya.ino");
            File.WriteAllText(inoDosyaYolu, yeniArduinoKodu);

            try
            {
                // Arduino IDE ile açmak için sadece dosya yeterli
                System.Diagnostics.Process.Start(inoDosyaYolu);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        private void hazırAçToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (serialPort.IsOpen)
            {
                foreach (ToolStripMenuItem item in portlarToolStripMenuItem.DropDownItems)
                {
                    if (item.Text.StartsWith("COM", StringComparison.OrdinalIgnoreCase))
                    {
                        item.PerformClick(); // Sanki kullanıcı tıklamış gibi çalışır
                        break; // İlk bulunan COM'a tıkla ve çık
                    }
                }
            }
            OpenFileDialog dosyaSecici = new OpenFileDialog();
            dosyaSecici.Filter = "Arduino Dosyaları (*.ino)|*.ino";
            dosyaSecici.Title = "Bir .ino dosyası seçin";

            if (dosyaSecici.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    System.Diagnostics.Process.Start(dosyaSecici.FileName);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Dosya açılamadı: " + ex.Message);
                }
            }
        }

        private void veriEkranıToolStripMenuItem3_Click(object sender, EventArgs e)
        {
            sonucTextBox.Visible = !sonucTextBox.Visible;
            sonucLabel.Visible = !sonucLabel.Visible;
            sonucChart.Visible = !sonucChart.Visible;
            btnBaslat.Visible = !btnBaslat.Visible;
            btnDurdur.Visible = !btnDurdur.Visible;
            btnSifirla.Visible = !btnSifirla.Visible;
            kydtChartBtn.Visible = !kydtChartBtn.Visible;
            kydtTextBtn.Visible = !kydtTextBtn.Visible;
            baglanmaButonu.Visible = !baglanmaButonu.Visible;
        } // Araçlardaki

        private void Form1_Load(object sender, EventArgs e)
        {
            var ca = sonucChart.ChartAreas[0];
            ca.AxisX.ScrollBar.Enabled = false;
            ca.AxisY.ScrollBar.Enabled = false;

            // Başlangıçta görünüm tam açılsın
            ca.AxisX.ScaleView.ZoomReset();
            ca.AxisY.ScaleView.ZoomReset();

            ca.AxisX.Interval = 1;
            ca.AxisY.Interval = 1;

            ca.AxisX.LabelStyle.Format = "0";
            ca.AxisY.LabelStyle.Format = "0";

        }

        private void baglanmaButonu_Click(object sender, EventArgs e)
        {
            if (serialPort.IsOpen)
            {
                baglanmaButonu.BackColor = Color.Green;
                baglanmaButonu.Text = "Bağlan";
                foreach (ToolStripMenuItem item in portlarToolStripMenuItem.DropDownItems)
                {
                    if (item.Text.StartsWith("COM", StringComparison.OrdinalIgnoreCase))
                    {
                        item.PerformClick(); // Sanki kullanıcı tıklamış gibi çalışır
                        break; // İlk bulunan COM'a tıkla ve çık
                    }
                }
            }
            else
            {
                baglanmaButonu.BackColor = Color.Red;
                baglanmaButonu.Text = "Bağlantıyı Kes";
                foreach (ToolStripMenuItem item in portlarToolStripMenuItem.DropDownItems)
                {
                    if (item.Text.StartsWith("COM", StringComparison.OrdinalIgnoreCase))
                    {
                        item.PerformClick(); // Sanki kullanıcı tıklamış gibi çalışır
                        break; // İlk bulunan COM'a tıkla ve çık
                    }
                }
            }
        }

        private void metinKutusuToolStripMenuItem_Click(object sender, EventArgs e)
        {
            lcdTextBox.Visible = !lcdTextBox.Visible;
            lcdBtn.Visible = !lcdBtn.Visible;
            lcdKodBtn.Visible = !lcdKodBtn.Visible;
            baglanmaButonu.Visible = !baglanmaButonu.Visible;
        }

        private void lcdBtn_Click(object sender, EventArgs e)
        {
            if (serialPort.IsOpen)
            {
                string[] satirlar = lcdTextBox.Lines;

                string satir1 = satirlar.Length > 0 ? satirlar[0] : "";
                string satir2 = satirlar.Length > 1 ? satirlar[1] : "";

                // Her satır maksimum 16 karakter olabilir
                if (satir1.Length > 16 || satir2.Length > 16)
                {
                    MessageBox.Show("Her satır en fazla 16 karakter olabilir.");
                    return;
                }

                string mesaj = $"{satir1}|{satir2}";
                serialPort.WriteLine(mesaj); // \n ile biter
            }
            else
            {
                MessageBox.Show("Bağlantı açık değil. Önce seri portu açın.");
            }
        }

        private void lcdKodBtn_Click(object sender, EventArgs e)
        {
            if (serialPort.IsOpen)
            {
                // Port açık değilse, ilk bulunan COM portuna tıkla
                foreach (ToolStripMenuItem item in portlarToolStripMenuItem.DropDownItems)
                {
                    if (item.Text.StartsWith("COM", StringComparison.OrdinalIgnoreCase))
                    {
                        item.PerformClick(); // Sanki kullanıcı tıklamış gibi çalışır
                        break; // İlk bulunan COM'a tıkla ve çık
                    }
                }
            }
            string lcdArduinoKodu = @"
#include <Wire.h>
#include <LiquidCrystal.h>

LiquidCrystal lcd(12, 11, 10, 9, 8, 7);
String gelenMesaj = """";

void setup() {
  lcd.begin(16, 2);
  lcd.setCursor(0, 0);
  lcd.print(""Hazir..."");
  Serial.begin(9600);
}

void loop() {
  while (Serial.available() > 0) {
    char karakter = Serial.read();

    if (karakter == '\n') {
      lcd.clear();
      
      int ayiriciIndex = gelenMesaj.indexOf('|');
      if (ayiriciIndex != -1) {
        String satir1 = gelenMesaj.substring(0, ayiriciIndex);
        String satir2 = gelenMesaj.substring(ayiriciIndex + 1);
        
        lcd.setCursor(0, 0);
        lcd.print(satir1);
        
        lcd.setCursor(0, 1);
        lcd.print(satir2);
      } else {
        lcd.setCursor(0, 0);
        lcd.print(gelenMesaj);
      }

      gelenMesaj = """";
    } else {
      gelenMesaj += karakter;
    }
  }
}
";
            string tempFolder = Path.Combine(Path.GetTempPath(), "Lcd_Kod");
            Directory.CreateDirectory(tempFolder);

            string inoDosyaYolu = Path.Combine(tempFolder, "Lcd_Kod.ino");
            File.WriteAllText(inoDosyaYolu, lcdArduinoKodu);

            try
            {
                Process arduinoProcess = Process.Start(inoDosyaYolu);

                // Arduino IDE açılması için bekle
                Thread.Sleep(6000); // 3 saniye bekle (gerekirse artırabilirsin)

                // Arduino IDE penceresi aktif değilse, odaklanman gerekebilir (gelişmiş)

                // Ctrl+U kısayolunu gönder (Yükle komutu)
                SendKeys.SendWait("^u");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        private void butonEkleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            pinTextBox.Visible = !pinTextBox.Visible;
            GonderLedBtn.Visible = !GonderLedBtn.Visible;
            SilLedBtn.Visible = !SilLedBtn.Visible;
            baglanmaButonu.Visible = !baglanmaButonu.Visible;
        }

        private void LedButon_Click(object sender, EventArgs e)
        {
            if (!serialPort.IsOpen)
            {
                MessageBox.Show("Seri port açık değil!");
                return;
            }

            Button btn = sender as Button;
            int pin = (int)btn.Tag;

            ledDurumlari[pin] = !ledDurumlari[pin];

            if (ledDurumlari[pin])
            {
                btn.Text = $"LED {pin} AÇIK";
                serialPort.Write($"{pin}:1\n");
            }
            else
            {
                btn.Text = $"LED {pin} KAPALI";
                serialPort.Write($"{pin}:0\n");
            }
        }

        private void GonderLedBtn_Click(object sender, EventArgs e)
        {
            string girilen = pinTextBox.Text.Trim();

            if (!int.TryParse(girilen, out int pin))
            {
                MessageBox.Show("Lütfen geçerli bir pin numarası girin.");
                return;
            }

            // Eğer buton daha önce eklenmemişse, oluştur
            if (!ledButonlar.ContainsKey(pin))
            {
                ledDurumlari[pin] = false;

                Button ledBtn = new Button();
                ledBtn.Text = $"LED {pin} KAPALI";
                ledBtn.Size = new Size(120, 40);
                // Sağ tarafa kaydırıyoruz:
                ledBtn.Location = new Point(this.ClientSize.Width - 150, 60 + ledButonlar.Count * 50);
                ledBtn.Tag = pin;
                ledBtn.Click += LedButon_Click;

                this.Controls.Add(ledBtn);
                ledButonlar[pin] = ledBtn;
            }
            else
            {
                MessageBox.Show($"{pin} pinine ait bir buton zaten var.");
            }
        }

        private void SilLedBtn_Click(object sender, EventArgs e)
        {
            string girilen = pinTextBox.Text.Trim();

            if (string.IsNullOrEmpty(girilen))
            {
                // TextBox boşsa, tüm butonları sil
                foreach (var btn in ledButonlar.Values)
                {
                    this.Controls.Remove(btn);
                    btn.Dispose();
                }
                ledButonlar.Clear();
                ledDurumlari.Clear();

                MessageBox.Show("Tüm LED butonları silindi.");
            }
            else
            {
                // TextBox'ta sayı varsa sadece o pinin butonunu sil
                if (!int.TryParse(girilen, out int pin))
                {
                    MessageBox.Show("Lütfen geçerli bir pin numarası girin.");
                    return;
                }

                if (ledButonlar.ContainsKey(pin))
                {
                    Button btn = ledButonlar[pin];
                    this.Controls.Remove(btn);
                    btn.Dispose();

                    ledButonlar.Remove(pin);
                    ledDurumlari.Remove(pin);

                    MessageBox.Show($"{pin} pinine ait LED butonu silindi.");
                }
                else
                {
                    MessageBox.Show($"{pin} pinine ait LED butonu bulunamadı.");
                }
            }
        }

        private void koduYükleToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            if (serialPort.IsOpen)
            {
                // Port açık değilse, ilk bulunan COM portuna tıkla
                foreach (ToolStripMenuItem item in portlarToolStripMenuItem.DropDownItems)
                {
                    if (item.Text.StartsWith("COM", StringComparison.OrdinalIgnoreCase))
                    {
                        item.PerformClick(); // Sanki kullanıcı tıklamış gibi çalışır
                        break; // İlk bulunan COM'a tıkla ve çık
                    }
                }
            }
            string arduinoKodu = @"
void setup() {
  Serial.begin(9600);
  for (int i = 2; i <= 13; i++) {
    pinMode(i, OUTPUT);
    digitalWrite(i, LOW);
  }
}

void loop() {
  if (Serial.available()) {
    String komut = Serial.readStringUntil('\n');
    int ayir = komut.indexOf(':');
    if (ayir == -1) return;

    int pin = komut.substring(0, ayir).toInt();
    int durum = komut.substring(ayir + 1).toInt();

    if (pin >= 2 && pin <= 13) {
      digitalWrite(pin, durum == 1 ? HIGH : LOW);
    }
  }
}
            "; // Hareket sensörü arduino kodu burada

            // Geçici klasöre yaz
            string tempFolder = Path.Combine(Path.GetTempPath(), "Isiklar_buton");
            Directory.CreateDirectory(tempFolder);

            string inoDosyaYolu = Path.Combine(tempFolder, "Isiklar_buton.ino");
            File.WriteAllText(inoDosyaYolu, arduinoKodu);

            try
            { // Arduino IDE penceresi aktif değilse, odaklanman gerekebilir (gelişmiş)
                Process arduinoProcess = Process.Start(inoDosyaYolu);


                Thread.Sleep(6000); // 3 saniye bekle (gerekirse artırabilirsin)     // Arduino IDE açılması için bekle



                // Ctrl+U kısayolunu gönder (Yükle komutu)
                SendKeys.SendWait("^u");                  // Ctrl+U kısayolunu gönder (Yükle komutu)
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

    }
}