using MySql.Data.MySqlClient;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LatihanXIIRPL1
{
    public partial class Anggota : Form
    {

        string koneksiString = "server=localhost;database=dbperpus;uid=root;pwd=;";
        MySqlConnection koneksi;

        public Anggota()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void Anggota_Load(object sender, EventArgs e)
        {

        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnSimpan_Click(object sender, EventArgs e)
        {
            string jk = rbLaki.Checked ? "Laki - Laki" : "Perempuan";
            try
            {
                koneksi = new MySqlConnection(koneksiString);
                koneksi.Open();

                string query = "INSERT INTO anggota (id_anggota,nama,alamat,jenis_kelamin,tanggal_lahir,telepon,jurusan)" +
                    "VALUES (@id,@nama,@alamat,@jk,@tgl,@telepon,@jurusan)";

                MySqlCommand cmd = new MySqlCommand(query, koneksi);
                cmd.Parameters.AddWithValue("@id", txtIDAnggota.Text);
                cmd.Parameters.AddWithValue("@nama", txtNama.Text);
                cmd.Parameters.AddWithValue("@alamat", txtAlamat.Text);
                cmd.Parameters.AddWithValue("@jk", jk);
                cmd.Parameters.AddWithValue("@tgl", dtpTanggalLahir.Value.ToString("yyyy-MM-dd"));
                cmd.Parameters.AddWithValue("@telepon", txtTelepon.Text);
                cmd.Parameters.AddWithValue("@jurusan", cbJurusan.Text);

                cmd.ExecuteNonQuery();
                MessageBox.Show("Data berhasil disimpan!", "Informasi");

                TampilData();
            }

            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                if (koneksi != null)
                    koneksi.Close();
            }
        }

        private void TampilData()
        {
            try
            {
                koneksi = new MySqlConnection(koneksiString);
                koneksi.Open();

                string query = "SELECT*FROM anggota";
                MySqlDataAdapter adapter = new MySqlDataAdapter(query, koneksi);
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                dgvTampilData.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                if (koneksi != null)
                    koneksi.Close();
            }
        }

        private void dgvTampilData_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnHapus_Click(object sender, EventArgs e)
        {
            if (dgvTampilData.SelectedRows.Count > 0)
            {
                string id = dgvTampilData.SelectedRows[0].Cells["id_anggota"].Value.ToString();

                try
                {
                    koneksi = new MySqlConnection(koneksiString);
                    koneksi.Open();

                    string query = "DELETE FROM anggota WHERE id_anggota=@id";
                    MySqlCommand cmd = new MySqlCommand(query, koneksi);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Data Berhasil Dihapus!", "Informasi");
                    TampilData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
                finally
                {
                    if (koneksi != null)
                        koneksi.Close();
                }
            }
        }

        private void btnKeluar_Click(object sender, EventArgs e)
        {
            var pilihan = MessageBox.Show("Yakin tutup form?", "Konfirmasi", MessageBoxButtons.YesNo);
            if (pilihan == DialogResult.Yes)
            {
                MenuUtama MenuUtama = new MenuUtama();
                MenuUtama.Show();
                this.Close();
            }
        }
    }
}
