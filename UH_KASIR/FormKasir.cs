using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace UH_KASIR
{
    public partial class FormKasir : Form
    {
        // Data menu makanan & minuman
        private Dictionary<string, int> daftarMakanan = new Dictionary<string, int>()
        {
            {"Nasi Goreng", 15000},
            {"Mie Ayam", 12000},
            {"Sate Ayam", 20000}
        };

        private Dictionary<string, int> daftarMinuman = new Dictionary<string, int>()
        {
            {"Es Teh", 5000},
            {"Es Jeruk", 7000},
            {"Kopi Hitam", 8000}
        };

        public FormKasir()
        {
            InitializeComponent();
        }

        private void FormKasir_Load(object sender, EventArgs e)
        {
            // isi comboBox makanan & minuman
            cmbMakanan.Items.AddRange(new object[] { "Nasi Goreng", "Mie Ayam", "Sate Ayam" });
            cmbMinuman.Items.AddRange(new object[] { "Es Teh", "Es Jeruk", "Kopi Hitam" });

            // set default
            cmbMakanan.SelectedIndex = -1;
            cmbMinuman.SelectedIndex = -1;
            numMakanan.Value = 0;
            numMinuman.Value = 0;
        }

        private void cmbMakanan_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbMakanan.SelectedItem != null)
            {
                string makanan = cmbMakanan.SelectedItem.ToString();
                txtHargaMakanan.Text = daftarMakanan[makanan].ToString();
                HitungSubMakanan();
            }
        }

        private void numMakanan_ValueChanged(object sender, EventArgs e)
        {
            HitungSubMakanan();
        }

        private void HitungSubMakanan()
        {
            if (cmbMakanan.SelectedItem != null)
            {
                int harga = int.Parse(txtHargaMakanan.Text);
                int jumlah = (int)numMakanan.Value;
                int subtotal = harga * jumlah;
                txtSubMakanan.Text = subtotal.ToString();
                HitungTotal();
            }
        }

        private void cmbMinuman_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbMinuman.SelectedItem != null)
            {
                string minuman = cmbMinuman.SelectedItem.ToString();
                txtHargaMinuman.Text = daftarMinuman[minuman].ToString();
                HitungSubMinuman();
            }
        }

        private void numMinuman_ValueChanged(object sender, EventArgs e)
        {
            HitungSubMinuman();
        }

        private void HitungSubMinuman()
        {
            if (cmbMinuman.SelectedItem != null)
            {
                int harga = int.Parse(txtHargaMinuman.Text);
                int jumlah = (int)numMinuman.Value;
                int subtotal = harga * jumlah;
                txtSubMinuman.Text = subtotal.ToString();
                HitungTotal();
            }
        }

        private void HitungTotal()
        {
            int subMakanan = string.IsNullOrEmpty(txtSubMakanan.Text) ? 0 : int.Parse(txtSubMakanan.Text);
            int subMinuman = string.IsNullOrEmpty(txtSubMinuman.Text) ? 0 : int.Parse(txtSubMinuman.Text);

            int total = subMakanan + subMinuman;
            txtTotal.Text = total.ToString();
        }

        private void txtBayar_TextChanged(object sender, EventArgs e)
        {
            HitungKembali();
        }

        private void HitungKembali()
        {
            if (int.TryParse(txtBayar.Text, out int bayar) && int.TryParse(txtTotal.Text, out int total))
            {
                int kembali = bayar - total;
                txtKembali.Text = kembali >= 0 ? kembali.ToString() : "0";
            }
            else
            {
                txtKembali.Text = "0";
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtKasir.Clear();
            cmbMakanan.SelectedIndex = -1;
            cmbMinuman.SelectedIndex = -1;
            txtHargaMakanan.Clear();
            txtHargaMinuman.Clear();
            txtSubMakanan.Clear();
            txtSubMinuman.Clear();
            txtTotal.Clear();
            txtBayar.Clear();
            txtKembali.Clear();
            numMakanan.Value = 0;
            numMinuman.Value = 0;
        }

        private void btnProses_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtBayar.Text, out int bayar) || !int.TryParse(txtTotal.Text, out int total))
            {
                MessageBox.Show("Masukkan nominal bayar dan pastikan total sudah dihitung.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (bayar < total)
            {
                MessageBox.Show("Uang bayar kurang dari total belanja. Silakan masukkan nominal yang cukup.", "Pembayaran Gagal", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string struk = "===== STRUK PEMBELIAN =====\n" +
                           $"Kasir: {txtKasir.Text}\n\n";

            if (cmbMakanan.SelectedItem != null)
            {
                struk += $"Makanan: {cmbMakanan.SelectedItem} x {numMakanan.Value} = Rp {txtSubMakanan.Text}\n";
            }
            if (cmbMinuman.SelectedItem != null)
            {
                struk += $"Minuman: {cmbMinuman.SelectedItem} x {numMinuman.Value} = Rp {txtSubMinuman.Text}\n";
            }

            struk += $"\nTotal: Rp {txtTotal.Text}\n" +
                     $"Bayar: Rp {txtBayar.Text}\n" +
                     $"Kembali: Rp {txtKembali.Text}\n" +
                     "===========================";

            MessageBox.Show(struk, "Struk Penjualan", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
