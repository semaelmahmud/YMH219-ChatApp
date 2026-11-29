using System.Diagnostics;

namespace ChatApp.Forms;

/// <summary>Uygulama başlangıcında sunucu veya istemci penceresi açmak için seçim ekranı.</summary>
public class BaslangicForm : Form
{
    private readonly Label _lblDurum;

    public BaslangicForm()
    {
        SuspendLayout();
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        Font = new Font("Segoe UI", 9F);
        Text = "YMH219 Chat — Başlangıç";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        AutoSize = true;
        AutoSizeMode = AutoSizeMode.GrowAndShrink;
        Padding = new Padding(16);

        var akis = new FlowLayoutPanel
        {
            FlowDirection = FlowDirection.TopDown,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            WrapContents = false,
            Dock = DockStyle.Fill
        };
        var baslik = new Label { Text = "İstemci-Sunucu Sohbet Uygulaması", Font = new Font("Segoe UI", 14F, FontStyle.Bold), AutoSize = true };
        var aciklama = new Label
        {
            Text = "Önce bir sunucu başlatın, sonra bir veya daha fazla istemci açın.\nHer pencere ayrı bir uygulama örneği (process) olarak açılır.",
            AutoSize = true, ForeColor = SystemColors.GrayText, Margin = new Padding(3, 6, 3, 12)
        };
        var btnSunucu = new Button { Text = "🖥  Sunucu Penceresi Aç", Size = new Size(420, 46) };
        var btnIstemci = new Button { Text = "💬  İstemci Penceresi Aç", Size = new Size(420, 46) };
        _lblDurum = new Label { AutoSize = true, ForeColor = Color.DarkGreen, Margin = new Padding(3, 10, 3, 3), Text = " " };

        btnSunucu.Click += (_, _) => Ac("--sunucu");
        btnIstemci.Click += (_, _) => Ac("--istemci");
        akis.Controls.Add(baslik);
        akis.Controls.Add(aciklama);
        akis.Controls.Add(btnSunucu);
        akis.Controls.Add(btnIstemci);
        akis.Controls.Add(_lblDurum);
        Controls.Add(akis);
        ResumeLayout(true);
    }

    private void Ac(string arguman)
    {
        try
        {
            Process.Start(new ProcessStartInfo(Environment.ProcessPath!, arguman) { UseShellExecute = false });
            _lblDurum.Text = arguman == "--sunucu" ? "Sunucu penceresi açıldı." : "İstemci penceresi açıldı.";
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, "Pencere açılamadı: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
