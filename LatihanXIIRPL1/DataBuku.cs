using MySql.Data.MySqlClient;
using System;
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
    public partial class DataBuku : Form
    {
        string koneksi = "server=localhost;database=dbperpus;uid=root;pwd=;";

        public DataBuku()
        {
            InitializeComponent();
        }

        private void refreshData()
        {
            MySqlConnection conn = new MySqlConnection("server=localhost;database=dbperpus;uid=root;pwd=;");
            try
            {
                conn.Open();
                string query = "Select * From buku Order by id desc";
                MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dgvBuku.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Server Database mysql error : " + ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void Kembalibutton_Click(object sender, EventArgs e)
        {
            var pilihan = MessageBox.Show("Yakin tutup form?", "Konfirmasi", MessageBoxButtons.YesNo);
            if (pilihan == DialogResult.Yes)
            {
                MenuUtama MenuUtama = new MenuUtama();
                MenuUtama.Show();
                this.Close();
            }
        }

        private void IdtextBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void Simpanbutton_Click(object sender, EventArgs e)
        {
            if (txtISBN.Text == "")
            {
                MessageBox.Show("Silahkan Isi ISBN!");
                txtISBN.Focus();
                return;
            }

            if (txtPengarang.Text == "")
            {
                MessageBox.Show("Silahkan isi Pengarang!!");
                txtPengarang.Focus();
                return;
            }

            if (txtJudulBuku.Text == "")
            {
                MessageBox.Show("Silahkan isi Judul Buku!!");
                txtJudulBuku.Focus();
                return;
            }

            if (txtPenerbit.Text == "")
            {
                MessageBox.Show("Silahkan Isi Penerbit!!");
                txtPenerbit.Focus();
                return;
            }

            if (txtTahunTerbit.Text == "")
            {
                MessageBox.Show("Silahkan Isi Tahun Terbit!!");
                txtTahunTerbit.Focus();
                return;
            }

            MySqlConnection conn = new MySqlConnection("server = localhost; database = dbperpus; uid=root; pwd= ;");
            try
            {
                conn.Open();
                string query = "INSERT INTO buku (isbn, pengarang, judulbuku, penerbit, tahunterbit) VALUES (@isbn, @pengarang, @judulbuku, @penerbit, @tahunterbit)";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@isbn", txtISBN.Text);
                cmd.Parameters.AddWithValue("@pengarang", txtPengarang.Text);
                cmd.Parameters.AddWithValue("@judulbuku", txtJudulBuku.Text);
                cmd.Parameters.AddWithValue("@penerbit", txtPenerbit.Text);
                cmd.Parameters.AddWithValue("@tahunterbit", txtTahunTerbit.Text);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Data Berhasil Disimpan");
                refreshData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }
            
            MessageBox.Show("Simpan Berhasil!!");

            txtISBN.Clear();
            txtPengarang.Clear();
            txtJudulBuku.Clear();
            txtPenerbit.Clear();
            txtTahunTerbit.Clear();


            txtISBN.Focus();
        }

        private void btnkmbali_Click(object sender, EventArgs e)
        {
            var pilihan = MessageBox.Show("tutup form?",
                    "Konfirmasi", MessageBoxButtons.YesNo);


            if (pilihan == DialogResult.Yes)
            {
                Close();
            }

            if (pilihan == DialogResult.No)
            {

            }

        }


        private void DataBuku_Load(object sender, EventArgs e)
        {
            refreshData();
        }

        private void btnHapus_Click(object sender, EventArgs e)
        {
            string isbn = dgvBuku.SelectedRows[0].Cells[1].Value.ToString();

            MySqlConnection conn = new MySqlConnection("server=localhost;database=dbperpus;uid=root;pwd=;");
            try
            {
                conn.Open();
                string query = "DELETE FROM buku WHERE isbn = @isbn";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@isbn", isbn);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Hapus Data Berhasil;");
                refreshData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Server Database mysql error: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }

        }

        private void dgvBuku_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
