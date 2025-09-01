namespace tiket_bioskop
{
    public partial class Form1 : Form
    {
        private List<string> kursiDipilih = new List<string>();

        public Form1()
        {
            InitializeComponent();

            // Hubungkan semua tombol kursi ke event Seat_Click
            foreach (Control ctrl in gbkursi.Controls)
            {
                if (ctrl is Button && (ctrl.Name.StartsWith("btna") || ctrl.Name.StartsWith("btnb")))
                {
                    Button btn = (Button)ctrl;
                    btn.Click += Seat_Click;
                }
            }
            // Hubungkan tombol Hitung dan Reset
            btnhitung.Click += btnhitung_Click;
            btnreset.Click += btnreset_Click;
        }

        private void Seat_Click(object? sender, EventArgs e)
        {
            if (sender is Button btn)
            {
                string kursi = btn.Text;

                if (kursiDipilih.Contains(kursi))
                {
                    kursiDipilih.Remove(kursi);
                    btn.BackColor = SystemColors.Control; // reset warna
                }
                else
                {
                    kursiDipilih.Add(kursi);
                    btn.BackColor = Color.LightGreen; // tandai dipilih
                }
            }
        }

        private void btnhitung_Click(object? sender, EventArgs e)
        {
            if (cbfilm.SelectedItem == null || cbjam.SelectedItem == null)
            {
                MessageBox.Show("Lengkapi pilihan Film dan Jam!", "Peringatan",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!rbreguler.Checked && !rbpremium.Checked)
            {
                MessageBox.Show("Pilih tipe tiket (Reguler / Premium)!", "Peringatan",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (kursiDipilih.Count == 0)
            {
                MessageBox.Show("Pilih minimal 1 kursi!", "Peringatan",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string film = cbfilm.SelectedItem!.ToString()!;
            string jam = cbjam.SelectedItem!.ToString()!;
            string tipe = rbreguler.Checked ? "Reguler" : "Premium";
            int hargaTiket = rbreguler.Checked ? 35000 : 60000;

            int totalHarga = hargaTiket * kursiDipilih.Count;
            txttotal.Text = totalHarga.ToString("N0");

            rtxttotal.Clear();
            rtxttotal.AppendText("Ringkasan Pesanan:\n");
            rtxttotal.AppendText("------------------------------\n");
            rtxttotal.AppendText($"Film : {film}\n");
            rtxttotal.AppendText($"Jam  : {jam}\n");
            rtxttotal.AppendText($"Tipe : {tipe}\n");
            rtxttotal.AppendText($"Kursi: {string.Join(", ", kursiDipilih)}\n");
            rtxttotal.AppendText($"Total Harga: Rp {totalHarga:N0}\n");
        }

        private void btnreset_Click(object? sender, EventArgs e)
        {
            cbfilm.SelectedIndex = -1;
            cbjam.SelectedIndex = -1;
            rbreguler.Checked = false;
            rbpremium.Checked = false;
            kursiDipilih.Clear();
            txttotal.Clear();
            rtxttotal.Clear();

            // Reset warna semua tombol kursi
            foreach (Control ctrl in gbkursi.Controls)
            {
                if (ctrl is Button btn)
                {
                    btn.BackColor = SystemColors.Control;
                }
            }
        }
    }
}
