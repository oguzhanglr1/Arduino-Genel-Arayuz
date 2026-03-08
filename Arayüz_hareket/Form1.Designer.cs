namespace Arayüz_hareket
{
    partial class Form1
    {
        /// <summary>
        ///Gerekli tasarımcı değişkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        ///<param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer üretilen kod

        /// <summary>
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        ///içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.dosyaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.yeniİnoAçToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.hazırAçToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.sensörlerToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.mesafeSensörüToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.koduYükleToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.veriEkranıToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.sıcaklıkSensörüToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.scklkKoduYükleToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.veriEkranıToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.ışıkSensörüToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.koduYükleToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.veriEkranıToolStripMenuItem2 = new System.Windows.Forms.ToolStripMenuItem();
            this.portlarToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.cOM1ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.cOM2ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.cOM3ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.cOM4ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.cOM5ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.cOM6ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.cOM7ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.cOM8ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.cOM9ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.araçlarToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.veriEkranıToolStripMenuItem3 = new System.Windows.Forms.ToolStripMenuItem();
            this.metinKutusuToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.ledToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.koduYükleToolStripMenuItem2 = new System.Windows.Forms.ToolStripMenuItem();
            this.butonEkleToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.sonucTextBox = new System.Windows.Forms.TextBox();
            this.sonucLabel = new System.Windows.Forms.Label();
            this.sonucChart = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.btnBaslat = new System.Windows.Forms.Button();
            this.btnDurdur = new System.Windows.Forms.Button();
            this.btnSifirla = new System.Windows.Forms.Button();
            this.kydtTextBtn = new System.Windows.Forms.Button();
            this.kydtChartBtn = new System.Windows.Forms.Button();
            this.baglanmaButonu = new System.Windows.Forms.Button();
            this.lcdTextBox = new System.Windows.Forms.TextBox();
            this.lcdBtn = new System.Windows.Forms.Button();
            this.lcdKodBtn = new System.Windows.Forms.Button();
            this.pinTextBox = new System.Windows.Forms.TextBox();
            this.GonderLedBtn = new System.Windows.Forms.Button();
            this.SilLedBtn = new System.Windows.Forms.Button();
            this.menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.sonucChart)).BeginInit();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.dosyaToolStripMenuItem,
            this.sensörlerToolStripMenuItem,
            this.portlarToolStripMenuItem,
            this.araçlarToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1689, 24);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // dosyaToolStripMenuItem
            // 
            this.dosyaToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.yeniİnoAçToolStripMenuItem,
            this.hazırAçToolStripMenuItem});
            this.dosyaToolStripMenuItem.Name = "dosyaToolStripMenuItem";
            this.dosyaToolStripMenuItem.Size = new System.Drawing.Size(51, 20);
            this.dosyaToolStripMenuItem.Text = "Dosya";
            // 
            // yeniİnoAçToolStripMenuItem
            // 
            this.yeniİnoAçToolStripMenuItem.Name = "yeniİnoAçToolStripMenuItem";
            this.yeniİnoAçToolStripMenuItem.Size = new System.Drawing.Size(133, 22);
            this.yeniİnoAçToolStripMenuItem.Text = "Yeni İno Aç";
            this.yeniİnoAçToolStripMenuItem.Click += new System.EventHandler(this.yeniİnoAçToolStripMenuItem_Click);
            // 
            // hazırAçToolStripMenuItem
            // 
            this.hazırAçToolStripMenuItem.Name = "hazırAçToolStripMenuItem";
            this.hazırAçToolStripMenuItem.Size = new System.Drawing.Size(133, 22);
            this.hazırAçToolStripMenuItem.Text = "Hazır Aç";
            this.hazırAçToolStripMenuItem.Click += new System.EventHandler(this.hazırAçToolStripMenuItem_Click);
            // 
            // sensörlerToolStripMenuItem
            // 
            this.sensörlerToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mesafeSensörüToolStripMenuItem,
            this.sıcaklıkSensörüToolStripMenuItem,
            this.ışıkSensörüToolStripMenuItem});
            this.sensörlerToolStripMenuItem.Name = "sensörlerToolStripMenuItem";
            this.sensörlerToolStripMenuItem.Size = new System.Drawing.Size(67, 20);
            this.sensörlerToolStripMenuItem.Text = "Sensörler";
            // 
            // mesafeSensörüToolStripMenuItem
            // 
            this.mesafeSensörüToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.koduYükleToolStripMenuItem,
            this.veriEkranıToolStripMenuItem});
            this.mesafeSensörüToolStripMenuItem.Name = "mesafeSensörüToolStripMenuItem";
            this.mesafeSensörüToolStripMenuItem.Size = new System.Drawing.Size(158, 22);
            this.mesafeSensörüToolStripMenuItem.Text = "Mesafe Sensörü";
            // 
            // koduYükleToolStripMenuItem
            // 
            this.koduYükleToolStripMenuItem.Name = "koduYükleToolStripMenuItem";
            this.koduYükleToolStripMenuItem.Size = new System.Drawing.Size(134, 22);
            this.koduYükleToolStripMenuItem.Text = "Kodu Yükle";
            this.koduYükleToolStripMenuItem.Click += new System.EventHandler(this.koduYükleToolStripMenuItem_Click);
            // 
            // veriEkranıToolStripMenuItem
            // 
            this.veriEkranıToolStripMenuItem.Name = "veriEkranıToolStripMenuItem";
            this.veriEkranıToolStripMenuItem.Size = new System.Drawing.Size(134, 22);
            this.veriEkranıToolStripMenuItem.Text = "Veri Ekranı";
            this.veriEkranıToolStripMenuItem.Click += new System.EventHandler(this.veriEkranıToolStripMenuItem_Click);
            // 
            // sıcaklıkSensörüToolStripMenuItem
            // 
            this.sıcaklıkSensörüToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.scklkKoduYükleToolStripMenuItem1,
            this.veriEkranıToolStripMenuItem1});
            this.sıcaklıkSensörüToolStripMenuItem.Name = "sıcaklıkSensörüToolStripMenuItem";
            this.sıcaklıkSensörüToolStripMenuItem.Size = new System.Drawing.Size(158, 22);
            this.sıcaklıkSensörüToolStripMenuItem.Text = "Sıcaklık Sensörü";
            // 
            // scklkKoduYükleToolStripMenuItem1
            // 
            this.scklkKoduYükleToolStripMenuItem1.Name = "scklkKoduYükleToolStripMenuItem1";
            this.scklkKoduYükleToolStripMenuItem1.Size = new System.Drawing.Size(134, 22);
            this.scklkKoduYükleToolStripMenuItem1.Text = "Kodu Yükle";
            this.scklkKoduYükleToolStripMenuItem1.Click += new System.EventHandler(this.scklkKoduYükleToolStripMenuItem1_Click);
            // 
            // veriEkranıToolStripMenuItem1
            // 
            this.veriEkranıToolStripMenuItem1.Name = "veriEkranıToolStripMenuItem1";
            this.veriEkranıToolStripMenuItem1.Size = new System.Drawing.Size(134, 22);
            this.veriEkranıToolStripMenuItem1.Text = "Veri Ekranı";
            this.veriEkranıToolStripMenuItem1.Click += new System.EventHandler(this.veriEkranıToolStripMenuItem1_Click);
            // 
            // ışıkSensörüToolStripMenuItem
            // 
            this.ışıkSensörüToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.koduYükleToolStripMenuItem1,
            this.veriEkranıToolStripMenuItem2});
            this.ışıkSensörüToolStripMenuItem.Name = "ışıkSensörüToolStripMenuItem";
            this.ışıkSensörüToolStripMenuItem.Size = new System.Drawing.Size(158, 22);
            this.ışıkSensörüToolStripMenuItem.Text = "Işık Sensörü";
            // 
            // koduYükleToolStripMenuItem1
            // 
            this.koduYükleToolStripMenuItem1.Name = "koduYükleToolStripMenuItem1";
            this.koduYükleToolStripMenuItem1.Size = new System.Drawing.Size(134, 22);
            this.koduYükleToolStripMenuItem1.Text = "Kodu Yükle";
            this.koduYükleToolStripMenuItem1.Click += new System.EventHandler(this.koduYükleToolStripMenuItem1_Click);
            // 
            // veriEkranıToolStripMenuItem2
            // 
            this.veriEkranıToolStripMenuItem2.Name = "veriEkranıToolStripMenuItem2";
            this.veriEkranıToolStripMenuItem2.Size = new System.Drawing.Size(134, 22);
            this.veriEkranıToolStripMenuItem2.Text = "Veri Ekranı";
            this.veriEkranıToolStripMenuItem2.Click += new System.EventHandler(this.veriEkranıToolStripMenuItem2_Click);
            // 
            // portlarToolStripMenuItem
            // 
            this.portlarToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.cOM1ToolStripMenuItem,
            this.cOM2ToolStripMenuItem,
            this.cOM3ToolStripMenuItem,
            this.cOM4ToolStripMenuItem,
            this.cOM5ToolStripMenuItem,
            this.cOM6ToolStripMenuItem,
            this.cOM7ToolStripMenuItem,
            this.cOM8ToolStripMenuItem,
            this.cOM9ToolStripMenuItem});
            this.portlarToolStripMenuItem.Name = "portlarToolStripMenuItem";
            this.portlarToolStripMenuItem.Size = new System.Drawing.Size(54, 20);
            this.portlarToolStripMenuItem.Text = "Portlar";
            // 
            // cOM1ToolStripMenuItem
            // 
            this.cOM1ToolStripMenuItem.Name = "cOM1ToolStripMenuItem";
            this.cOM1ToolStripMenuItem.Size = new System.Drawing.Size(108, 22);
            this.cOM1ToolStripMenuItem.Text = "COM1";
            // 
            // cOM2ToolStripMenuItem
            // 
            this.cOM2ToolStripMenuItem.Name = "cOM2ToolStripMenuItem";
            this.cOM2ToolStripMenuItem.Size = new System.Drawing.Size(108, 22);
            this.cOM2ToolStripMenuItem.Text = "COM2";
            // 
            // cOM3ToolStripMenuItem
            // 
            this.cOM3ToolStripMenuItem.Name = "cOM3ToolStripMenuItem";
            this.cOM3ToolStripMenuItem.Size = new System.Drawing.Size(108, 22);
            this.cOM3ToolStripMenuItem.Text = "COM3";
            // 
            // cOM4ToolStripMenuItem
            // 
            this.cOM4ToolStripMenuItem.Name = "cOM4ToolStripMenuItem";
            this.cOM4ToolStripMenuItem.Size = new System.Drawing.Size(108, 22);
            this.cOM4ToolStripMenuItem.Text = "COM4";
            // 
            // cOM5ToolStripMenuItem
            // 
            this.cOM5ToolStripMenuItem.Name = "cOM5ToolStripMenuItem";
            this.cOM5ToolStripMenuItem.Size = new System.Drawing.Size(108, 22);
            this.cOM5ToolStripMenuItem.Text = "COM5";
            // 
            // cOM6ToolStripMenuItem
            // 
            this.cOM6ToolStripMenuItem.Name = "cOM6ToolStripMenuItem";
            this.cOM6ToolStripMenuItem.Size = new System.Drawing.Size(108, 22);
            this.cOM6ToolStripMenuItem.Text = "COM6";
            // 
            // cOM7ToolStripMenuItem
            // 
            this.cOM7ToolStripMenuItem.Name = "cOM7ToolStripMenuItem";
            this.cOM7ToolStripMenuItem.Size = new System.Drawing.Size(108, 22);
            this.cOM7ToolStripMenuItem.Text = "COM7";
            // 
            // cOM8ToolStripMenuItem
            // 
            this.cOM8ToolStripMenuItem.Name = "cOM8ToolStripMenuItem";
            this.cOM8ToolStripMenuItem.Size = new System.Drawing.Size(108, 22);
            this.cOM8ToolStripMenuItem.Text = "COM8";
            // 
            // cOM9ToolStripMenuItem
            // 
            this.cOM9ToolStripMenuItem.Name = "cOM9ToolStripMenuItem";
            this.cOM9ToolStripMenuItem.Size = new System.Drawing.Size(108, 22);
            this.cOM9ToolStripMenuItem.Text = "COM9";
            // 
            // araçlarToolStripMenuItem
            // 
            this.araçlarToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.veriEkranıToolStripMenuItem3,
            this.metinKutusuToolStripMenuItem,
            this.ledToolStripMenuItem});
            this.araçlarToolStripMenuItem.Name = "araçlarToolStripMenuItem";
            this.araçlarToolStripMenuItem.Size = new System.Drawing.Size(56, 20);
            this.araçlarToolStripMenuItem.Text = "Araçlar";
            // 
            // veriEkranıToolStripMenuItem3
            // 
            this.veriEkranıToolStripMenuItem3.Name = "veriEkranıToolStripMenuItem3";
            this.veriEkranıToolStripMenuItem3.Size = new System.Drawing.Size(145, 22);
            this.veriEkranıToolStripMenuItem3.Text = "Veri Ekranı";
            this.veriEkranıToolStripMenuItem3.Click += new System.EventHandler(this.veriEkranıToolStripMenuItem3_Click);
            // 
            // metinKutusuToolStripMenuItem
            // 
            this.metinKutusuToolStripMenuItem.Name = "metinKutusuToolStripMenuItem";
            this.metinKutusuToolStripMenuItem.Size = new System.Drawing.Size(145, 22);
            this.metinKutusuToolStripMenuItem.Text = "Metin Kutusu";
            this.metinKutusuToolStripMenuItem.Click += new System.EventHandler(this.metinKutusuToolStripMenuItem_Click);
            // 
            // ledToolStripMenuItem
            // 
            this.ledToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.koduYükleToolStripMenuItem2,
            this.butonEkleToolStripMenuItem});
            this.ledToolStripMenuItem.Name = "ledToolStripMenuItem";
            this.ledToolStripMenuItem.Size = new System.Drawing.Size(145, 22);
            this.ledToolStripMenuItem.Text = "Led";
            // 
            // koduYükleToolStripMenuItem2
            // 
            this.koduYükleToolStripMenuItem2.Name = "koduYükleToolStripMenuItem2";
            this.koduYükleToolStripMenuItem2.Size = new System.Drawing.Size(134, 22);
            this.koduYükleToolStripMenuItem2.Text = "Kodu Yükle";
            this.koduYükleToolStripMenuItem2.Click += new System.EventHandler(this.koduYükleToolStripMenuItem2_Click);
            // 
            // butonEkleToolStripMenuItem
            // 
            this.butonEkleToolStripMenuItem.Name = "butonEkleToolStripMenuItem";
            this.butonEkleToolStripMenuItem.Size = new System.Drawing.Size(134, 22);
            this.butonEkleToolStripMenuItem.Text = "Buton Ekle";
            this.butonEkleToolStripMenuItem.Click += new System.EventHandler(this.butonEkleToolStripMenuItem_Click);
            // 
            // sonucTextBox
            // 
            this.sonucTextBox.Location = new System.Drawing.Point(204, 258);
            this.sonucTextBox.Multiline = true;
            this.sonucTextBox.Name = "sonucTextBox";
            this.sonucTextBox.ReadOnly = true;
            this.sonucTextBox.Size = new System.Drawing.Size(163, 106);
            this.sonucTextBox.TabIndex = 1;
            this.sonucTextBox.Visible = false;
            // 
            // sonucLabel
            // 
            this.sonucLabel.AutoSize = true;
            this.sonucLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F);
            this.sonucLabel.Location = new System.Drawing.Point(92, 282);
            this.sonucLabel.Name = "sonucLabel";
            this.sonucLabel.Size = new System.Drawing.Size(106, 31);
            this.sonucLabel.TabIndex = 2;
            this.sonucLabel.Text = "Sonuç :";
            this.sonucLabel.Visible = false;
            // 
            // sonucChart
            // 
            chartArea1.AxisX.IntervalAutoMode = System.Windows.Forms.DataVisualization.Charting.IntervalAutoMode.VariableCount;
            chartArea1.AxisX.IntervalType = System.Windows.Forms.DataVisualization.Charting.DateTimeIntervalType.Number;
            chartArea1.AxisX.LabelStyle.Format = "0";
            chartArea1.AxisX.ScaleView.Size = 10D;
            chartArea1.AxisX.ScaleView.SizeType = System.Windows.Forms.DataVisualization.Charting.DateTimeIntervalType.Number;
            chartArea1.AxisX.ScaleView.SmallScrollMinSizeType = System.Windows.Forms.DataVisualization.Charting.DateTimeIntervalType.Number;
            chartArea1.AxisX.ScaleView.SmallScrollSizeType = System.Windows.Forms.DataVisualization.Charting.DateTimeIntervalType.Number;
            chartArea1.AxisX.ScrollBar.Enabled = false;
            chartArea1.AxisX.ScrollBar.IsPositionedInside = false;
            chartArea1.AxisX.ScrollBar.Size = 10D;
            chartArea1.AxisY.IntervalAutoMode = System.Windows.Forms.DataVisualization.Charting.IntervalAutoMode.VariableCount;
            chartArea1.AxisY.IntervalType = System.Windows.Forms.DataVisualization.Charting.DateTimeIntervalType.Number;
            chartArea1.AxisY.LabelStyle.Format = "0";
            chartArea1.AxisY.MajorGrid.LineColor = System.Drawing.Color.LightGray;
            chartArea1.AxisY.ScaleView.Size = 10D;
            chartArea1.AxisY.ScaleView.SmallScrollMinSizeType = System.Windows.Forms.DataVisualization.Charting.DateTimeIntervalType.Number;
            chartArea1.AxisY.ScaleView.SmallScrollSizeType = System.Windows.Forms.DataVisualization.Charting.DateTimeIntervalType.Number;
            chartArea1.AxisY.ScrollBar.Enabled = false;
            chartArea1.AxisY.ScrollBar.IsPositionedInside = false;
            chartArea1.AxisY.ScrollBar.Size = 10D;
            chartArea1.CursorX.Interval = 10D;
            chartArea1.CursorX.LineColor = System.Drawing.Color.White;
            chartArea1.CursorY.Interval = 10D;
            chartArea1.CursorY.LineColor = System.Drawing.Color.White;
            chartArea1.Name = "ChartArea1";
            this.sonucChart.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            this.sonucChart.Legends.Add(legend1);
            this.sonucChart.Location = new System.Drawing.Point(468, 184);
            this.sonucChart.Name = "sonucChart";
            series1.BorderWidth = 5;
            series1.ChartArea = "ChartArea1";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            this.sonucChart.Series.Add(series1);
            this.sonucChart.Size = new System.Drawing.Size(736, 467);
            this.sonucChart.TabIndex = 3;
            this.sonucChart.Text = "chart1";
            this.sonucChart.Visible = false;
            // 
            // btnBaslat
            // 
            this.btnBaslat.Location = new System.Drawing.Point(296, 119);
            this.btnBaslat.Name = "btnBaslat";
            this.btnBaslat.Size = new System.Drawing.Size(113, 44);
            this.btnBaslat.TabIndex = 4;
            this.btnBaslat.Text = "Başlat";
            this.btnBaslat.UseVisualStyleBackColor = true;
            this.btnBaslat.Visible = false;
            this.btnBaslat.Click += new System.EventHandler(this.btnBaslat_Click);
            // 
            // btnDurdur
            // 
            this.btnDurdur.Location = new System.Drawing.Point(479, 119);
            this.btnDurdur.Name = "btnDurdur";
            this.btnDurdur.Size = new System.Drawing.Size(113, 44);
            this.btnDurdur.TabIndex = 5;
            this.btnDurdur.Text = "Durdur";
            this.btnDurdur.UseVisualStyleBackColor = true;
            this.btnDurdur.Visible = false;
            this.btnDurdur.Click += new System.EventHandler(this.btnDurdur_Click);
            // 
            // btnSifirla
            // 
            this.btnSifirla.Location = new System.Drawing.Point(661, 119);
            this.btnSifirla.Name = "btnSifirla";
            this.btnSifirla.Size = new System.Drawing.Size(113, 44);
            this.btnSifirla.TabIndex = 6;
            this.btnSifirla.Text = "Sıfırla";
            this.btnSifirla.UseVisualStyleBackColor = true;
            this.btnSifirla.Visible = false;
            this.btnSifirla.Click += new System.EventHandler(this.btnSifirla_Click);
            // 
            // kydtTextBtn
            // 
            this.kydtTextBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.kydtTextBtn.Location = new System.Drawing.Point(225, 437);
            this.kydtTextBtn.Name = "kydtTextBtn";
            this.kydtTextBtn.Size = new System.Drawing.Size(120, 49);
            this.kydtTextBtn.TabIndex = 7;
            this.kydtTextBtn.Text = "Veriyi Kaydet";
            this.kydtTextBtn.UseVisualStyleBackColor = true;
            this.kydtTextBtn.Visible = false;
            this.kydtTextBtn.Click += new System.EventHandler(this.kydtTextBtn_Click);
            // 
            // kydtChartBtn
            // 
            this.kydtChartBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.kydtChartBtn.Location = new System.Drawing.Point(204, 508);
            this.kydtChartBtn.Name = "kydtChartBtn";
            this.kydtChartBtn.Size = new System.Drawing.Size(163, 49);
            this.kydtChartBtn.TabIndex = 8;
            this.kydtChartBtn.Text = " Grafiği Kaydet";
            this.kydtChartBtn.UseVisualStyleBackColor = true;
            this.kydtChartBtn.Visible = false;
            this.kydtChartBtn.Click += new System.EventHandler(this.kydtChartBtn_Click);
            // 
            // baglanmaButonu
            // 
            this.baglanmaButonu.Location = new System.Drawing.Point(128, 119);
            this.baglanmaButonu.Name = "baglanmaButonu";
            this.baglanmaButonu.Size = new System.Drawing.Size(113, 44);
            this.baglanmaButonu.TabIndex = 9;
            this.baglanmaButonu.Text = "Bağlan";
            this.baglanmaButonu.UseVisualStyleBackColor = true;
            this.baglanmaButonu.Visible = false;
            this.baglanmaButonu.Click += new System.EventHandler(this.baglanmaButonu_Click);
            // 
            // lcdTextBox
            // 
            this.lcdTextBox.Location = new System.Drawing.Point(128, 692);
            this.lcdTextBox.Multiline = true;
            this.lcdTextBox.Name = "lcdTextBox";
            this.lcdTextBox.Size = new System.Drawing.Size(129, 37);
            this.lcdTextBox.TabIndex = 10;
            this.lcdTextBox.Visible = false;
            // 
            // lcdBtn
            // 
            this.lcdBtn.Location = new System.Drawing.Point(294, 686);
            this.lcdBtn.Name = "lcdBtn";
            this.lcdBtn.Size = new System.Drawing.Size(51, 31);
            this.lcdBtn.TabIndex = 11;
            this.lcdBtn.Text = "Gönder";
            this.lcdBtn.UseVisualStyleBackColor = true;
            this.lcdBtn.Visible = false;
            this.lcdBtn.Click += new System.EventHandler(this.lcdBtn_Click);
            // 
            // lcdKodBtn
            // 
            this.lcdKodBtn.Location = new System.Drawing.Point(154, 637);
            this.lcdKodBtn.Name = "lcdKodBtn";
            this.lcdKodBtn.Size = new System.Drawing.Size(74, 31);
            this.lcdKodBtn.TabIndex = 12;
            this.lcdKodBtn.Text = "Kodu Yükle";
            this.lcdKodBtn.UseVisualStyleBackColor = true;
            this.lcdKodBtn.Visible = false;
            this.lcdKodBtn.Click += new System.EventHandler(this.lcdKodBtn_Click);
            // 
            // pinTextBox
            // 
            this.pinTextBox.Location = new System.Drawing.Point(1247, 170);
            this.pinTextBox.Name = "pinTextBox";
            this.pinTextBox.Size = new System.Drawing.Size(157, 20);
            this.pinTextBox.TabIndex = 13;
            this.pinTextBox.Visible = false;
            // 
            // GonderLedBtn
            // 
            this.GonderLedBtn.Location = new System.Drawing.Point(1355, 72);
            this.GonderLedBtn.Name = "GonderLedBtn";
            this.GonderLedBtn.Size = new System.Drawing.Size(75, 23);
            this.GonderLedBtn.TabIndex = 14;
            this.GonderLedBtn.Text = "Gönder";
            this.GonderLedBtn.UseVisualStyleBackColor = true;
            this.GonderLedBtn.Visible = false;
            this.GonderLedBtn.Click += new System.EventHandler(this.GonderLedBtn_Click);
            // 
            // SilLedBtn
            // 
            this.SilLedBtn.Location = new System.Drawing.Point(1355, 130);
            this.SilLedBtn.Name = "SilLedBtn";
            this.SilLedBtn.Size = new System.Drawing.Size(75, 23);
            this.SilLedBtn.TabIndex = 15;
            this.SilLedBtn.Text = "Sil";
            this.SilLedBtn.UseVisualStyleBackColor = true;
            this.SilLedBtn.Visible = false;
            this.SilLedBtn.Click += new System.EventHandler(this.SilLedBtn_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1689, 866);
            this.Controls.Add(this.SilLedBtn);
            this.Controls.Add(this.GonderLedBtn);
            this.Controls.Add(this.pinTextBox);
            this.Controls.Add(this.lcdKodBtn);
            this.Controls.Add(this.lcdBtn);
            this.Controls.Add(this.lcdTextBox);
            this.Controls.Add(this.baglanmaButonu);
            this.Controls.Add(this.kydtChartBtn);
            this.Controls.Add(this.kydtTextBtn);
            this.Controls.Add(this.btnSifirla);
            this.Controls.Add(this.btnDurdur);
            this.Controls.Add(this.btnBaslat);
            this.Controls.Add(this.sonucChart);
            this.Controls.Add(this.sonucLabel);
            this.Controls.Add(this.sonucTextBox);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Form1";
            this.Text = "Arayüz";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.sonucChart)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem sensörlerToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem mesafeSensörüToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem portlarToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem cOM1ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem cOM2ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem cOM3ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem cOM4ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem cOM5ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem cOM6ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem cOM7ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem cOM8ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem cOM9ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem koduYükleToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem veriEkranıToolStripMenuItem;
        private System.Windows.Forms.TextBox sonucTextBox;
        private System.Windows.Forms.Label sonucLabel;
        private System.Windows.Forms.DataVisualization.Charting.Chart sonucChart;
        private System.Windows.Forms.Button btnBaslat;
        private System.Windows.Forms.Button btnDurdur;
        private System.Windows.Forms.Button btnSifirla;
        private System.Windows.Forms.Button kydtTextBtn;
        private System.Windows.Forms.Button kydtChartBtn;
        private System.Windows.Forms.ToolStripMenuItem sıcaklıkSensörüToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem scklkKoduYükleToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem veriEkranıToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem ışıkSensörüToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem koduYükleToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem veriEkranıToolStripMenuItem2;
        private System.Windows.Forms.ToolStripMenuItem dosyaToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem yeniİnoAçToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem hazırAçToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem araçlarToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem veriEkranıToolStripMenuItem3;
        private System.Windows.Forms.ToolStripMenuItem metinKutusuToolStripMenuItem;
        private System.Windows.Forms.Button baglanmaButonu;
        private System.Windows.Forms.TextBox lcdTextBox;
        private System.Windows.Forms.Button lcdBtn;
        private System.Windows.Forms.Button lcdKodBtn;
        private System.Windows.Forms.ToolStripMenuItem ledToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem butonEkleToolStripMenuItem;
        private System.Windows.Forms.TextBox pinTextBox;
        private System.Windows.Forms.Button GonderLedBtn;
        private System.Windows.Forms.Button SilLedBtn;
        private System.Windows.Forms.ToolStripMenuItem koduYükleToolStripMenuItem2;
    }
}

