using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using PromotorSatisTakip;
using Excel = Microsoft.Office.Interop.Excel;

namespace PromotorSatisTakip
{
    public partial class Form1 : Form
    {
        dbManager db = new dbManager();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            dateTimePicker1.Value = DateTime.Now;  // Bugünün tarihi
            dateTimePicker1.Enabled = false;
            dateTimePicker1.MaxDate = DateTime.Now;
            db.CreateTable();
            ListeleBugun();

            marka.Items.Clear();
            Kategori.Items.Clear();

            Kategori.Items.Add("");
            Kategori.Items.Add("NOTEBOOK");
            Kategori.Items.Add("TABLET");
            Kategori.DropDownStyle = ComboBoxStyle.DropDownList;

            marka.Items.Add("");
            marka.Items.Add("LENOVO");
            marka.Items.Add("APPLE");
            marka.Items.Add("SAMSUNG");
            marka.Items.Add("CASPER");
            marka.Items.Add("DİĞERLERİ");
            marka.DropDownStyle = ComboBoxStyle.DropDownList;


            // Opsiyonel: ilk değeri seçili yap
            marka.SelectedIndex = 0;
            Kategori.SelectedIndex = 0;

        }
        private void ListeleBugun()
        {
            string today = dateTimePicker1.Text;
            dataGridView1.DataSource = db.GetSatislarByDate(today);
        }
        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked)
            {
                dateTimePicker1.Enabled = true;
                dateTimePicker1.MaxDate = DateTime.Now;

                SaveButton.Enabled = false;
                SaveButton.BackColor = Color.Red;
            }
            else
            {
                dateTimePicker1.MaxDate = DateTime.Now;
                dateTimePicker1.Enabled = false;
                SaveButton.Enabled = true;
                SaveButton.BackColor = Color.Green;
            }
        }

        private void SaveButton_Click(object sender, EventArgs e)
        {
            if (adet.Text == "") adet.Text = "1";
            db.InsertSatis(marka.Text, model.Text, Kategori.Text, Convert.ToInt16(adet.Text), dateTimePicker1.Text);
            ListeleBugun();

            marka.SelectedIndex = 0;
            Kategori.SelectedIndex = 0;
            adet.Clear();
            model.Clear();

            

        }

        private void SearchButton_Click(object sender, EventArgs e)
        {

            db.GetFilteredSales(marka.Text, Kategori.Text, dateTimePicker1.Text, dataGridView1);

            marka.SelectedIndex = 0;
            Kategori.SelectedIndex = 0;
            adet.Clear();
            model.Clear();
        }

        private void button1_Click(object sender, EventArgs e) // verileri sil
        {
            // Kullanıcıya uyarı göster
            DialogResult result = MessageBox.Show(
                "Tüm verileri silmek istediğinize emin misiniz?",
                "Onay",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (result == DialogResult.Yes)
            {
                DialogResult ikincionay = MessageBox.Show(
                "Bak Emin Misin!!!",
                "Onay",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);
                if (ikincionay == DialogResult.Yes)
                {
                    db.ClearSales();
                    dataGridView1.DataSource = null;
                    MessageBox.Show("Tüm veriler silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }


            }
        }

        private void excelAktar_Click(object sender, EventArgs e)
        {

            if (dataGridView1.Rows.Count == 0)
            {
                MessageBox.Show("Aktarılacak veri yok.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Excel.Application excelApp = new Excel.Application();
                excelApp.Visible = true;
                Excel.Workbook workbook = excelApp.Workbooks.Add();
                Excel.Worksheet sheet = workbook.Sheets[1];
                sheet.Name = "Satış Raporu";

                // Markaları sütun başlığı olarak al (DataGridView’de var olan markalar)
                var markalar = dataGridView1.Rows.Cast<DataGridViewRow>()
                    .Where(r => !r.IsNewRow)
                    .Select(r => r.Cells["Marka"].Value.ToString())
                    .Distinct()
                    .OrderBy(m => m)
                    .ToList();

                // Sütun başlıklarını yaz
                for (int col = 0; col < markalar.Count; col++)
                {
                    sheet.Cells[1, col + 1].Value = markalar[col];
                }

                // Her sütuna modelleri ve toplam adetleri yaz
                for (int col = 0; col < markalar.Count; col++)
                {
                    string marka = markalar[col];
                    var grup = dataGridView1.Rows.Cast<DataGridViewRow>()
                        .Where(r => !r.IsNewRow && r.Cells["Marka"].Value.ToString() == marka)
                        .ToList();

                    int toplamAdet = grup.Sum(r => Convert.ToInt32(r.Cells["Adet"].Value));
                    var modeller = string.Join(", ", grup.Select(r => r.Cells["Model"].Value.ToString()).Distinct());

                    sheet.Cells[2, col + 1].Value = $"{toplamAdet} adet (Modeller: {modeller})";
                }

                MessageBox.Show("Excel sütun bazlı rapor oluşturuldu.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen silinecek satırı seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show(
                "Seçili satırı silmek istediğinize emin misiniz?",
                "Onay",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (result == DialogResult.Yes)
            {
                foreach (DataGridViewRow row in dataGridView1.SelectedRows)
                {
                    int id = Convert.ToInt32(row.Cells["Id"].Value);
                    db.DeleteSale(id);
                }

                // Listeyi güncelle
                ListeleBugun();
                MessageBox.Show("Seçili satır(lar) silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}