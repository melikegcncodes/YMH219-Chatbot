using System;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;

namespace Chatbot
{
    public partial class Form1 : Form
    {
        private readonly ChatServisi servis = new ChatServisi();
        private readonly CancellationTokenSource kapanis = new CancellationTokenSource();
        private readonly RichTextBox sohbet = new RichTextBox();
        private readonly TextBox mesaj = new TextBox();
        private readonly Button gonder = new Button();
        private readonly Button yeniSohbet = new Button();
        private readonly Label durum = new Label();
        private bool islemSuruyor;
        private bool kapaniyor;

        public Form1()
        {
            InitializeComponent();
            // Bu örnekte arayüz burada oluşturulur; Design görünümü boş olabilir.
            Controls.Clear();
            Text = "Melike’nin Sohbet Atölyesi";
            Font = new Font("Segoe UI", 10F);
            BackColor = Color.FromArgb(246, 243, 251);
            ClientSize = new Size(900, 680);
            MinimumSize = new Size(700, 600);
            StartPosition = FormStartPosition.CenterScreen;
            var alan = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, Padding = new Padding(24), ColumnCount = 1, RowCount = 6
            };
            alan.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            alan.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            alan.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            alan.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            alan.RowStyles.Add(new RowStyle(SizeType.Absolute, 96F));
            alan.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            alan.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            alan.Controls.Add(new Label
            {
                Text = "Melike’nin Sohbet Atölyesi", Font = new Font("Segoe UI", 18F, FontStyle.Bold),
                ForeColor = Color.FromArgb(65, 42, 92), AutoSize = true, Margin = new Padding(0, 0, 0, 8)
            }, 0, 0);
            alan.Controls.Add(new Label
            {
                Text = "Yerel model: " + ChatServisi.ModelGorunenAdi + " · Göndermek için Ctrl+Enter",
                AutoSize = true, Margin = new Padding(0, 0, 0, 18)
            }, 0, 1);
            sohbet.Name = "txtSohbet";
            sohbet.AccessibleName = "Konuşma geçmişi";
            sohbet.Dock = DockStyle.Fill;
            sohbet.ReadOnly = true;
            sohbet.BackColor = Color.White;
            sohbet.BorderStyle = BorderStyle.None;
            sohbet.DetectUrls = false;
            sohbet.Margin = new Padding(0, 0, 0, 14);
            alan.Controls.Add(sohbet, 0, 2);
            mesaj.Name = "txtMesaj";
            mesaj.AccessibleName = "Gönderilecek mesaj";
            mesaj.Dock = DockStyle.Fill;
            mesaj.Multiline = true;
            mesaj.ScrollBars = ScrollBars.Vertical;
            mesaj.MaxLength = 2000;
            mesaj.Margin = new Padding(0, 0, 0, 14);
            alan.Controls.Add(mesaj, 0, 3);
            var dugmeler = new FlowLayoutPanel
            {
                AutoSize = true, Dock = DockStyle.Fill, Margin = new Padding(0, 0, 0, 12)
            };
            DugmeHazirla(gonder, "Gönder", true);
            DugmeHazirla(yeniSohbet, "Yeni Sohbet", false);
            gonder.Name = "btnGonder";
            yeniSohbet.Name = "btnYeniSohbet";
            dugmeler.Controls.Add(gonder);
            dugmeler.Controls.Add(yeniSohbet);
            alan.Controls.Add(dugmeler, 0, 4);
            durum.Name = "lblDurum";
            durum.Text = "Durum: Hazır. Bir mesaj yazabilirsin.";
            durum.AutoSize = true;
            durum.Dock = DockStyle.Fill;
            alan.Controls.Add(durum, 0, 5);
            Controls.Add(alan);
            gonder.Click += Gonder_Click;
            yeniSohbet.Click += YeniSohbet_Click;
            mesaj.KeyDown += Mesaj_KeyDown;
        }

        private static void DugmeHazirla(Button dugme, string yazi, bool birincil)
        {
            dugme.Text = yazi;
            dugme.AutoSize = true;
            dugme.MinimumSize = new Size(140, 44);
            dugme.Padding = new Padding(12, 6, 12, 6);
            dugme.FlatStyle = FlatStyle.Flat;
            dugme.FlatAppearance.BorderSize = 0;
            dugme.BackColor = birincil ? Color.FromArgb(116, 80, 177) : Color.FromArgb(231, 222, 245);
            dugme.ForeColor = birincil ? Color.White : Color.FromArgb(65, 42, 92);
            dugme.UseVisualStyleBackColor = false;
            dugme.Margin = new Padding(0, 0, 12, 0);
        }

        private async void Gonder_Click(object? sender, EventArgs e)
        {
            if (islemSuruyor) return;
            string metin = mesaj.Text.Trim();
            if (metin.Length == 0) { Uyari("Lütfen bir mesaj yaz."); return; }
            islemSuruyor = true;
            DugmeleriGuncelle();
            durum.Text = "Durum: Yanıt hazırlanıyor… İlk istek biraz sürebilir.";
            try
            {
                string yanit = await servis.MesajGonderAsync(metin, kapanis.Token);
                if (kapaniyor || IsDisposed) return;
                MesajEkle("Sen", metin);
                MesajEkle("Bot", yanit);
                mesaj.Clear();
                durum.Text = "Durum: Yanıt alındı.";
            }
            catch (OperationCanceledException)
            {
                if (!kapaniyor && !IsDisposed) durum.Text = "Durum: İstek iptal edildi.";
            }
            catch (SohbetHatasi hata)
            {
                if (!kapaniyor && !IsDisposed) Uyari(hata.Message);
            }
            catch (Exception)
            {
                if (!kapaniyor && !IsDisposed) Uyari("İşlem tamamlanamadı. Ollama sunucusunu kontrol edip yeniden dene.");
            }
            finally
            {
                islemSuruyor = false;
                if (kapaniyor) servis.Dispose();
                else if (!IsDisposed) { DugmeleriGuncelle(); mesaj.Focus(); }
            }
        }

        private void MesajEkle(string kim, string metin)
        {
            sohbet.AppendText(kim + ": " + metin + Environment.NewLine + Environment.NewLine);
            sohbet.SelectionStart = sohbet.TextLength;
            sohbet.ScrollToCaret();
        }

        private void YeniSohbet_Click(object? sender, EventArgs e)
        {
            if (islemSuruyor || !servis.GecmisiTemizle()) return;
            sohbet.Clear();
            mesaj.Clear();
            durum.Text = "Durum: Yeni sohbet başlatıldı. Önceki bağlam temizlendi.";
            mesaj.Focus();
        }

        private void Mesaj_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                if (!islemSuruyor) gonder.PerformClick();
            }
        }

        private void DugmeleriGuncelle()
        {
            gonder.Enabled = !islemSuruyor;
            yeniSohbet.Enabled = !islemSuruyor;
            mesaj.Enabled = !islemSuruyor;
            gonder.Text = islemSuruyor ? "Bekleniyor…" : "Gönder";
        }

        private void Uyari(string metin)
        {
            durum.Text = "Durum: İşlem tamamlanamadı.";
            MessageBox.Show(this, metin, "Sohbet", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            if (!e.Cancel) { kapaniyor = true; kapanis.Cancel(); }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            if (!islemSuruyor) servis.Dispose();
            kapanis.Dispose();
            base.OnFormClosed(e);
        }
    }
}
