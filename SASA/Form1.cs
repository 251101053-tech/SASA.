using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace SASA
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        sanerEntities raik = new sanerEntities();

        private void Form1_Load(object sender, EventArgs e)
        {
            // 1. KATEGORİLER TABLOSU
            var kategori = raik.Kategoriler
                .Select(y => new
                {
                    y.KategoriID,
                    y.KategoriAdi
                })
                .ToList();

            dgKategoriler.Rows.Clear();
            dgKategoriler.Columns.Clear();
            dgKategoriler.Columns.Add("Id", "Kategori ID");
            dgKategoriler.Columns.Add("KategoriAdi", "Kategori Adı");

            foreach (var item in kategori)
            {
                int satirnosu = dgKategoriler.Rows.Add(item.KategoriID, item.KategoriAdi);

                if (item.KategoriID == 1)
                {
                    dgKategoriler.Rows[satirnosu].DefaultCellStyle.BackColor = Color.LightBlue;
                }
                else if (item.KategoriID == 2)
                {
                    dgKategoriler.Rows[satirnosu].DefaultCellStyle.BackColor = Color.LightGreen;
                }
                else if (item.KategoriID == 3)
                {
                    dgKategoriler.Rows[satirnosu].DefaultCellStyle.BackColor = Color.Red;
                    dgKategoriler.Rows[satirnosu].DefaultCellStyle.ForeColor = Color.White;
                }
                else if (item.KategoriID == 4)
                {
                    dgKategoriler.Rows[satirnosu].DefaultCellStyle.BackColor = Color.Yellow;
                }
            }

            // 2. TEDARİKÇİLER TABLOSU
            tlistele();
        }

        void tlistele()
        {
            var tedarikci = raik.Tedarikciler
                .Select(y => new
                {
                    y.TedarikciID,
                    y.FirmaAdi,
                    y.Telefon
                }).ToList();

            dgTedarikciler.Rows.Clear();
            dgTedarikciler.Columns.Clear();
            dgTedarikciler.Columns.Add("Id", "Tedarikçi ID");
            dgTedarikciler.Columns.Add("FirmaAdi", "Firma Adı");
            dgTedarikciler.Columns.Add("Telefon", "Telefon");

            foreach (var item in tedarikci)
            {
                int satirnosu = dgTedarikciler.Rows.Add(item.TedarikciID, item.FirmaAdi, item.Telefon);

                if (item.TedarikciID == 1)
                {
                    dgTedarikciler.Rows[satirnosu].DefaultCellStyle.BackColor = Color.Orange;
                }
                else if (item.TedarikciID == 3)
                {
                    dgTedarikciler.Rows[satirnosu].DefaultCellStyle.BackColor = Color.MediumPurple;
                    dgTedarikciler.Rows[satirnosu].DefaultCellStyle.ForeColor = Color.White;
                }
            }
        }
    }
}
