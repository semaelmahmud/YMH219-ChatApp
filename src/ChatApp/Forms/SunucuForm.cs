using System.Net;
using ChatApp.Core;

namespace ChatApp.Forms;

/// <summary>Sunucu penceresi: başlat/durdur, bağlı istemcilerin listesi, sohbet günlüğü ve duyuru gönderme.</summary>
public partial class SunucuForm : Form
{
    private ChatSunucu? _sunucu;

    public SunucuForm()
    {
        InitializeComponent();
        DurumGuncelle();
    }

    private void btnBaslat_Click(object? sender, EventArgs e)
    {
        var adres = chkYerelAg.Checked ? IPAddress.Any : IPAddress.Loopback;
        var sunucu = new ChatSunucu();
        sunucu.Gunluk += (_, s) => this.UIdaCalistir(() => GunlukYaz(s));
        sunucu.MesajIletildi += (_, m) => this.UIdaCalistir(() => UiYardimci.MesajEkle(rtbSohbet, m));
        sunucu.IstemciBaglandi += (_, _) => this.UIdaCalistir(IstemciListesiniYenile);
        sunucu.IstemciAyrildi += (_, _) => this.UIdaCalistir(IstemciListesiniYenile);
        try
        {
            sunucu.Baslat(adres, (int)nudPort.Value);
            _sunucu = sunucu;
        }
        catch (Exception ex) when (ex is ChatBaglantiException or ArgumentException)
        {
            MessageBox.Show(this, ex.Message, "Sunucu başlatılamadı", MessageBoxButtons.OK, MessageBoxIcon.Error);
            GunlukYaz("HATA: " + ex.Message);
        }
        DurumGuncelle();
    }

    private async void btnDurdur_Click(object? sender, EventArgs e) => await DurdurAsync();

    private async Task DurdurAsync()
    {
        if (_sunucu is null) return;
        btnDurdur.Enabled = false;
        await _sunucu.DurdurAsync();
        _sunucu = null;
        IstemciListesiniYenile();
        DurumGuncelle();
    }

    private async void btnDuyuru_Click(object? sender, EventArgs e)
    {
        if (_sunucu is null || string.IsNullOrWhiteSpace(txtDuyuru.Text)) return;
        await _sunucu.DuyuruGonderAsync(txtDuyuru.Text.Trim());
        txtDuyuru.Clear();
        txtDuyuru.Focus();
    }

    private void txtDuyuru_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; btnDuyuru.PerformClick(); }
    }

    private void btnGecmisKaydet_Click(object? sender, EventArgs e)
    {
        if (_sunucu is null && rtbSohbet.TextLength == 0) return;
        saveFileDialog.FileName = $"sohbet-gecmisi-sunucu-{DateTime.Now:yyyyMMdd-HHmmss}.txt";
        if (saveFileDialog.ShowDialog(this) != DialogResult.OK) return;
        try
        {
            File.WriteAllText(saveFileDialog.FileName, rtbSohbet.Text, new System.Text.UTF8Encoding(true));
            GunlukYaz("Geçmiş kaydedildi: " + saveFileDialog.FileName);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            MessageBox.Show(this, ex.Message, "Kaydedilemedi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void IstemciListesiniYenile()
    {
        lvIstemciler.BeginUpdate();
        lvIstemciler.Items.Clear();
        if (_sunucu is not null)
        {
            foreach (var i in _sunucu.Istemciler)
            {
                var oge = new ListViewItem(i.KullaniciAdi);
                oge.SubItems.Add(i.UzakAdres);
                oge.SubItems.Add(i.BaglanmaZamani.ToString("HH:mm:ss"));
                oge.SubItems.Add(i.MesajSayisi.ToString());
                lvIstemciler.Items.Add(oge);
            }
        }
        SutunlariBoyutlandir();
        lvIstemciler.EndUpdate();
        lblIstemciSayisi.Text = $"Bağlı istemci: {lvIstemciler.Items.Count}";
    }

    /// <summary>
    /// Sütun genişliklerini başlık ve içerik metnine göre ayarlar
    /// (Tasarımcıdaki sabit genişlikler yüksek DPI ekranlarda dar kalıyordu).
    /// </summary>
    private void SutunlariBoyutlandir()
    {
        for (int i = 0; i < lvIstemciler.Columns.Count; i++)
        {
            lvIstemciler.AutoResizeColumn(i, ColumnHeaderAutoResizeStyle.HeaderSize);
            int baslik = lvIstemciler.Columns[i].Width;
            if (lvIstemciler.Items.Count > 0)
            {
                lvIstemciler.AutoResizeColumn(i, ColumnHeaderAutoResizeStyle.ColumnContent);
                lvIstemciler.Columns[i].Width = Math.Max(baslik, lvIstemciler.Columns[i].Width);
            }
        }
    }

    private void SunucuForm_Shown(object? sender, EventArgs e) => SutunlariBoyutlandir();

    private void tmrYenile_Tick(object? sender, EventArgs e)
    {
        // Mesaj sayılarını periyodik olarak güncelle
        if (_sunucu is not null) IstemciListesiniYenile();
    }

    private void DurumGuncelle()
    {
        bool calisiyor = _sunucu?.Calisiyor == true;
        btnBaslat.Enabled = !calisiyor;
        btnDurdur.Enabled = calisiyor;
        nudPort.Enabled = chkYerelAg.Enabled = !calisiyor;
        btnDuyuru.Enabled = txtDuyuru.Enabled = calisiyor;
        lblDurum.Text = calisiyor ? $"●  ÇALIŞIYOR — {_sunucu!.Adres}:{_sunucu.Port}" : "■  DURDURULDU";
        lblDurum.BackColor = calisiyor ? Color.FromArgb(30, 140, 70) : Color.FromArgb(110, 110, 110);
        Text = calisiyor ? $"YMH219 Chat Sunucu — port {_sunucu!.Port}" : "YMH219 Chat Sunucu";
    }

    private void GunlukYaz(string s) => lstGunluk.Items.Insert(0, $"[{DateTime.Now:HH:mm:ss}] {s}");

    private async void SunucuForm_FormClosing(object? sender, FormClosingEventArgs e)
    {
        if (_sunucu is null) return;
        e.Cancel = true;            // önce sunucuyu düzgünce kapat, sonra formu kapat
        await DurdurAsync();
        Close();
    }
}
