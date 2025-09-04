using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Input_Grades
{
    internal class MySQLFunctions
    {
        public MySqlConnection connect()
        {
            Properties.Settings settings = new Properties.Settings();

            return new MySqlConnection(String.Format("server={0};port={1};username={2};password={3};database={4};Connection Timeout = 60;", settings.server, settings.port, settings.username, settings.password, settings.database));
        }

        public bool ExecuteCommand(MySqlCommand cmd, String message)
        {
            try
            {
                MySqlConnection con = connect();
                cmd.Connection = con;
                con.Open();


                cmd.ExecuteNonQuery();

                MessageBox.Show(message, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Mysql error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

        }

        public DataTable getData(MySqlCommand cmd)
        {
            DataTable dt = new DataTable();
            try
            {
                MySqlConnection con = connect();
                cmd.Connection = con;
                con.Open();

                MySqlDataAdapter adp = new MySqlDataAdapter();

                adp.SelectCommand = cmd;
                adp.Fill(dt);
                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "MySQL Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return dt;
        }

    }
}
