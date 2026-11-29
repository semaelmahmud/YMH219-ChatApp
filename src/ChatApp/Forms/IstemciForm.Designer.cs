#nullable disable
namespace ChatApp.Forms;

partial class IstemciForm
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
        pnlBaglanti = new TableLayoutPanel();
        lblSunucu = new Label();
        txtSunucu = new TextBox();
        lblPort = new Label();
        nudPort = new NumericUpDown();
        lblKullanici = new Label();
        txtKullaniciAdi = new TextBox();
        btnBaglan = new Button();
        btnKes = new Button();
        lblBaglanti = new Label();
        grpKullanicilar = new GroupBox();
        lstKullanicilar = new ListBox();
        lblOzelIpucu = new Label();
        rtbMesajlar = new RichTextBox();
        pnlGonder = new TableLayoutPanel();
        lblAlici = new Label();
        txtMesaj = new TextBox();
        btnGonder = new Button();
        btnGecmisKaydet = new Button();
        statusStrip = new StatusStrip();
        lblDurumMetni = new ToolStripStatusLabel();
        errorProvider = new ErrorProvider(components);
        saveFileDialog = new SaveFileDialog();
        pnlBaglanti.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)nudPort).BeginInit();
        grpKullanicilar.SuspendLayout();
        pnlGonder.SuspendLayout();
        statusStrip.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)errorProvider).BeginInit();
        SuspendLayout();
        //
        // pnlBaglanti — sunucu adresi, port, kullanıcı adı, Bağlan / Bağlantıyı Kes
        //
        pnlBaglanti.AutoSize = true;
        pnlBaglanti.ColumnCount = 9;
        pnlBaglanti.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        pnlBaglanti.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130F));
        pnlBaglanti.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        pnlBaglanti.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 85F));
        pnlBaglanti.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        pnlBaglanti.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        pnlBaglanti.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        pnlBaglanti.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        pnlBaglanti.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150F));
        pnlBaglanti.Controls.Add(lblSunucu, 0, 0);
        pnlBaglanti.Controls.Add(txtSunucu, 1, 0);
        pnlBaglanti.Controls.Add(lblPort, 2, 0);
        pnlBaglanti.Controls.Add(nudPort, 3, 0);
        pnlBaglanti.Controls.Add(lblKullanici, 4, 0);
        pnlBaglanti.Controls.Add(txtKullaniciAdi, 5, 0);
        pnlBaglanti.Controls.Add(btnBaglan, 6, 0);
        pnlBaglanti.Controls.Add(btnKes, 7, 0);
        pnlBaglanti.Controls.Add(lblBaglanti, 8, 0);
        pnlBaglanti.Dock = DockStyle.Top;
        pnlBaglanti.Name = "pnlBaglanti";
        pnlBaglanti.Padding = new Padding(6);
        pnlBaglanti.RowCount = 1;
        pnlBaglanti.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        lblSunucu.Anchor = AnchorStyles.Left;
        lblSunucu.AutoSize = true;
        lblSunucu.Name = "lblSunucu";
        lblSunucu.Text = "Sunucu:";
        txtSunucu.Dock = DockStyle.Fill;
        txtSunucu.Name = "txtSunucu";
        txtSunucu.Text = "127.0.0.1";
        lblPort.Anchor = AnchorStyles.Left;
        lblPort.AutoSize = true;
        lblPort.Name = "lblPort";
        lblPort.Text = "Port:";
        nudPort.Dock = DockStyle.Fill;
        nudPort.Maximum = new decimal(new int[] { 65535, 0, 0, 0 });
        nudPort.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        nudPort.Name = "nudPort";
        nudPort.Value = new decimal(new int[] { 5000, 0, 0, 0 });
        lblKullanici.Anchor = AnchorStyles.Left;
        lblKullanici.AutoSize = true;
        lblKullanici.Name = "lblKullanici";
        lblKullanici.Text = "Kullanıcı adı:";
        txtKullaniciAdi.Dock = DockStyle.Fill;
        txtKullaniciAdi.MaxLength = 20;
        txtKullaniciAdi.Name = "txtKullaniciAdi";
        btnBaglan.AutoSize = true;
        btnBaglan.Name = "btnBaglan";
        btnBaglan.Text = "Bağlan";
        btnBaglan.Click += btnBaglan_Click;
        btnKes.AutoSize = true;
        btnKes.Name = "btnKes";
        btnKes.Text = "Bağlantıyı Kes";
        btnKes.Click += btnKes_Click;
        lblBaglanti.Dock = DockStyle.Fill;
        lblBaglanti.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblBaglanti.ForeColor = Color.White;
        lblBaglanti.Margin = new Padding(6, 3, 3, 3);
        lblBaglanti.Name = "lblBaglanti";
        lblBaglanti.TextAlign = ContentAlignment.MiddleCenter;
        //
        // grpKullanicilar — çevrimiçi kullanıcılar (özel mesaj için seçim)
        //
        grpKullanicilar.Controls.Add(lstKullanicilar);
        grpKullanicilar.Controls.Add(lblOzelIpucu);
        grpKullanicilar.Dock = DockStyle.Right;
        grpKullanicilar.Name = "grpKullanicilar";
        grpKullanicilar.Size = new Size(210, 400);
        grpKullanicilar.Text = "Çevrimiçi (0)";
        lstKullanicilar.Dock = DockStyle.Fill;
        lstKullanicilar.IntegralHeight = false;
        lstKullanicilar.Name = "lstKullanicilar";
        lstKullanicilar.SelectedIndexChanged += lstKullanicilar_SelectedIndexChanged;
        lblOzelIpucu.Dock = DockStyle.Bottom;
        lblOzelIpucu.ForeColor = SystemColors.GrayText;
        lblOzelIpucu.Name = "lblOzelIpucu";
        lblOzelIpucu.Size = new Size(200, 44);
        lblOzelIpucu.Text = "Özel mesaj için bir kullanıcı seçin; herkese yazmak için (Herkes).";
        //
        // rtbMesajlar
        //
        rtbMesajlar.BackColor = Color.White;
        rtbMesajlar.Dock = DockStyle.Fill;
        rtbMesajlar.Font = new Font("Segoe UI", 10F);
        rtbMesajlar.Name = "rtbMesajlar";
        rtbMesajlar.ReadOnly = true;
        //
        // pnlGonder — mesaj yazma alanı
        //
        pnlGonder.AutoSize = true;
        pnlGonder.ColumnCount = 4;
        pnlGonder.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        pnlGonder.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        pnlGonder.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        pnlGonder.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        pnlGonder.Controls.Add(lblAlici, 0, 0);
        pnlGonder.Controls.Add(txtMesaj, 1, 0);
        pnlGonder.Controls.Add(btnGonder, 2, 0);
        pnlGonder.Controls.Add(btnGecmisKaydet, 3, 0);
        pnlGonder.Dock = DockStyle.Bottom;
        pnlGonder.Name = "pnlGonder";
        pnlGonder.Padding = new Padding(4);
        pnlGonder.RowCount = 1;
        pnlGonder.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        lblAlici.Anchor = AnchorStyles.Left;
        lblAlici.AutoSize = true;
        lblAlici.Name = "lblAlici";
        lblAlici.Text = "Alıcı: herkes";
        txtMesaj.Dock = DockStyle.Fill;
        txtMesaj.MaxLength = 2000;
        txtMesaj.Name = "txtMesaj";
        txtMesaj.PlaceholderText = "Mesajınızı yazın ve Enter'a basın...";
        txtMesaj.KeyDown += txtMesaj_KeyDown;
        btnGonder.AutoSize = true;
        btnGonder.Name = "btnGonder";
        btnGonder.Text = "Mesaj Gönder";
        btnGonder.Click += btnGonder_Click;
        btnGecmisKaydet.AutoSize = true;
        btnGecmisKaydet.Name = "btnGecmisKaydet";
        btnGecmisKaydet.Text = "Geçmişi Kaydet";
        btnGecmisKaydet.Click += btnGecmisKaydet_Click;
        //
        // statusStrip
        //
        statusStrip.Items.AddRange(new ToolStripItem[] { lblDurumMetni });
        statusStrip.Name = "statusStrip";
        lblDurumMetni.Name = "lblDurumMetni";
        lblDurumMetni.Text = "Bağlı değil.";
        errorProvider.ContainerControl = this;
        saveFileDialog.Filter = "Metin dosyası (*.txt)|*.txt";
        //
        // IstemciForm
        //
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(900, 560);
        Controls.Add(rtbMesajlar);
        Controls.Add(grpKullanicilar);
        Controls.Add(pnlGonder);
        Controls.Add(statusStrip);
        Controls.Add(pnlBaglanti);
        Font = new Font("Segoe UI", 9F);
        MinimumSize = new Size(760, 420);
        Name = "IstemciForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "YMH219 Chat İstemci";
        FormClosing += IstemciForm_FormClosing;
        pnlBaglanti.ResumeLayout(false);
        pnlBaglanti.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)nudPort).EndInit();
        grpKullanicilar.ResumeLayout(false);
        pnlGonder.ResumeLayout(false);
        pnlGonder.PerformLayout();
        statusStrip.ResumeLayout(false);
        statusStrip.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)errorProvider).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private TableLayoutPanel pnlBaglanti;
    private Label lblSunucu;
    private TextBox txtSunucu;
    private Label lblPort;
    private NumericUpDown nudPort;
    private Label lblKullanici;
    private TextBox txtKullaniciAdi;
    private Button btnBaglan;
    private Button btnKes;
    private Label lblBaglanti;
    private GroupBox grpKullanicilar;
    private ListBox lstKullanicilar;
    private Label lblOzelIpucu;
    private RichTextBox rtbMesajlar;
    private TableLayoutPanel pnlGonder;
    private Label lblAlici;
    private TextBox txtMesaj;
    private Button btnGonder;
    private Button btnGecmisKaydet;
    private StatusStrip statusStrip;
    private ToolStripStatusLabel lblDurumMetni;
    private ErrorProvider errorProvider;
    private SaveFileDialog saveFileDialog;
}
