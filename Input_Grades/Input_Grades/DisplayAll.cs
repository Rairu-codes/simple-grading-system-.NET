using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using System.Xml.Linq;

namespace Input_Grades
{
    public partial class DisplayAll : Form
    {
        public DisplayAll()
        {
            InitializeComponent();
        }

        private void list_box_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void ok_btn_Click(object sender, EventArgs e)
        {
            
        }
       
        private void dgViewAll_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
           

           
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

            
        }

        private void select_ok_Click(object sender, EventArgs e)
        {
           
            }

        private void Q4_btn_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void back_btn_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ok_btn_Click_1(object sender, EventArgs e)
        {
            if (Q1_btn.Checked)
            {
                MySQLFunctions function = new MySQLFunctions();

                MySqlCommand cmd = new MySqlCommand();
                cmd.CommandText = "Select QuarterNo,Student_ID, Section, Schoolyear,  Average, Remarks from 1st_quarter WHERE ( Schoolyear = " + schoolyr_search.Text + ")";
                dgViewAll.DataSource = function.getData(cmd);
            }

            if (Q2_btn.Checked)
            {
                MySQLFunctions function = new MySQLFunctions();

                MySqlCommand cmd = new MySqlCommand();
                cmd.CommandText = "Select  QuarterNo,Student_ID, Section, Schoolyear, Average, Remarks from 2nd_quarter WHERE(Schoolyear = " + schoolyr_search.Text + ")";
                dgViewAll.DataSource = function.getData(cmd);
            }

            if (Q3_btn.Checked)
            {
                MySQLFunctions function = new MySQLFunctions();

                MySqlCommand cmd = new MySqlCommand();
                cmd.CommandText = "Select QuarterNo,Student_ID,  Section, Schoolyear,  Average, Remarks from 3rd_quarter WHERE ( Schoolyear = " + schoolyr_search.Text + ")";
                dgViewAll.DataSource = function.getData(cmd);
            }

            if (Q4_btn.Checked)
            {
                MySQLFunctions function = new MySQLFunctions();

                MySqlCommand cmd = new MySqlCommand();
                cmd.CommandText = "Select QuarterNo, Student_ID, Section, Schoolyear,  Average, Remarks from 4th_quarter WHERE ( Schoolyear = " + schoolyr_search.Text + ")";
                dgViewAll.DataSource = function.getData(cmd);
            }

            if (FG_btn.Checked)
            {
                MySQLFunctions function = new MySQLFunctions();

                MySqlCommand cmd = new MySqlCommand();
                cmd.CommandText = "Select * from final_grade  WHERE ( School_Year = " + schoolyr_search.Text + ")";
                dgViewAll.DataSource = function.getData(cmd);
            }

        }

        private void back_btn_Click_1(object sender, EventArgs e)
        {
            this.Hide();
            ViewGrades view = new ViewGrades();
            view.ShowDialog();
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }
    }
}
