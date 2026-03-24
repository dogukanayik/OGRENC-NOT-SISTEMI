using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace Öğrenci_Not_Sistemi
{
    public partial class FrmDuyuruListesi : Form
    {

        sqlbaglantisi bgl = new sqlbaglantisi();

        public FrmDuyuruListesi()
        {
            InitializeComponent();
        }

        private void FrmDuyuruListesi_Load(object sender, EventArgs e)
        {
            SqlCommand komut1 = new SqlCommand("Select * from Tbl_Duyurular",bgl.baglan());

            SqlDataAdapter da = new SqlDataAdapter(komut1);
            DataTable dt = new DataTable(); 

            da.Fill(dt);

            dataGridView1.DataSource = dt;
        }
    }
}
