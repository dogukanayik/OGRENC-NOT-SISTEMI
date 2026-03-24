using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Öğrenci_Not_Sistemi
{
    public partial class FrmYonetimSecim : Form
    {
        public FrmYonetimSecim()
        {
            InitializeComponent();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            OgretmenEkle fr = new OgretmenEkle();
            fr.Show();
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            FrmDuyuruEkle fr = new FrmDuyuruEkle();
            fr.Show();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            FrmOgrenciIslemleri fr = new FrmOgrenciIslemleri();
            fr.Show();
            this.Hide();
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            FrmMudurDashboard fr = new FrmMudurDashboard(); 
            fr.Show();  
        }
    }
}
