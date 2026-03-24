using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Data.Common;

namespace Öğrenci_Not_Sistemi
{
    public partial class FrmDuyuruEkle : Form
    {
        public FrmDuyuruEkle()
        {
            InitializeComponent();
        }

        sqlbaglantisi bgln = new sqlbaglantisi();

        private void button2_Click(object sender, EventArgs e)
        {
            FrmDuyuruListesi fr = new FrmDuyuruListesi();
            fr.Show();
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            this.Close();

        }

        private void FrmDuyuruEkle_Load(object sender, EventArgs e)
        {
            SqlCommand komut1 = new SqlCommand("Select MudurID,Ad + ' ' + Soyad As AdSoyad from Tbl_Mudur", bgln.baglan());

            SqlDataAdapter da = new SqlDataAdapter(komut1);
            DataTable dt = new DataTable();

            da.Fill(dt);
            CmbKimden.DataSource = dt;
            

            CmbKimden.DisplayMember = "AdSoyad";
            CmbKimden.ValueMember = "MudurID";

            SqlCommand komut2 = new SqlCommand("Select Unvan from Tbl_Mudur",bgln.baglan());
            SqlDataAdapter da2 = new SqlDataAdapter(komut2);
            DataTable dt2 = new DataTable();
            da2.Fill(dt2);

            CmbUnvan.DataSource = dt2;

            CmbUnvan.DisplayMember = "Unvan";
            CmbUnvan.ValueMember = "Unvan";

        }

        private void BtnGonder_Click(object sender, EventArgs e)
        {
            

            SqlCommand komut3 = new SqlCommand("insert into Tbl_Duyurular (Kimden,Tarih,Duyuru,Konu) values " +
                "(@p1,@p2,@p3,@p4) ",bgln.baglan());

            komut3.Parameters.AddWithValue("@p1", CmbKimden.SelectedValue);
            komut3.Parameters.AddWithValue("@p2", DateTimeTarih.Value);
            komut3.Parameters.AddWithValue("@p3", RchDuyuru.Text);
            komut3.Parameters.AddWithValue("@p4", TxtKonu.Text);

            komut3.ExecuteNonQuery();

            MessageBox.Show("Duyurunuz Oluşturuldu","Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

            bgln.baglan().Close();
        }
    }
}
