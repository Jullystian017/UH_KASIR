using System;
using System.Windows.Forms;

namespace UH_KASIR
{
    public partial class FormLogin : Form
    {
        public FormLogin()
        {
            InitializeComponent();
        }

        private void FormLogin_Load(object sender, EventArgs e)
        {
            // bisa kasih default value kalau mau
            txtUser.Text = "";
            txtPass.Text = "";
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUser.Text;
            string password = txtPass.Text;

            // ganti sesuai nama & password kamu
            if (username == "jullystian" && password == "12345")
            {
                this.Hide();
                FormKasir formKasir = new FormKasir();
                formKasir.ShowDialog();
                this.Close();
            }
            else
            {
                MessageBox.Show("Username atau Password salah!",
                                "Login Gagal",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
            }
        }
    }
}
