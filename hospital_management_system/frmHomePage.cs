using Npgsql;
using System;
using System.Data;
using System.Windows.Forms;

namespace hospital_management_system
{
    public partial class frmHomePage : Form
    {
        public frmHomePage()
        {
            InitializeComponent();
        }

        frmSQLConnection connection = new frmSQLConnection();

        private void btn_list_Click(object sender, EventArgs e)
        {
            FillPatientList();
        }

        private void frmHomePage_Load(object sender, EventArgs e)
        {
            cmb_gender.DropDownStyle = ComboBoxStyle.DropDownList;
            cmb_status.DropDownStyle = ComboBoxStyle.DropDownList;
            cmb_department.DropDownStyle = ComboBoxStyle.DropDownList;

            FillGender();
            FillStatus();
            FillDepartment();
            FillPatientList();
        }

        private void frmHomePage_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int selected = dataGridView1.SelectedCells[0].RowIndex;
            if (dataGridView1.Rows[selected].Cells[0].Value == null ||
                dataGridView1.Rows[selected].Cells[0].Value == DBNull.Value)
                return;

            txt_id.Text = dataGridView1.Rows[selected].Cells[0].Value?.ToString() ?? "";
            txt_name.Text = dataGridView1.Rows[selected].Cells[1].Value?.ToString() ?? "";
            txt_surname.Text = dataGridView1.Rows[selected].Cells[2].Value?.ToString() ?? "";
            txt_idno.Text = dataGridView1.Rows[selected].Cells[3].Value?.ToString() ?? "";
            txt_phone.Text = dataGridView1.Rows[selected].Cells[4].Value?.ToString() ?? "";
            txt_age.Text = dataGridView1.Rows[selected].Cells[5].Value?.ToString() ?? "";
            cmb_gender.Text = dataGridView1.Rows[selected].Cells[6].Value?.ToString() ?? "";
            txt_complaint.Text = dataGridView1.Rows[selected].Cells[7].Value?.ToString() ?? "";
            txt_date.Text = Convert.ToDateTime(dataGridView1.Rows[selected].Cells[8].Value)
                                .ToString("yyyy-MM-dd") ?? "";

            cmb_status.SelectedValue = dataGridView1.Rows[selected].Cells[9].Value?.ToString() ?? "";
            cmb_department.SelectedValue = dataGridView1.Rows[selected].Cells[10].Value?.ToString() ?? "";

            object aliveValue = dataGridView1.Rows[selected].Cells[11].Value;
            bool isAlive = false;
            if (aliveValue != null && aliveValue != DBNull.Value)
                bool.TryParse(aliveValue.ToString(), out isAlive);

            rb_yes.Checked = isAlive;
            rb_no.Checked = !isAlive;
        }

        private void btn_save_Click(object sender, EventArgs e)
        {
            
            if(txt_name.Text != "" && txt_surname.Text != "" && cmb_gender.SelectedIndex != 0 && cmb_status.Text !=""
                &&  cmb_department.Text != "" && txt_complaint.Text != "" &&
                txt_phone.Text != "" && txt_idno.Text != "" && txt_age.Text != ""
                )
            {
                Save();
                FillPatientList();
            }
            else
            {
                MessageBox.Show("Please fill in the required fields.","Save Failed", MessageBoxButtons.OK,MessageBoxIcon.Error);
            }

        }

        private void btn_delete_Click(object sender, EventArgs e)
        {
            Delete();
            FillPatientList();
        }

        private void btn_update_Click(object sender, EventArgs e)
        {
            DialogResult dr = MessageBox.Show($"Are you sure you want to Update the patient with ID {txt_id.Text}?", "Yes", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dr == DialogResult.Yes)
            {
                if (cmb_gender.SelectedIndex == 0)
                {
                    MessageBox.Show("The gender value cannot be 'Choose'!");
                    return;
                }
                Update();
                FillPatientList();
            }
        }

        private void btn_clean_Click(object sender, EventArgs e)
        {
            CleanForm();
        }

        private void btn_stat_Click(object sender, EventArgs e)
        {
            frmStatistic statistic = new frmStatistic();
            statistic.Show();
        }


        private void FillPatientList()
        {
            using (var conn = connection.connect())
            {

                using (var list = new NpgsqlCommand(
                    "SELECT * FROM tb_patient ORDER BY is_alive DESC", conn))
                {
                    using (var data = new NpgsqlDataAdapter(list))
                    {
                        DataTable dt = new DataTable();
                        data.Fill(dt);

                        dataGridView1.DataSource = dt;
                    }
                }
            }
        }

        private void FillStatus()
        {
            using (var conn = connection.connect())
            {

                using (NpgsqlCommand status = new NpgsqlCommand(
                    "SELECT * FROM tb_status", conn))
                {
                    NpgsqlDataAdapter data = new NpgsqlDataAdapter(status);

                    DataTable dt = new DataTable();
                    data.Fill(dt);

                    cmb_status.DataSource = dt;
                    cmb_status.DisplayMember = "status_name";
                    cmb_status.ValueMember = "status_id";
                }
            }
        }

        private void FillDepartment()
        {
            using (var conn = connection.connect())
            {
                using (NpgsqlCommand dep = new NpgsqlCommand(
                    "SELECT * FROM tb_department", conn
                    ))
                {

                    NpgsqlDataAdapter data = new NpgsqlDataAdapter(dep);
                    DataTable dt = new DataTable();
                    data.Fill(dt);

                    cmb_department.DataSource = dt;
                    cmb_department.DisplayMember = "department_name";
                    cmb_department.ValueMember = "department_id";

                }
            }
        }

        private void FillGender()
        {
            cmb_gender.Items.Clear();
            cmb_gender.Items.Add("Choose");
            cmb_gender.Items.Add("Male");
            cmb_gender.Items.Add("Female");
            cmb_gender.SelectedIndex = 0;
        }

        private void Save()
        {
            using (var conn = connection.connect())
            {

                using (var check = new NpgsqlCommand(
                    "SELECT COUNT(*) FROM tb_patient WHERE pt_idno = @idno", conn))
                {
                    check.Parameters.AddWithValue("idno", txt_idno.Text.Trim());

                    int count = Convert.ToInt32(check.ExecuteScalar());

                    if (count > 0)
                    {
                        MessageBox.Show("A patient with this ID number already exists!",
                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }

                using (NpgsqlCommand save = new NpgsqlCommand(
                        @"INSERT INTO 
                            tb_patient(pt_name, pt_surname, pt_idno, pt_phone, pt_age, pt_gender, pt_complaint, created_at, pt_status, pt_department, is_alive) 
                            VALUES 
                            (@name, @surname, @idno, @phone, @age, @gender, @complaint,@createdat, @status, @department, @isalive)"
                        ,conn
                    ))
                {
                    save.CommandType = CommandType.Text;
                    save.Parameters.AddWithValue("name", txt_name.Text);
                    save.Parameters.AddWithValue("surname", txt_surname.Text);
                    save.Parameters.AddWithValue("idno", txt_idno.Text);
                    save.Parameters.AddWithValue("phone", txt_phone.Text);
                    save.Parameters.AddWithValue("age", int.Parse(txt_age.Text.ToString()));
                    save.Parameters.AddWithValue("gender", cmb_gender.Text);
                    save.Parameters.AddWithValue("complaint", txt_complaint.Text);
                    save.Parameters.AddWithValue("createdat", DateTime.Now);
                    save.Parameters.AddWithValue("status", cmb_status.SelectedValue);
                    save.Parameters.AddWithValue("department", cmb_department.SelectedValue);

                    if (rb_yes.Checked)
                    {
                        save.Parameters.AddWithValue("isalive", true);
                    }
                    else
                    {
                        save.Parameters.AddWithValue("isalive", false);
                    }

                    save.ExecuteNonQuery();
                    MessageBox.Show("Save Successfully");

                }

            }
        }

        private void Delete()
        {
            using (var conn = connection.connect())
            {

                using (NpgsqlCommand delete = new NpgsqlCommand(
                    @"DELETE FROM tb_patient WHERE id = @pid", conn
                    ))
                {
                    DialogResult dr = MessageBox.Show($"Are you sure you want to delete the patient with ID {txt_id.Text}?", "Yes", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if(dr == DialogResult.Yes)
                    {
                        delete.CommandType = CommandType.Text;
                        delete.Parameters.AddWithValue("pid", int.Parse(txt_id.Text));
                        delete.ExecuteNonQuery();
                        MessageBox.Show("Deleted Successfully");
                    }

                }

            }
        }

        private void Update()
        {
            using (var conn = connection.connect())
            {
                using (NpgsqlCommand update = new NpgsqlCommand(
                        @"UPDATE tb_patient SET pt_name = @name, pt_surname = @surname, pt_idno = @idno, pt_phone = @phone,
                            pt_age = @age, pt_gender = @gender, pt_complaint = @complaint, created_at = @createdat, pt_status = @status,
                            pt_department = @department, is_alive = @isalive
                            WHERE id = @id"
                        , conn
                    ))
                {
                    update.CommandType = CommandType.Text;
                    update.Parameters.AddWithValue("id", int.Parse(txt_id.Text));
                    update.Parameters.AddWithValue("name", txt_name.Text);
                    update.Parameters.AddWithValue("surname", txt_surname.Text);
                    update.Parameters.AddWithValue("idno", txt_idno.Text);
                    update.Parameters.AddWithValue("phone", txt_phone.Text);
                    update.Parameters.AddWithValue("age", int.Parse(txt_age.Text.ToString()));
                    update.Parameters.AddWithValue("gender", cmb_gender.Text);
                    update.Parameters.AddWithValue("complaint", txt_complaint.Text);
                    update.Parameters.AddWithValue("createdat", DateTime.Now);
                    update.Parameters.AddWithValue("status", cmb_status.SelectedValue);
                    update.Parameters.AddWithValue("department", cmb_department.SelectedValue);

                    if (rb_yes.Checked)
                    {
                        update.Parameters.AddWithValue("isalive", true);
                    }
                    else
                    {
                        update.Parameters.AddWithValue("isalive", false);
                    }

                    update.ExecuteNonQuery();
                    MessageBox.Show("Update Successfully");

                }

            }
        }

        private void CleanForm()
        {
            txt_name.Text = "";
            cmb_department.Text = "";
            cmb_gender.SelectedIndex = 0;
            cmb_status.Text = "";
            txt_id.Text = "";
            txt_complaint.Text = "";
            txt_surname.Text = "";
            txt_phone.Text = "";
            txt_idno.Text = "";
            txt_date.Text = "";
            txt_age.Text = "";
            rb_yes.Checked = true;
        }


    }
}
