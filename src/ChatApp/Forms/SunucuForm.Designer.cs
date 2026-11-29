#nullable disable
namespace ChatApp.Forms;

partial class SunucuForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        pnlUst = new FlowLayoutPanel();
        lblPort = new Label();
        nudPort = new NumericUpDown();
        chkYerelAg = new CheckBox();
        btnBaslat = new Button();
        btnDurdur = new Button();
        btnGecmisKaydet = new Button();
        lblDurum = new Label();
        grpIstemciler = new GroupBox();
        lvIstemciler = new ListView();
        colAd = new ColumnHeader();
        colAdres = new ColumnHeader();
        colZaman = new ColumnHeader();
        colMesaj = new ColumnHeader();
        lblIstemciSayisi = new Label();
        grpGunluk = new GroupBox();
        lstGunluk = new ListBox();
        grpSohbet = new GroupBox();
        rtbSohbet = new RichTextBox();
        pnlDuyuru = new TableLayoutPanel();
        txtDuyuru = new TextBox();
        btnDuyuru = new Button();
        pnlSol = new Panel();
        tmrYenile = new System.Windows.Forms.Timer(components);
        saveFileDialog = new SaveFileDialog();
        pnlUst.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)nudPort).BeginInit();
        grpIstemciler.SuspendLayout();
        grpGunluk.SuspendLayout();
        grpSohbet.SuspendLayout();
        pnlDuyuru.SuspendLayout();
        pnlSol.SuspendLayout();
        SuspendLayout();
        //
        // pnlUst
        //
        pnlUst.AutoSize = true;
        pnlUst.Dock = DockStyle.Top;
        pnlUst.Padding = new Padding(6);
        pnlUst.Controls.Add(lblPort);
        pnlUst.Controls.Add(nudPort);
        pnlUst.Controls.Add(chkYerelAg);
        pnlUst.Controls.Add(btnBaslat);
        pnlUst.Controls.Add(btnDurdur);
        pnlUst.Controls.Add(btnGecmisKaydet);
        pnlUst.Name = "pnlUst";
        lblPort.Anchor = AnchorStyles.Left;
        lblPort.AutoSize = true;
        lblPort.Name = "lblPort";
        lblPort.Text = "Port:";
        nudPort.Anchor = AnchorStyles.Left;
        nudPort.Maximum = new decimal(new int[] { 65535, 0, 0, 0 });
        nudPort.Minimum = new decimal(new int[] { 1024, 0, 0, 0 });
        nudPort.Name = "nudPort";
        nudPort.Size = new Size(90, 27);
        nudPort.Value = new decimal(new int[] { 5000, 0, 0, 0 });
        chkYerelAg.Anchor = AnchorStyles.Left;
        chkYerelAg.AutoSize = true;
        chkYerelAg.Margin = new Padding(10, 3, 10, 3);
        chkYerelAg.Name = "chkYerelAg";
        chkYerelAg.Text = "Yerel ağdan bağlantıya izin ver (0.0.0.0)";
        btnBaslat.Name = "btnBaslat";
        btnBaslat.Size = new Size(130, 34);
        btnBaslat.Text = "▶ Sunucuyu Başlat";
        btnBaslat.AutoSize = true;
        btnBaslat.Click += btnBaslat_Click;
        btnDurdur.Name = "btnDurdur";
        btnDurdur.Size = new Size(110, 34);
        btnDurdur.Text = "■ Durdur";
        btnDurdur.AutoSize = true;
        btnDurdur.Click += btnDurdur_Click;
        btnGecmisKaydet.Name = "btnGecmisKaydet";
        btnGecmisKaydet.Size = new Size(140, 34);
        btnGecmisKaydet.Text = "Geçmişi Kaydet";
        btnGecmisKaydet.AutoSize = true;
        btnGecmisKaydet.Click += btnGecmisKaydet_Click;
        //
        // lblDurum
        //
        lblDurum.Dock = DockStyle.Top;
        lblDurum.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblDurum.ForeColor = Color.White;
        lblDurum.Name = "lblDurum";
        lblDurum.Size = new Size(900, 34);
        lblDurum.TextAlign = ContentAlignment.MiddleCenter;
        //
        // pnlSol — bağlı istemciler + günlük
        //
        pnlSol.Controls.Add(grpGunluk);
        pnlSol.Controls.Add(grpIstemciler);
        pnlSol.Dock = DockStyle.Left;
        pnlSol.Name = "pnlSol";
        pnlSol.Padding = new Padding(6);
        pnlSol.Size = new Size(430, 500);
        grpIstemciler.Controls.Add(lvIstemciler);
        grpIstemciler.Controls.Add(lblIstemciSayisi);
        grpIstemciler.Dock = DockStyle.Top;
        grpIstemciler.Name = "grpIstemciler";
        grpIstemciler.Size = new Size(418, 240);
        grpIstemciler.Text = "Bağlı istemciler";
        lvIstemciler.Columns.Add(colAd);
        lvIstemciler.Columns.Add(colAdres);
        lvIstemciler.Columns.Add(colZaman);
        lvIstemciler.Columns.Add(colMesaj);
        lvIstemciler.Dock = DockStyle.Fill;
        lvIstemciler.FullRowSelect = true;
        lvIstemciler.GridLines = true;
        lvIstemciler.Name = "lvIstemciler";
        lvIstemciler.View = View.Details;
        colAd.Text = "Kullanıcı";
        colAd.Width = 110;
        colAdres.Text = "Adres (IP:port)";
        colAdres.Width = 140;
        colZaman.Text = "Bağlandı";
        colZaman.Width = 80;
        colMesaj.Text = "Mesaj";
        colMesaj.Width = 60;
        lblIstemciSayisi.Dock = DockStyle.Bottom;
        lblIstemciSayisi.Name = "lblIstemciSayisi";
        lblIstemciSayisi.Size = new Size(400, 24);
        lblIstemciSayisi.Text = "Bağlı istemci: 0";
        grpGunluk.Controls.Add(lstGunluk);
        grpGunluk.Dock = DockStyle.Fill;
        grpGunluk.Name = "grpGunluk";
        grpGunluk.Text = "Sunucu günlüğü";
        lstGunluk.Dock = DockStyle.Fill;
        lstGunluk.HorizontalScrollbar = true;
        lstGunluk.IntegralHeight = false;
        lstGunluk.Name = "lstGunluk";
        //
        // grpSohbet — oda mesajları + duyuru
        //
        grpSohbet.Controls.Add(rtbSohbet);
        grpSohbet.Controls.Add(pnlDuyuru);
        grpSohbet.Dock = DockStyle.Fill;
        grpSohbet.Name = "grpSohbet";
        grpSohbet.Text = "Sohbet odası (tüm mesajlar)";
        rtbSohbet.BackColor = Color.White;
        rtbSohbet.Dock = DockStyle.Fill;
        rtbSohbet.Font = new Font("Segoe UI", 10F);
        rtbSohbet.Name = "rtbSohbet";
        rtbSohbet.ReadOnly = true;
        pnlDuyuru.AutoSize = true;
        pnlDuyuru.ColumnCount = 2;
        pnlDuyuru.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        pnlDuyuru.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        pnlDuyuru.Controls.Add(txtDuyuru, 0, 0);
        pnlDuyuru.Controls.Add(btnDuyuru, 1, 0);
        pnlDuyuru.Dock = DockStyle.Bottom;
        pnlDuyuru.Name = "pnlDuyuru";
        pnlDuyuru.RowCount = 1;
        pnlDuyuru.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        txtDuyuru.Dock = DockStyle.Fill;
        txtDuyuru.Name = "txtDuyuru";
        txtDuyuru.PlaceholderText = "Tüm istemcilere sunucu duyurusu yazın...";
        txtDuyuru.KeyDown += txtDuyuru_KeyDown;
        btnDuyuru.AutoSize = true;
        btnDuyuru.Name = "btnDuyuru";
        btnDuyuru.Text = "Duyuru Gönder";
        btnDuyuru.Click += btnDuyuru_Click;
        //
        // tmrYenile
        //
        tmrYenile.Enabled = true;
        tmrYenile.Interval = 1000;
        tmrYenile.Tick += tmrYenile_Tick;
        saveFileDialog.Filter = "Metin dosyası (*.txt)|*.txt";
        //
        // SunucuForm
        //
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(980, 600);
        Controls.Add(grpSohbet);
        Controls.Add(pnlSol);
        Controls.Add(lblDurum);
        Controls.Add(pnlUst);
        Font = new Font("Segoe UI", 9F);
        MinimumSize = new Size(820, 480);
        Name = "SunucuForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "YMH219 Chat Sunucu";
        FormClosing += SunucuForm_FormClosing;
        Shown += SunucuForm_Shown;
        pnlUst.ResumeLayout(false);
        pnlUst.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)nudPort).EndInit();
        grpIstemciler.ResumeLayout(false);
        grpGunluk.ResumeLayout(false);
        grpSohbet.ResumeLayout(false);
        grpSohbet.PerformLayout();
        pnlDuyuru.ResumeLayout(false);
        pnlDuyuru.PerformLayout();
        pnlSol.ResumeLayout(false);
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private FlowLayoutPanel pnlUst;
    private Label lblPort;
    private NumericUpDown nudPort;
    private CheckBox chkYerelAg;
    private Button btnBaslat;
    private Button btnDurdur;
    private Button btnGecmisKaydet;
    private Label lblDurum;
    private GroupBox grpIstemciler;
    private ListView lvIstemciler;
    private ColumnHeader colAd;
    private ColumnHeader colAdres;
    private ColumnHeader colZaman;
    private ColumnHeader colMesaj;
    private Label lblIstemciSayisi;
    private GroupBox grpGunluk;
    private ListBox lstGunluk;
    private GroupBox grpSohbet;
    private RichTextBox rtbSohbet;
    private TableLayoutPanel pnlDuyuru;
    private TextBox txtDuyuru;
    private Button btnDuyuru;
    private Panel pnlSol;
    private System.Windows.Forms.Timer tmrYenile;
    private SaveFileDialog saveFileDialog;
}
