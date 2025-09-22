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
    public partial class MenuUtama : Form
    {
        public MenuUtama()
        {
            InitializeComponent();

        }

        private void menuToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void bukuToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DataBuku fs = new DataBuku();
            fs.ShowDialog();
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
                Close();
        }

        private void MenuUtama_FormClosing(object sender, FormClosingEventArgs e)
        {

        }

        private void anggotaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Anggota fs = new Anggota();
            fs.ShowDialog();
        }

        private void peminjamanToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Peminjaman fs = new Peminjaman();
            fs.ShowDialog();
        }
    }
}
