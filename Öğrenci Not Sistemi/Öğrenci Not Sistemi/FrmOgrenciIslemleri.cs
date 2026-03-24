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
using System.IO;
using System.Deployment.Application;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;
using System.Security.Policy;

namespace Öğrenci_Not_Sistemi
{
    public partial class FrmOgrenciIslemleri : Form
    {
        public FrmOgrenciIslemleri()
        {
            InitializeComponent();
        }

        void OgrenciListele()
        {
            SqlConnection baglanti = bgl.baglan();

            SqlDataAdapter da = new SqlDataAdapter("Select * from Tbl_Ogrenci", baglanti);
            DataTable dt = new DataTable();
            da.Fill(dt);

            dataGridView1.DataSource = dt;

            if (dataGridView1.Columns["Fotograf"] != null)
            {
                dataGridView1.Columns["Fotograf"].Visible = false;
            }

            OgrenciResim.SizeMode = PictureBoxSizeMode.StretchImage;
        }

        sqlbaglantisi bgl = new sqlbaglantisi();

        private void BtnResimEkle_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Title = "Fotoğraf Seç";
            ofd.Filter = "Resim Dosyaları|*.jpg;*.jpeg;*.png;*.bmp";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                OgrenciResim.Image = Image.FromFile(ofd.FileName);
                OgrenciResim.SizeMode = PictureBoxSizeMode.StretchImage;
            }
        }

        private void BtnResimKaldir_Click(object sender, EventArgs e)
        {
            OgrenciResim.Image = null;
        }

        private void FrmOgrenciIslemleri_Load(object sender, EventArgs e)
        {
            OgrenciListele();

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void BtnListele_Click(object sender, EventArgs e)
        {
            SqlCommand komut2 = new SqlCommand("Select * from Tbl_Ogrenci",bgl.baglan());
            SqlDataAdapter da = new SqlDataAdapter(komut2);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;  
           
        }

        private void BtnKaydet_Click(object sender, EventArgs e)
        {
            byte[] fotografDizisi = null;

            if (OgrenciResim.Image != null)
            {
                using (MemoryStream ms = new MemoryStream())
                {
                    OgrenciResim.Image.Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg);
                    fotografDizisi = ms.ToArray();
                }
            }

            SqlConnection baglanti = bgl.baglan();

            SqlCommand komut3 = new SqlCommand(
                "insert into Tbl_Ogrenci (OgrAd,TCNo,OgrSoyad,Sube,Sinif,Cinsiyet,Email,Telefon,KayitTarihi,Durum,Sifre,Fotograf) " +
                "values (@p1,@p2,@p3,@p4,@p5,@p6,@p7,@p8,@p9,@p10,@p11,@p12)", baglanti);

            komut3.Parameters.AddWithValue("@p1", TxtAd.Text);
            komut3.Parameters.AddWithValue("@p2", MskTC.Text);
            komut3.Parameters.AddWithValue("@p3", TxtSoyad.Text);
            komut3.Parameters.AddWithValue("@p4", CmbSube.Text);
            komut3.Parameters.AddWithValue("@p5", CmbSinif.Text);
            komut3.Parameters.AddWithValue("@p6", CmbCinsiyet.Text);
            komut3.Parameters.AddWithValue("@p7", TxtMail.Text);
            komut3.Parameters.AddWithValue("@p8", MskTelefon.Text);
            komut3.Parameters.AddWithValue("@p9", dateTimePicker1.Value);
            komut3.Parameters.AddWithValue("@p10", CmbDurum.Text);
            komut3.Parameters.AddWithValue("@p11", TxtSifre.Text);
            komut3.Parameters.AddWithValue("@p12", (object)fotografDizisi ?? DBNull.Value);

            baglanti.Open();
            komut3.ExecuteNonQuery();
            baglanti.Close();

            MessageBox.Show("Öğrenci Ekleme İşlemi Gerçekleşti", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

            OgrenciListele();


        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow satir = dataGridView1.Rows[e.RowIndex];

                TxtID.Text = satir.Cells["OgrID"].Value.ToString();
                MskTC.Text = satir.Cells["TCNo"].Value.ToString();
                TxtAd.Text = satir.Cells["OgrAd"].Value.ToString();
                TxtSoyad.Text = satir.Cells["OgrSoyad"].Value.ToString();
                CmbSinif.Text = satir.Cells["Sinif"].Value.ToString();
                CmbSube.Text = satir.Cells["Sube"].Value.ToString();
                CmbCinsiyet.Text = satir.Cells["Cinsiyet"].Value.ToString();
                TxtMail.Text = satir.Cells["Email"].Value.ToString();
                MskTelefon.Text = satir.Cells["Telefon"].Value.ToString();
                CmbDurum.Text = satir.Cells["Durum"].Value.ToString();
                TxtSifre.Text = satir.Cells["Sifre"].Value.ToString();

                if (satir.Cells["KayitTarihi"].Value != DBNull.Value && satir.Cells["KayitTarihi"].Value != null)
                {
                    dateTimePicker1.Value = Convert.ToDateTime(satir.Cells["KayitTarihi"].Value);
                }

                if (satir.Cells["Fotograf"].Value != DBNull.Value && satir.Cells["Fotograf"].Value != null)
                {
                    byte[] resimDizisi = (byte[])satir.Cells["Fotograf"].Value;

                    using (MemoryStream ms = new MemoryStream(resimDizisi))
                    {
                        using (Image geciciResim = Image.FromStream(ms))
                        {
                            OgrenciResim.Image = new Bitmap(geciciResim);
                        }
                    }
                }
                else
                {
                    OgrenciResim.Image = null;
                }
            }

        }

        private void BtnResimKaldir_Click_1(object sender, EventArgs e)
        {
            OgrenciResim.Image = null;
        }

        private void BtnGuncelle_Click(object sender, EventArgs e)
        {

            byte[] fotografDizisi = null;

            if (OgrenciResim.Image != null)
            {
                using (MemoryStream ms = new MemoryStream())
                {
                    OgrenciResim.Image.Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg);
                    fotografDizisi = ms.ToArray();
                }

            }

            SqlCommand komut4 = new SqlCommand("Update Tbl_Ogrenci set OgrAd =@p1, TCNo = @p2, OgrSoyad = @p3," +
                " Sube = @p4, Sinif =@p5 ," +
                " Cinsiyet = @p6, Email = @p7, Telefon = @p8, KayitTarihi = @p9, Durum = @p10, Sifre = @p11, " +
                "Fotograf = @p12 where OgrID= @p13", bgl.baglan());

            komut4.Parameters.AddWithValue("@p1", TxtAd.Text);
            komut4.Parameters.AddWithValue("@p2", MskTC.Text);
            komut4.Parameters.AddWithValue("@p3", TxtSoyad.Text);
            komut4.Parameters.AddWithValue("@p4", CmbSube.Text);
            komut4.Parameters.AddWithValue("@p5", CmbSinif.Text);
            komut4.Parameters.AddWithValue("@p6", CmbCinsiyet.Text);
            komut4.Parameters.AddWithValue("@p7", TxtMail.Text);
            komut4.Parameters.AddWithValue("@p8", MskTelefon.Text);
            komut4.Parameters.AddWithValue("@p9", dateTimePicker1.Value);
            komut4.Parameters.AddWithValue("@p10", CmbDurum.Text);
            komut4.Parameters.AddWithValue("@p11", TxtSifre.Text);
            komut4.Parameters.AddWithValue("@p12", (object)fotografDizisi ?? DBNull.Value);
            komut4.Parameters.AddWithValue("@p13", TxtID.Text);

            komut4.ExecuteNonQuery();

            MessageBox.Show("Öğrenci Bilgileri Başarıyla Güncellendi", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);



        }
    }
}
