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
using System.Net.Configuration;
using System.IO;

namespace Öğrenci_Not_Sistemi
{
    public partial class OgretmenEkle : Form
    {
        sqlbaglantisi bgl = new sqlbaglantisi();


        public OgretmenEkle()
        {
            InitializeComponent();
        }

        private void OgretmenEkle_Load(object sender, EventArgs e)
        {
            SqlCommand komut1 = new SqlCommand("Select * from Tbl_Ogretmen", bgl.baglan());
            SqlDataAdapter da = new SqlDataAdapter(komut1);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;

            SqlCommand komut2 = new SqlCommand("SELECT * FROM Tbl_Dersler", bgl.baglan());
            SqlDataAdapter da2 = new SqlDataAdapter(komut2);
            DataTable dt2 = new DataTable();
            da2.Fill(dt2);

            CmbBrans.DataSource = dt2;
            CmbBrans.DisplayMember = "DersAd";
            CmbBrans.ValueMember = "DersID";

            bool durum;



        }

        private void button1_Click(object sender, EventArgs e)
        {
            SqlCommand komut2 = new SqlCommand("Select * from Tbl_Ogretmen",bgl.baglan());
            SqlDataAdapter da = new SqlDataAdapter(komut2);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            byte[] fotografdizisi = null;

            if (OgretmenResim.Image != null)
            {
                using (MemoryStream ms = new MemoryStream())
                {
                    OgretmenResim.Image.Save(ms,System.Drawing.Imaging.ImageFormat.Png);
                    fotografdizisi = ms.ToArray();
                }
            }

            bool durum;

            if (CmbDurum.Text == "Aktif")
            {
                durum = true;
            }
            else
            {
                durum = false;
            }



            SqlCommand komut3 = new SqlCommand("insert into Tbl_Ogretmen (OgretmenTC,OgretmenAd,OgretmenSoyad,OgretmenCinsiyet,OgretmenBrans,OgretmenTelefon," +
                "OgretmenEmail,OgretmenSifre,OgretmenDurum,Fotograf) values (@p2,@p3,@p4,@p5,@p6,@p7,@p8,@p9,@p10,@p11)",bgl.baglan());

            
            komut3.Parameters.AddWithValue("@p2", MskTC.Text);
            komut3.Parameters.AddWithValue("@p3", TxtAd.Text);
            komut3.Parameters.AddWithValue("@p4", TxtSoyad.Text);
            komut3.Parameters.AddWithValue("@p5", CmbCinsiyet.Text);
            komut3.Parameters.AddWithValue("@p6", CmbBrans.SelectedValue);
            komut3.Parameters.AddWithValue("@p7", MskTelefon.Text);
            komut3.Parameters.AddWithValue("@p8", TxtMail.Text);
            komut3.Parameters.AddWithValue("@p9", TxtSifre.Text);
            komut3.Parameters.AddWithValue("@p10", durum);
            komut3.Parameters.Add("@p11", SqlDbType.VarBinary).Value = (object)fotografdizisi ?? DBNull.Value;







            komut3.ExecuteNonQuery();
            MessageBox.Show("Öğretmen Bilgileri eklendi", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnSil_Click(object sender, EventArgs e)
        {
            SqlCommand komut4 = new SqlCommand("Delete from Tbl_Ogretmen where OgretmenID = @p1", bgl.baglan());

            komut4.Parameters.AddWithValue("@p1", TxtID.Text);
            komut4.ExecuteNonQuery();

            MessageBox.Show("Öğretmen Bilgileri Silindi", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }

        private void BtnGuncelle_Click(object sender, EventArgs e)
        {

            byte[] fotografdizisi = null;

            if (OgretmenResim.Image != null)
            {
                using(MemoryStream ms = new MemoryStream())
                {
                    OgretmenResim.Image.Save(ms,System.Drawing.Imaging.ImageFormat.Png);    
                    fotografdizisi = ms.ToArray();
                }  
                
            }

            bool durum;

            if (CmbDurum.Text == "Aktif")
            {
                durum = true;
            }
            else
            {
                durum = false;
            }


            SqlCommand komut5 = new SqlCommand("Update Tbl_Ogretmen set OgretmenTC = @p2,OgretmenAd = @p3," +
               "OgretmenSoyad = @p4,OgretmenCinsiyet = @p5,OgretmenBrans = @p6,OgretmenTelefon = @p7,OgretmenEmail = @p8," +
               "OgretmenSifre = @p9,OgretmenDurum = @p10,Fotograf = @p11 where OgretmenID = @p1", bgl.baglan());


            komut5.Parameters.AddWithValue("@p1", TxtID.Text);
            komut5.Parameters.AddWithValue("@p2", MskTC.Text);
            komut5.Parameters.AddWithValue("@p3", TxtAd.Text);
            komut5.Parameters.AddWithValue("@p4", TxtSoyad.Text);
            komut5.Parameters.AddWithValue("@p5", CmbCinsiyet.Text);
            komut5.Parameters.AddWithValue("@p6", CmbBrans.SelectedValue);
            komut5.Parameters.AddWithValue("@p7", MskTelefon.Text);
            komut5.Parameters.AddWithValue("@p8", TxtMail.Text);
            komut5.Parameters.AddWithValue("@p9", TxtSifre.Text);
            komut5.Parameters.AddWithValue("@p10", durum);
            komut5.Parameters.Add("@p11", SqlDbType.VarBinary).Value = (object)fotografdizisi ?? DBNull.Value;

            komut5.ExecuteNonQuery();

            MessageBox.Show("Öğretmen Bilgileri Güncellendi", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.CurrentRow;

                TxtID.Text = row.Cells["OgretmenID"].Value.ToString();
                MskTC.Text = row.Cells["OgretmenTC"].Value.ToString();
                TxtAd.Text = row.Cells["OgretmenAd"].Value.ToString();
                TxtSoyad.Text = row.Cells["OgretmenSoyad"].Value.ToString();
                CmbCinsiyet.Text = row.Cells["OgretmenCinsiyet"].Value.ToString();
                MskTelefon.Text = row.Cells["OgretmenTelefon"].Value.ToString();
                TxtMail.Text = row.Cells["OgretmenEmail"].Value.ToString();
                TxtSifre.Text = row.Cells["OgretmenSifre"].Value.ToString();
                CmbDurum.Text = Convert.ToBoolean(row.Cells["OgretmenDurum"].Value) ? "Aktif" : "Pasif";
                CmbBrans.SelectedValue = row.Cells["OgretmenBrans"].Value.ToString();

                if (row.Cells["Fotograf"].Value != DBNull.Value && row.Cells["Fotograf"].Value != null)
                {
                    byte[] resimDizisi = (byte[])row.Cells["Fotograf"].Value;

                    using (MemoryStream ms = new MemoryStream(resimDizisi))
                    using (Image geciciResim = Image.FromStream(ms))
                    {
                        OgretmenResim.Image = new Bitmap(geciciResim);
                    }
                }
                else
                {
                    OgretmenResim.Image = null;
                }
            }



        }

        private void BtnEkle_Click(object sender, EventArgs e)
        {
            openFileDialog1.Title = "Fotoğraf Seç";
            openFileDialog1.Filter = "Resim Dosyaları|*.jpg;*.jpeg;*.png;*.bmp";

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                using (Image geciciResim = Image.FromFile(openFileDialog1.FileName))
                {
                    OgretmenResim.Image = new Bitmap(geciciResim);
                }

                OgretmenResim.SizeMode = PictureBoxSizeMode.StretchImage;
            }
        }

        private void BtnKaldir_Click(object sender, EventArgs e)
        {
            OgretmenResim = null;
        }

        private void BtnTemizle_Click(object sender, EventArgs e)
        {
            TxtID.Text = " ";
            MskTC.Text = " ";
            TxtAd.Text = " ";
            TxtSoyad.Text = " ";
            CmbCinsiyet.Text = " ";
            MskTelefon.Text = " ";
            TxtMail.Text = " "; 
            TxtSifre.Text =  " ";
            CmbDurum.Text = " ";
            CmbBrans.Text = " ";
            OgretmenResim.Image = null;
        }
    }
}