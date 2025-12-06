using Npgsql;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace hospital_management_system
{
    public partial class frmStatistic : Form
    {
        public frmStatistic()
        {
            InitializeComponent();
        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        frmSQLConnection connection = new frmSQLConnection();

        private void frmStatistic_Load(object sender, EventArgs e)
        {
            deceasedPatientCount();
            totalPatient();
            countMalePatient();
            countFemalePatient();
            avgAge();
        }

        private void totalPatient()
        {
            using (var conn = connection.connect())
            {

                using (NpgsqlCommand total = new NpgsqlCommand(
                    @"SELECT COUNT(*) FROM tb_patient", conn
                    ))
                {
                    NpgsqlDataReader ndr = total.ExecuteReader();
                    ndr.Read();
                    lbl_total.Text = ndr[0].ToString();

                }

            }
            
        }

        private void avgAge()
        {
            using (var conn = connection.connect())
            {
                using (NpgsqlCommand avg = new NpgsqlCommand(
                    @"SELECT ROUND(AVG(pt_age),2) FROM tb_patient", conn
                    ))
                {
                    NpgsqlDataReader data = avg.ExecuteReader();
                    data.Read();
                    lbl_avgage.Text = data[0].ToString();


                }
            }
        }

        private void countMalePatient()
        {
            using (var conn = connection.connect())
            {
                using (NpgsqlCommand countMale = new NpgsqlCommand(
                    @"SELECT COUNT(*) FROM tb_patient WHERE pt_gender = 'Male'", conn
                    ))
                {
                    NpgsqlDataReader data = countMale.ExecuteReader();
                    data.Read();
                    lbl_male.Text = data[0].ToString();

                }
            }
        }

        private void countFemalePatient()
        {
            using (var conn = connection.connect())
            {
                using (NpgsqlCommand countMale = new NpgsqlCommand(
                    @"SELECT COUNT(*) FROM tb_patient WHERE pt_gender = 'Female'", conn
                    ))
                {
                    NpgsqlDataReader data = countMale.ExecuteReader();
                    data.Read();
                    lbl_female.Text = data[0].ToString();

                }
            }
        }

        private void deceasedPatientCount()
        {
            using (var conn = connection.connect())
            {
                using (NpgsqlCommand countMale = new NpgsqlCommand(
                    @"SELECT COUNT(*) FROM tb_patient WHERE is_alive = 'false'", conn
                    ))
                {
                    NpgsqlDataReader data = countMale.ExecuteReader();
                    data.Read();
                    lbl_dec.Text = data[0].ToString();

                }
            }
        }


    }
}
