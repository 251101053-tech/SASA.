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

        sanerEntities stk = new sanerEntities();

        private void Form1_Load(object sender, EventArgs e)
        {
            // 1. KATEGORİLER TABLOSU
            var kategori = stk.Kategoriler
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
                    dgKategoriler.Rows[satirnosu].DefaultCellStyle.BackColor = Color.LightBlue; // Açık Mavi
                }
                else if (item.KategoriID == 2)
                {
                    dgKategoriler.Rows[satirnosu].DefaultCellStyle.BackColor = Color.LightGreen; // Açık Yeşil
                }
                else if (item.KategoriID == 3)
                {
                    dgKategoriler.Rows[satirnosu].DefaultCellStyle.BackColor = Color.Red; // Kırmızı
                    dgKategoriler.Rows[satirnosu].DefaultCellStyle.ForeColor = Color.White; // Kırmızı üstüne beyaz yazı
                }
                else if (item.KategoriID == 4)
                {
                    dgKategoriler.Rows[satirnosu].DefaultCellStyle.BackColor = Color.Yellow; // Sarı
                }
            }

            // 2. TEDARİKÇİLER TABLOSU
            tlistele();
        }

        void tlistele()
        {
            var tedarikci = stk.Tedarikciler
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

                // Örnek: ID'si 1 olanı turuncu, 3 olanı mor yapalım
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