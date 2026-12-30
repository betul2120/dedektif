
using Npgsql;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace dedektif
{
    public partial class Form1 : Form
    {
        string connString = "Host=localhost;Username=postgres;Password=SİFRENİZ;Database=postgres";

        static readonly Color Zemin = Color.FromArgb(12, 17, 24);
        static readonly Color Kart = Color.FromArgb(22, 30, 44);
        static readonly Color Koyu = Color.FromArgb(15, 22, 33);
        static readonly Color Yazi = Color.FromArgb(226, 232, 240);
        static readonly Color Sari = Color.FromArgb(245, 158, 11);

        RichTextBox metin = new RichTextBox { Dock = DockStyle.Fill, ReadOnly = true, BorderStyle = BorderStyle.None, BackColor = Koyu, ForeColor = Yazi, Font = new Font("Consolas", 10F) };
        ListBox sorular = new ListBox { Dock = DockStyle.Bottom, Height = 150, BackColor = Kart, ForeColor = Yazi, Font = new Font("Segoe UI", 10F) };
        Label aktif = new Label { Dock = DockStyle.Fill, Text = "Aktif Şüpheli: -", ForeColor = Color.Gray };
        FlowLayoutPanel liste = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false, AutoScroll = true };
        Supheli secili;

        public Form1()
        {
            InitializeComponent();
            Controls.Clear();
            Text = "Dedektiflik ve Vaka Çözme Sistemi - Vaka #01";
            Size = new Size(1100, 680);
            WindowState = FormWindowState.Maximized;
            BackColor = Zemin;
            Font = new Font("Segoe UI", 9.5F);

            var ust = new Panel { Dock = DockStyle.Top, Height = 72, Padding = new Padding(18, 10, 18, 10), BackColor = Kart };
            ust.Controls.Add(aktif);
            ust.Controls.Add(new Label { Dock = DockStyle.Top, Height = 28, Text = "KAYIP ŞEFİN GİZEMİ — VAKA DOSYASI", ForeColor = Color.White, Font = new Font("Segoe UI", 13F, FontStyle.Bold) });

            var alt = new Panel { Dock = DockStyle.Bottom, Height = 62, Padding = new Padding(16, 10, 16, 10), BackColor = Kart };
            var tutukla = Buton("VAKAYI ÇÖZ / TUTUKLA", Sari, Color.Black);
            var sorgula = Buton("Şüpheliyi Sorgula", Koyu, Yazi);
            tutukla.Dock = sorgula.Dock = DockStyle.Right;
            tutukla.Click += KararVer;
            sorgula.Click += Sorgula;
            alt.Controls.Add(tutukla);
            alt.Controls.Add(new Panel { Dock = DockStyle.Right, Width = 10 });
            alt.Controls.Add(sorgula);

            var orta = new Panel { Dock = DockStyle.Fill };
            orta.Controls.Add(metin);
            orta.Controls.Add(sorular);

            var notlar = new Label { Dock = DockStyle.Fill, ForeColor = Yazi, Text = "1. Soldan şüpheli seç.\n2. 'Şüpheliyi Sorgula' ile kaydı çek.\n3. 'VAKAYI ÇÖZ / TUTUKLA' ile kararı ver." };

            var tablo = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 1, Padding = new Padding(10) };
            tablo.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            foreach (var oran in new[] { 27F, 45F, 28F })
                tablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, oran));
            tablo.Controls.Add(Kolon("ŞÜPHELİLER", liste), 0, 0);
            tablo.Controls.Add(Kolon("İFADE & SORULAR", orta), 1, 0);
            tablo.Controls.Add(Kolon("DOSYA NOTLARI", notlar), 2, 0);

            Controls.Add(tablo);
            Controls.Add(alt);
            Controls.Add(ust);

            sorular.SelectedIndexChanged += SoruSec;

            Oku("SELECT baslik, hikaye_metni FROM senaryo WHERE senaryo_id = @id", 1,
                r => metin.AppendText(r["baslik"] + "\n\n" + r["hikaye_metni"] + "\n\n"));

            Oku("SELECT * FROM supheliler WHERE supheli_id >= @id ORDER BY supheli_id", 1, r =>
                SupheliEkle(new Supheli
                {
                    Id = (int)r["supheli_id"],
                    Ad = r["ad"].ToString(),
                    Unvan = r["unvan"].ToString(),
                    SucluMu = (bool)r["suclu_mu"]
                }));
        }

        private void Form1_Load(object sender, EventArgs e) { }

        private Button Buton(string yazi, Color arka, Color renk)
        {
            return new Button { Text = yazi, Width = 200, Height = 32, BackColor = arka, ForeColor = renk, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold) };
        }

        private Panel Kolon(string baslik, Control icerik)
        {
            var p = new Panel { Dock = DockStyle.Fill, Margin = new Padding(6), Padding = new Padding(12), BackColor = Kart };
            p.Controls.Add(icerik);
            p.Controls.Add(new Label { Dock = DockStyle.Top, Height = 28, Text = baslik, UseMnemonic = false, ForeColor = Sari, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold) });
            return p;
        }

        private void SupheliEkle(Supheli s)
        {
            var kart = new Panel { Width = 220, Height = 80, BackColor = Koyu, Margin = new Padding(0, 0, 0, 10) };
            var sec = Buton("Seç", Kart, Yazi);
            sec.SetBounds(10, 40, 140, 30);
            sec.Click += (o, e) =>
            {
                secili = s;
                sorular.Items.Clear();
                aktif.Text = "Aktif Şüpheli: " + s.Ad + " (#" + s.Id + ")";
            };
            kart.Controls.Add(new Label { Left = 10, Top = 10, Width = 200, Text = s.Ad + " (#" + s.Id + ")", ForeColor = Color.White, Font = new Font("Segoe UI", 10.5F, FontStyle.Bold) });
            kart.Controls.Add(sec);
            liste.Controls.Add(kart);
        }

        private void Oku(string sql, int id, Action<NpgsqlDataReader> satir)
        {
            try
            {
                using (var conn = new NpgsqlConnection(connString))
                {
                    conn.Open();
                    using (var cmd = new NpgsqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("id", id);
                        using (var r = cmd.ExecuteReader())
                            while (r.Read()) satir(r);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veritabanı hatası: " + ex.Message);
            }
        }

        private void Sorgula(object sender, EventArgs e)
        {
            if (secili == null) { MessageBox.Show("Önce bir şüpheli seçin."); return; }
            sorular.Items.Clear();
            metin.AppendText("[ " + secili.Unvan + " " + secili.Ad + " sorgu odasına alındı ]\n\n");
            Oku("SELECT soru, cevap FROM diyaloglar WHERE supheli_id = @id ORDER BY diyalog_id", secili.Id,
                r => sorular.Items.Add(new Diyalog { Soru = r["soru"].ToString(), Cevap = r["cevap"].ToString() }));
        }

        private void SoruSec(object sender, EventArgs e)
        {
            var d = sorular.SelectedItem as Diyalog;
            if (d == null) return;
            metin.AppendText("Müfettiş Yasin: " + d.Soru + "\nŞüpheli: " + d.Cevap + "\n\n");
            metin.ScrollToCaret();
        }

        private void KararVer(object sender, EventArgs e)
        {
            if (secili == null) { MessageBox.Show("Önce bir şüpheli seçin."); return; }
            MessageBox.Show(secili.SucluMu
                ? "TEBRİKLER! Katili yakaladınız.\n" + secili.Tanit()
                : "HATALI KARAR! Bu kişi masumdu.\n" + secili.Tanit());
        }
    }

    public class Kisi
    {
        public string Ad { get; set; }
        public string Unvan { get; set; }
        public virtual string Tanit() => Unvan + " " + Ad;
    }

    public class Supheli : Kisi
    {
        public int Id { get; set; }
        public bool SucluMu { get; set; }
        public override string Tanit() => "Şüpheli: " + base.Tanit();
    }

    public class Diyalog
    {
        public string Soru { get; set; }
        public string Cevap { get; set; }
        public override string ToString() => Soru;
    }
}