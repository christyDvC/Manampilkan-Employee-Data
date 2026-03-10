using System;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient; // WAJIB ADA: Library MySQL
using System.IO; // WAJIB ADA: Untuk mengecek file foto

namespace MidVispro
{
    public partial class Form1 : Form
    {
        // Setup koneksi ke database XAMPP
        string connectionString = "Server=localhost;Database=db_karyawan;Uid=root;Pwd=;";

        public Form1()
        {
            InitializeComponent();
        }

        private void btnCari_Click(object sender, EventArgs e)
        {
            string nikCari = txtNIK.Text;

            if (string.IsNullOrWhiteSpace(nikCari))
            {
                MessageBox.Show("Silakan masukkan NIK terlebih dahulu!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Menggunakan struktur 'using' agar koneksi otomatis ditutup setelah dipakai (Best Practice)
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    // Query untuk mencari karyawan
                    string query = "SELECT * FROM tb_data WHERE nik = @nik";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@nik", nikCari);

                    MySqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read()) // Jika data ditemukan
                    {
                        lblNama.Text = "Nama: " + reader["nama"].ToString();
                        lblJabatan.Text = "Jabatan: " + reader["jabatan"].ToString();

                        string fotoPath = reader["foto_path"].ToString();

                        // Cek apakah file foto benar-benar ada di Drive C
                        if (File.Exists(fotoPath))
                        {
                            picFoto.Image = Image.FromFile(fotoPath);
                        }
                        else
                        {
                            picFoto.Image = null;
                            MessageBox.Show("Data ditemukan, tapi file foto tidak ada di folder!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                    else // Jika NIK tidak ada di database
                    {
                        MessageBox.Show("Data Karyawan tidak ditemukan!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        lblNama.Text = "Nama: -";
                        lblJabatan.Text = "Jabatan: -";
                        picFoto.Image = null;
                    }
                }
                catch (Exception ex)
                {
                    // Menangkap error jika XAMPP mati atau query salah
                    MessageBox.Show("Terjadi kesalahan: " + ex.Message, "Error Koneksi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void lblJabatan_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void picFoto_Click(object sender, EventArgs e)
        {

        }
    }
}