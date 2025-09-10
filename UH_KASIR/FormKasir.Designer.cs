namespace UH_KASIR
{
    partial class FormKasir
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblKasir = new Label();
            txtKasir = new TextBox();
            lblMakanan = new Label();
            cmbMakanan = new ComboBox();
            lblHargaMakanan = new Label();
            txtHargaMakanan = new TextBox();
            lblJumlahMakanan = new Label();
            numMakanan = new NumericUpDown();
            lblSubMakanan = new Label();
            txtSubMakanan = new TextBox();
            lblMinuman = new Label();
            cmbMinuman = new ComboBox();
            lblHargaMinuman = new Label();
            txtHargaMinuman = new TextBox();
            lblJumlahMinuman = new Label();
            numMinuman = new NumericUpDown();
            lblSubMinuman = new Label();
            txtSubMinuman = new TextBox();
            lblTotal = new Label();
            txtTotal = new TextBox();
            lblBayar = new Label();
            txtBayar = new TextBox();
            lblKembali = new Label();
            txtKembali = new TextBox();
            btnClear = new Button();
            btnProses = new Button();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)numMakanan).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numMinuman).BeginInit();
            SuspendLayout();
            // 
            // lblKasir
            // 
            lblKasir.AutoSize = true;
            lblKasir.Location = new Point(102, 97);
            lblKasir.Name = "lblKasir";
            lblKasir.Size = new Size(88, 20);
            lblKasir.TabIndex = 0;
            lblKasir.Text = "Nama Kasir:";
            // 
            // txtKasir
            // 
            txtKasir.Location = new Point(202, 94);
            txtKasir.Name = "txtKasir";
            txtKasir.Size = new Size(173, 27);
            txtKasir.TabIndex = 1;
            // 
            // lblMakanan
            // 
            lblMakanan.AutoSize = true;
            lblMakanan.Location = new Point(102, 137);
            lblMakanan.Name = "lblMakanan";
            lblMakanan.Size = new Size(72, 20);
            lblMakanan.TabIndex = 2;
            lblMakanan.Text = "Makanan:";
            // 
            // cmbMakanan
            // 
            cmbMakanan.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMakanan.Location = new Point(202, 134);
            cmbMakanan.Name = "cmbMakanan";
            cmbMakanan.Size = new Size(173, 28);
            cmbMakanan.TabIndex = 3;
            cmbMakanan.SelectedIndexChanged += cmbMakanan_SelectedIndexChanged;
            // 
            // lblHargaMakanan
            // 
            lblHargaMakanan.AutoSize = true;
            lblHargaMakanan.Location = new Point(102, 167);
            lblHargaMakanan.Name = "lblHargaMakanan";
            lblHargaMakanan.Size = new Size(53, 20);
            lblHargaMakanan.TabIndex = 4;
            lblHargaMakanan.Text = "Harga:";
            // 
            // txtHargaMakanan
            // 
            txtHargaMakanan.Location = new Point(202, 164);
            txtHargaMakanan.Name = "txtHargaMakanan";
            txtHargaMakanan.ReadOnly = true;
            txtHargaMakanan.Size = new Size(100, 27);
            txtHargaMakanan.TabIndex = 5;
            // 
            // lblJumlahMakanan
            // 
            lblJumlahMakanan.AutoSize = true;
            lblJumlahMakanan.Location = new Point(102, 197);
            lblJumlahMakanan.Name = "lblJumlahMakanan";
            lblJumlahMakanan.Size = new Size(58, 20);
            lblJumlahMakanan.TabIndex = 6;
            lblJumlahMakanan.Text = "Jumlah:";
            // 
            // numMakanan
            // 
            numMakanan.Location = new Point(202, 194);
            numMakanan.Name = "numMakanan";
            numMakanan.Size = new Size(60, 27);
            numMakanan.TabIndex = 7;
            numMakanan.ValueChanged += numMakanan_ValueChanged;
            // 
            // lblSubMakanan
            // 
            lblSubMakanan.AutoSize = true;
            lblSubMakanan.Location = new Point(102, 227);
            lblSubMakanan.Name = "lblSubMakanan";
            lblSubMakanan.Size = new Size(70, 20);
            lblSubMakanan.TabIndex = 8;
            lblSubMakanan.Text = "SubTotal:";
            // 
            // txtSubMakanan
            // 
            txtSubMakanan.Location = new Point(202, 224);
            txtSubMakanan.Name = "txtSubMakanan";
            txtSubMakanan.ReadOnly = true;
            txtSubMakanan.Size = new Size(100, 27);
            txtSubMakanan.TabIndex = 9;
            // 
            // lblMinuman
            // 
            lblMinuman.AutoSize = true;
            lblMinuman.Location = new Point(481, 139);
            lblMinuman.Name = "lblMinuman";
            lblMinuman.Size = new Size(74, 20);
            lblMinuman.TabIndex = 10;
            lblMinuman.Text = "Minuman:";
            // 
            // cmbMinuman
            // 
            cmbMinuman.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMinuman.Location = new Point(581, 136);
            cmbMinuman.Name = "cmbMinuman";
            cmbMinuman.Size = new Size(170, 28);
            cmbMinuman.TabIndex = 11;
            cmbMinuman.SelectedIndexChanged += cmbMinuman_SelectedIndexChanged;
            // 
            // lblHargaMinuman
            // 
            lblHargaMinuman.AutoSize = true;
            lblHargaMinuman.Location = new Point(481, 169);
            lblHargaMinuman.Name = "lblHargaMinuman";
            lblHargaMinuman.Size = new Size(53, 20);
            lblHargaMinuman.TabIndex = 12;
            lblHargaMinuman.Text = "Harga:";
            // 
            // txtHargaMinuman
            // 
            txtHargaMinuman.Location = new Point(581, 166);
            txtHargaMinuman.Name = "txtHargaMinuman";
            txtHargaMinuman.ReadOnly = true;
            txtHargaMinuman.Size = new Size(100, 27);
            txtHargaMinuman.TabIndex = 13;
            // 
            // lblJumlahMinuman
            // 
            lblJumlahMinuman.AutoSize = true;
            lblJumlahMinuman.Location = new Point(481, 199);
            lblJumlahMinuman.Name = "lblJumlahMinuman";
            lblJumlahMinuman.Size = new Size(58, 20);
            lblJumlahMinuman.TabIndex = 14;
            lblJumlahMinuman.Text = "Jumlah:";
            // 
            // numMinuman
            // 
            numMinuman.Location = new Point(581, 196);
            numMinuman.Name = "numMinuman";
            numMinuman.Size = new Size(60, 27);
            numMinuman.TabIndex = 15;
            numMinuman.ValueChanged += numMinuman_ValueChanged;
            // 
            // lblSubMinuman
            // 
            lblSubMinuman.AutoSize = true;
            lblSubMinuman.Location = new Point(481, 229);
            lblSubMinuman.Name = "lblSubMinuman";
            lblSubMinuman.Size = new Size(70, 20);
            lblSubMinuman.TabIndex = 16;
            lblSubMinuman.Text = "SubTotal:";
            // 
            // txtSubMinuman
            // 
            txtSubMinuman.Location = new Point(581, 226);
            txtSubMinuman.Name = "txtSubMinuman";
            txtSubMinuman.ReadOnly = true;
            txtSubMinuman.Size = new Size(100, 27);
            txtSubMinuman.TabIndex = 17;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Location = new Point(102, 298);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(45, 20);
            lblTotal.TabIndex = 18;
            lblTotal.Text = "Total:";
            // 
            // txtTotal
            // 
            txtTotal.Location = new Point(202, 295);
            txtTotal.Name = "txtTotal";
            txtTotal.ReadOnly = true;
            txtTotal.Size = new Size(100, 27);
            txtTotal.TabIndex = 19;
            // 
            // lblBayar
            // 
            lblBayar.AutoSize = true;
            lblBayar.Location = new Point(102, 328);
            lblBayar.Name = "lblBayar";
            lblBayar.Size = new Size(49, 20);
            lblBayar.TabIndex = 20;
            lblBayar.Text = "Bayar:";
            // 
            // txtBayar
            // 
            txtBayar.Location = new Point(202, 325);
            txtBayar.Name = "txtBayar";
            txtBayar.Size = new Size(100, 27);
            txtBayar.TabIndex = 21;
            txtBayar.TextChanged += txtBayar_TextChanged;
            // 
            // lblKembali
            // 
            lblKembali.AutoSize = true;
            lblKembali.Location = new Point(102, 358);
            lblKembali.Name = "lblKembali";
            lblKembali.Size = new Size(67, 20);
            lblKembali.TabIndex = 22;
            lblKembali.Text = "Kembali:";
            // 
            // txtKembali
            // 
            txtKembali.Location = new Point(202, 355);
            txtKembali.Name = "txtKembali";
            txtKembali.ReadOnly = true;
            txtKembali.Size = new Size(100, 27);
            txtKembali.TabIndex = 23;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(480, 313);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(95, 35);
            btnClear.TabIndex = 24;
            btnClear.Text = "CLEAR";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // btnProses
            // 
            btnProses.Location = new Point(600, 313);
            btnProses.Name = "btnProses";
            btnProses.Size = new Size(95, 35);
            btnProses.TabIndex = 25;
            btnProses.Text = "PROSES";
            btnProses.UseVisualStyleBackColor = true;
            btnProses.Click += btnProses_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ImageAlign = ContentAlignment.TopLeft;
            label1.Location = new Point(361, 26);
            label1.Name = "label1";
            label1.Size = new Size(132, 28);
            label1.TabIndex = 26;
            label1.Text = "FORM KASIR";
            label1.TextAlign = ContentAlignment.TopCenter;
            label1.Click += label1_Click;
            // 
            // FormKasir
            // 
            BackColor = SystemColors.GradientActiveCaption;
            ClientSize = new Size(873, 480);
            Controls.Add(label1);
            Controls.Add(btnProses);
            Controls.Add(btnClear);
            Controls.Add(txtKembali);
            Controls.Add(lblKembali);
            Controls.Add(txtBayar);
            Controls.Add(lblBayar);
            Controls.Add(txtTotal);
            Controls.Add(lblTotal);
            Controls.Add(txtSubMinuman);
            Controls.Add(lblSubMinuman);
            Controls.Add(numMinuman);
            Controls.Add(lblJumlahMinuman);
            Controls.Add(txtHargaMinuman);
            Controls.Add(lblHargaMinuman);
            Controls.Add(cmbMinuman);
            Controls.Add(lblMinuman);
            Controls.Add(txtSubMakanan);
            Controls.Add(lblSubMakanan);
            Controls.Add(numMakanan);
            Controls.Add(lblJumlahMakanan);
            Controls.Add(txtHargaMakanan);
            Controls.Add(lblHargaMakanan);
            Controls.Add(cmbMakanan);
            Controls.Add(lblMakanan);
            Controls.Add(txtKasir);
            Controls.Add(lblKasir);
            Name = "FormKasir";
            Text = "Form Kasir";
            Load += FormKasir_Load;
            ((System.ComponentModel.ISupportInitialize)numMakanan).EndInit();
            ((System.ComponentModel.ISupportInitialize)numMinuman).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblKasir;
        private System.Windows.Forms.TextBox txtKasir;
        private System.Windows.Forms.Label lblMakanan;
        private System.Windows.Forms.ComboBox cmbMakanan;
        private System.Windows.Forms.Label lblHargaMakanan;
        private System.Windows.Forms.TextBox txtHargaMakanan;
        private System.Windows.Forms.Label lblJumlahMakanan;
        private System.Windows.Forms.NumericUpDown numMakanan;
        private System.Windows.Forms.Label lblSubMakanan;
        private System.Windows.Forms.TextBox txtSubMakanan;
        private System.Windows.Forms.Label lblMinuman;
        private System.Windows.Forms.ComboBox cmbMinuman;
        private System.Windows.Forms.Label lblHargaMinuman;
        private System.Windows.Forms.TextBox txtHargaMinuman;
        private System.Windows.Forms.Label lblJumlahMinuman;
        private System.Windows.Forms.NumericUpDown numMinuman;
        private System.Windows.Forms.Label lblSubMinuman;
        private System.Windows.Forms.TextBox txtSubMinuman;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.TextBox txtTotal;
        private System.Windows.Forms.Label lblBayar;
        private System.Windows.Forms.TextBox txtBayar;
        private System.Windows.Forms.Label lblKembali;
        private System.Windows.Forms.TextBox txtKembali;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnProses;
        private Label label1;
    }
}