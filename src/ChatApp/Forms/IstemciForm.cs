using ChatApp.Core;

namespace ChatApp.Forms;

/// <summary>
/// İstemci penceresi: kullanıcı adıyla bağlanma, genel/özel mesaj gönderme, bağlantıyı kesme,
/// çevrimiçi kullanıcı listesi ve sohbet geçmişini kaydetme.
/// </summary>
public partial class IstemciForm : Form
{
    private const string Herkes = "(Herkes)";
    private ChatIstemci? _istemci;
    private bool _baglaniyor;

    public IstemciForm()
    {
        InitializeComponent();
        txtKullaniciAdi.Text = "Kullanici" + Random.Shared.Next(10, 99);
        DurumGuncelle();
    }

    private async void btnBaglan_Click(object? sender, EventArgs e)
    {
        if (_istemci?.Bagli == true || _baglaniyor) return;
        var hata = KullaniciAdiDogrulayici.Dogrula(txtKullaniciAdi.Text);
        if (hata is not null)
        {
            errorProvider.SetError(txtKullaniciAdi, hata);
            MessageBox.Show(this, hata, "Geçersiz kullanıcı adı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        errorProvider.SetError(txtKullaniciAdi, "");

        var istemci = new ChatIstemci();
        istemci.MesajAlindi += (_, m) => this.UIdaCalistir(() => UiYardimci.MesajEkle(rtbMesajlar, m, istemci.KullaniciAdi));
        istemci.KullanicilarGuncellendi += (_, liste) => this.UIdaCalistir(() => KullanicilariGoster(liste));
        istemci.BaglantiKesildi += (_, neden) => this.UIdaCalistir(() => BaglantiKoptu(neden));

        _baglaniyor = true;
        DurumGuncelle();
        lblDurumMetni.Text = $"{txtSunucu.Text}:{nudPort.Value} adresine bağlanılıyor...";
        try
        {
            await istemci.BaglanAsync(txtSunucu.Text, (int)nudPort.Value, txtKullaniciAdi.Text);
            _istemci = istemci;
            UiYardimci.MesajEkle(rtbMesajlar, Mesaj.Sistem($"{txtSunucu.Text}:{nudPort.Value} sunucusuna '{istemci.KullaniciAdi}' olarak bağlandınız."));
            txtMesaj.Focus();
        }
        catch (ChatBaglantiException ex)
        {
            // Bağlantı hataları uygulamayı kapatmaz; kullanıcıya bildirilir
            UiYardimci.MesajEkle(rtbMesajlar, Mesaj.Sistem("Bağlantı hatası: " + ex.Message));
            MessageBox.Show(this, ex.Message, "Bağlanılamadı", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            _baglaniyor = false;
            DurumGuncelle();
        }
    }

    private async void btnKes_Click(object? sender, EventArgs e)
    {
        if (_istemci is null) return;
        await _istemci.BaglantiyiKesAsync();
        UiYardimci.MesajEkle(rtbMesajlar, Mesaj.Sistem("Bağlantıyı kestiniz."));
        _istemci = null;
        KullanicilariGoster(Array.Empty<string>());
        DurumGuncelle();
    }

    private async void btnGonder_Click(object? sender, EventArgs e)
    {
        if (_istemci?.Bagli != true || string.IsNullOrWhiteSpace(txtMesaj.Text)) return;
        string? alici = lstKullanicilar.SelectedItem is string s && s != Herkes ? s : null;
        try
        {
            await _istemci.GonderAsync(txtMesaj.Text, alici);
            txtMesaj.Clear();
        }
        catch (ChatBaglantiException ex)
        {
            UiYardimci.MesajEkle(rtbMesajlar, Mesaj.Sistem("Gönderilemedi: " + ex.Message));
        }
        txtMesaj.Focus();
    }

    private void txtMesaj_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter && !e.Shift)
        {
            e.SuppressKeyPress = true;
            btnGonder.PerformClick();
        }
    }

    private void BaglantiKoptu(string neden)
    {
        UiYardimci.MesajEkle(rtbMesajlar, Mesaj.Sistem("Bağlantı kesildi: " + neden));
        _istemci = null;
        KullanicilariGoster(Array.Empty<string>());
        DurumGuncelle();
        MessageBox.Show(this, neden, "Bağlantı kesildi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    private void KullanicilariGoster(IReadOnlyList<string> liste)
    {
        var secili = lstKullanicilar.SelectedItem as string;
        lstKullanicilar.BeginUpdate();
        lstKullanicilar.Items.Clear();
        lstKullanicilar.Items.Add(Herkes);
        foreach (var k in liste) lstKullanicilar.Items.Add(k);
        lstKullanicilar.SelectedItem = secili != null && lstKullanicilar.Items.Contains(secili) ? secili : Herkes;
        lstKullanicilar.EndUpdate();
        grpKullanicilar.Text = $"Çevrimiçi ({liste.Count})";
    }

    private void lstKullanicilar_SelectedIndexChanged(object? sender, EventArgs e)
    {
        var alici = lstKullanicilar.SelectedItem as string;
        lblAlici.Text = alici is null || alici == Herkes ? "Alıcı: herkes" : $"Alıcı: {alici} (özel mesaj)";
        lblAlici.ForeColor = alici is null || alici == Herkes ? SystemColors.ControlText : Color.DarkMagenta;
    }

    private void btnGecmisKaydet_Click(object? sender, EventArgs e)
    {
        if (rtbMesajlar.TextLength == 0) return;
        saveFileDialog.FileName = $"sohbet-gecmisi-{txtKullaniciAdi.Text}-{DateTime.Now:yyyyMMdd-HHmmss}.txt";
        if (saveFileDialog.ShowDialog(this) != DialogResult.OK) return;
        try
        {
            File.WriteAllText(saveFileDialog.FileName, rtbMesajlar.Text, new System.Text.UTF8Encoding(true));
            lblDurumMetni.Text = "Geçmiş kaydedildi: " + saveFileDialog.FileName;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            MessageBox.Show(this, ex.Message, "Kaydedilemedi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void DurumGuncelle()
    {
        bool bagli = _istemci?.Bagli == true;
        btnBaglan.Enabled = !bagli && !_baglaniyor;
        btnKes.Enabled = bagli;
        txtSunucu.Enabled = nudPort.Enabled = txtKullaniciAdi.Enabled = !bagli && !_baglaniyor;
        txtMesaj.Enabled = btnGonder.Enabled = bagli;
        lblBaglanti.Text = bagli ? "●  BAĞLI" : _baglaniyor ? "…  BAĞLANIYOR" : "■  BAĞLI DEĞİL";
        lblBaglanti.BackColor = bagli ? Color.FromArgb(30, 140, 70) : _baglaniyor ? Color.DarkGoldenrod : Color.FromArgb(110, 110, 110);
        if (!_baglaniyor) lblDurumMetni.Text = bagli ? $"Bağlı: {txtSunucu.Text}:{nudPort.Value} — kullanıcı: {_istemci!.KullaniciAdi}" : "Bağlı değil.";
        Text = bagli ? $"YMH219 Chat — {_istemci!.KullaniciAdi}" : "YMH219 Chat İstemci";
    }

    private async void IstemciForm_FormClosing(object? sender, FormClosingEventArgs e)
    {
        if (_istemci?.Bagli != true) return;
        e.Cancel = true;
        var i = _istemci;
        _istemci = null;
        await i.BaglantiyiKesAsync();
        Close();
    }
}
