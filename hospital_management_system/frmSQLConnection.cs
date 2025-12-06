using Npgsql;
using System.Data;
using System.Data.SqlClient;

namespace hospital_management_system
{
    class frmSQLConnection
    {
    
        string connString = "server=localhost;userid=postgres;password=12345;database=db_hospitalManagementSystem";

        public NpgsqlConnection connect()
        {
            NpgsqlConnection connect = new NpgsqlConnection(connString);
            connect.Open();
            return connect;
        }

    }
}

