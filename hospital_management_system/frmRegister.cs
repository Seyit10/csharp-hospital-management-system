using System;
using System.Windows.Forms;
using System.Data;
using Npgsql;

namespace hospital_management_system
{
    public partial class frmRegister : Form
    {
        public frmRegister()
        {
            InitializeComponent();
        }

        frmSQLConnection connection = new frmSQLConnection();

        private void btn_register_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txt_username.Text) && !string.IsNullOrEmpty(txt_password.Text))
            {

                if (txt_username.Text.Contains(" ") || txt_password.Text.Contains(" "))
                {
                    MessageBox.Show("Kullanıcı adı veya şifre boşluk içeremez!");
                    return;
                }

                string username = txt_username.Text;
                string password = txt_password.Text;
                string hashedPassword = HashPassword.HashedPassw(password);

                try
                {
                    using (var conn = connection.connect())
                    {
                        using (var cmd = new NpgsqlCommand(
                            "INSERT INTO tb_user(user_name, user_password) VALUES(@user_name, @user_password);", conn))
                        {
                            cmd.Parameters.AddWithValue("user_name", username);
                            cmd.Parameters.AddWithValue("user_password", hashedPassword);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    MessageBox.Show("Registration Successful", "Register Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Npgsql.PostgresException ex) when (ex.SqlState == "23505")
                {
                    MessageBox.Show("This username already exists!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                catch (Exception ex)
                {

                    MessageBox.Show("An unexpected error occurred: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Please fill in all fields..", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
