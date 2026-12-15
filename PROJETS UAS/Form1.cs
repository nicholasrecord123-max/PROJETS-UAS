using System;
using System.Drawing;
using System.Windows.Forms;

namespace PROJETS_UAS
{
    public class Pelanggan
    {
        public string IdPelanggan { get; set; }
        public string Nama { get; set; }
        public string Alamat { get; set; }

        public Pelanggan(string idPelanggan, string nama, string alamat)
        {
            IdPelanggan = idPelanggan;
            Nama = nama;
            Alamat = alamat;
        }
    }

    public partial class Form1 : Form
    {
        private Label? lblJudul;
        private Label? lblId;
        private Label? lblNama;
        private Label? lblAlamat;
        private TextBox? txtId;
        private TextBox? txtNama;
        private TextBox? txtAlamat;
        private Button? btnSimpan;

        public Form1()
        {
            InitializeComponent();
            InisialisasiKomponen();
        }

        private void InisialisasiKomponen()
        {
            this.Text = "Aplikasi Data Pelanggan";
            this.Size = new Size(420, 270);
            this.StartPosition = FormStartPosition.CenterScreen;

            lblJudul = new Label();
            lblJudul.Text = "Input data Pelanggan";
            lblJudul.Font = new Font("Arial", 12, FontStyle.Bold);
            lblJudul.Location = new Point(115, 20);
            lblJudul.AutoSize = true;
            this.Controls.Add(lblJudul);

            lblId = new Label();
            lblId.Text = "Id";
            lblId.Location = new Point(60, 65);
            lblId.AutoSize = true;
            this.Controls.Add(lblId);

            txtId = new TextBox();
            txtId.Location = new Point(150, 62);
            txtId.Size = new Size(190, 25);
            this.Controls.Add(txtId);

            lblNama = new Label();
            lblNama.Text = "Nama";
            lblNama.Location = new Point(60, 100);
            lblNama.AutoSize = true;
            this.Controls.Add(lblNama);

            txtNama = new TextBox();
            txtNama.Location = new Point(150, 97);
            txtNama.Size = new Size(190, 25);
            this.Controls.Add(txtNama);

            lblAlamat = new Label();
            lblAlamat.Text = "Alamat";
            lblAlamat.Location = new Point(60, 135);
            lblAlamat.AutoSize = true;
            this.Controls.Add(lblAlamat);

            txtAlamat = new TextBox();
            txtAlamat.Location = new Point(150, 132);
            txtAlamat.Size = new Size(190, 25);
            this.Controls.Add(txtAlamat);

            btnSimpan = new Button();
            btnSimpan.Text = "Simpan";
            btnSimpan.Location = new Point(150, 175);
            btnSimpan.Size = new Size(90, 30);
            btnSimpan.Click += BtnSimpan_Click;
            this.Controls.Add(btnSimpan);
        }

        private void BtnSimpan_Click(object? sender, EventArgs e)
        {
            string id = txtId?.Text ?? "";
            string nama = txtNama?.Text ?? "";
            string alamat = txtAlamat?.Text ?? "";

            if (string.IsNullOrWhiteSpace(id) || string.IsNullOrWhiteSpace(nama) || string.IsNullOrWhiteSpace(alamat))
            {
                MessageBox.Show("Semua data harus diisi!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                Pelanggan pelangganBaru = new Pelanggan(id, nama, alamat);

                string pesan = "Data Pelanggan Berhasil Tersimpan!\n\n" +
                               $"ID Pelanggan : {pelangganBaru.IdPelanggan}\n" +
                               $"Nama            : {pelangganBaru.Nama}\n" +
                               $"Alamat          : {pelangganBaru.Alamat}";

                MessageBox.Show(pesan, "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);

                txtId?.Clear();
                txtNama?.Clear();
                txtAlamat?.Clear();
            }
        }
    }
}
