using System;
using System.Windows.Forms;
using System.Data.SqlClient;
using Npgsql;

namespace hospital_management_system
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        frmSQLConnection connection = new frmSQLConnection();

        private void Form1_Load(object sender, EventArgs e)
        {
            txt_password.PasswordChar = '*';
            txt_password.UseSystemPasswordChar = false;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
        }

        private void btn_register_Click(object sender, EventArgs e)
        {
            frmRegister frmreg = new frmRegister();
            frmreg.Show();
        }

        private void btn_login_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txt_username.Text) &&
                !string.IsNullOrWhiteSpace(txt_password.Text))
            {
                string username = txt_username.Text;
                string password = txt_password.Text;
                string hashedPassword = HashPassword.HashedPassw(password);

                try
                {
                    using (var conn = connection.connect())
                    {
                        using (var cmd = new NpgsqlCommand(
                            "SELECT COUNT(*) FROM tb_user WHERE user_name = @user_name AND user_password = @user_password;",
                            conn))
                        {
                            cmd.Parameters.AddWithValue("user_name", username);
                            cmd.Parameters.AddWithValue("user_password", hashedPassword);

                            NpgsqlDataReader login = cmd.ExecuteReader();

                            if (login.Read())
                            {
                                MessageBox.Show("Login successful!");
                                frmHomePage home = new frmHomePage();
                                this.Hide();
                                home.Show();
                            }
                            else
                            {
                                MessageBox.Show("Username or password is incorrect!");
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
            else
            {
                MessageBox.Show("Please fill in all fields!");
            }
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }
    }
}
