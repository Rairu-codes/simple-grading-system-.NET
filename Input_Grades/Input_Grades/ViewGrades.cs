using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using MySql.Data.MySqlClient;

namespace Input_Grades
{
    public partial class ViewGrades : Form
    {
        public ViewGrades()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            
            
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void submit_btn_Click(object sender, EventArgs e)
        {
            
            
        }

        private void ViewGrades_Load(object sender, EventArgs e)
        {

        }

        private void back_btn_Click(object sender, EventArgs e)
        {
           
        }

        private void textBox1_Enter(object sender, EventArgs e)
        {
           
        }

        private void id_search_Leave(object sender, EventArgs e)
        {
        }

        private void clear_btn_Click(object sender, EventArgs e)
        {
            
        }

        private void submit_btn_Click_1(object sender, EventArgs e)
        {
            if (firstQ_box.Checked)
            {
                MySQLFunctions function = new MySQLFunctions();

                MySqlCommand cmd = new MySqlCommand();
                cmd.CommandText = "Select QuarterNo,Student_ID, Section, Schoolyear,  Average, Remarks from 1st_quarter WHERE (Student_ID = " + id_search.Text + " AND " + "Schoolyear = " + schoolyr_search.Text + ")";

                dgView.DataSource = function.getData(cmd);

            }

            if (secondQ_box.Checked)
            {
                MySQLFunctions function = new MySQLFunctions();

                MySqlCommand cmd = new MySqlCommand();
                cmd.CommandText = "Select QuarterNo, Student_ID, Section, Schoolyear, Average, Remarks from 2nd_quarter WHERE (Student_ID = " + id_search.Text + " AND " + "Schoolyear = " + schoolyr_search.Text + ")";

                dgView.DataSource = function.getData(cmd);

            }

            if (thirdQ_box.Checked)
            {
                MySQLFunctions function = new MySQLFunctions();

                MySqlCommand cmd = new MySqlCommand();
                cmd.CommandText = "Select QuarterNo, Student_ID,  Section, Schoolyear,  Average, Remarks from 3rd_quarter WHERE (Student_ID = " + id_search.Text + " AND " + "Schoolyear = " + schoolyr_search.Text + ")";

                dgView.DataSource = function.getData(cmd);
            }

            if (fourthQ_box.Checked)
            {
                MySQLFunctions function = new MySQLFunctions();

                MySqlCommand cmd = new MySqlCommand();
                cmd.CommandText = "Select QuarterNo,Student_ID,  Section, Schoolyear,  Average, Remarks from 4th_quarter WHERE (Student_ID = " + id_search.Text + " AND " + "Schoolyear = " + schoolyr_search.Text + ")";

                dgView.DataSource = function.getData(cmd);
            }
            if (FinalGrade_cb.Checked)
                {
                    MySQLFunctions function = new MySQLFunctions();

                    MySqlCommand cmd = new MySqlCommand();
                    cmd.CommandText = "Select * From final_grade WHERE (Student_ID = " + id_search.Text +" AND "+ "School_year = " + schoolyr_search.Text + ")";

                    dgView.DataSource = function.getData(cmd);
                }
            
              
        }

        private void id_search_TextChanged(object sender, EventArgs e)
        {

        }

        private void clear_btn_Click_1(object sender, EventArgs e)
        {
            id_search.Text = "Input Student ID...";
            id_search.ForeColor = Color.Silver;

            firstQ_box.Checked = false;
            secondQ_box.Checked = false;
            thirdQ_box.Checked = false;
            fourthQ_box.Checked = false;
            FinalGrade_cb.Checked = false;
        }

        private void back_btn_Click_1(object sender, EventArgs e)
        {
            this.Hide();
            menu m = new menu();
            m.ShowDialog();
        }

        private void id_search_Enter(object sender, EventArgs e)
        {
            if (id_search.Text == "Input Student ID...")
            {
                id_search.Text = "";
                id_search.ForeColor = Color.Black;
            }
        }

        private void id_search_Leave_1(object sender, EventArgs e)
        {

            if (id_search.Text == "")
            {
                id_search.Text = "Input Student ID...";
                id_search.ForeColor = Color.Silver;
            }
        }

        private void display_btn_Click(object sender, EventArgs e)
        {
            this.Hide();
            DisplayAll view = new DisplayAll();
            view.ShowDialog();
        }

        private void firstQ_box_CheckedChanged(object sender, EventArgs e)
        {
            if (firstQ_box.Checked)
            {
                secondQ_box.Checked = false;
                thirdQ_box.Checked = false;
                fourthQ_box.Checked = false;
                FinalGrade_cb.Checked = false;
            }
            
            
           
        }

        private void secondQ_box_CheckedChanged(object sender, EventArgs e)
        {
            if (secondQ_box.Checked)
            {
                firstQ_box.Checked = false;
                thirdQ_box.Checked = false;
                fourthQ_box.Checked = false;
                FinalGrade_cb.Checked = false;
            }
        }

        private void thirdQ_box_CheckedChanged(object sender, EventArgs e)
        {
            if (thirdQ_box.Checked)
            {
                firstQ_box.Checked = false;
                secondQ_box.Checked = false;
                fourthQ_box.Checked = false;
                FinalGrade_cb.Checked = false;
            }
        }

        private void fourthQ_box_CheckedChanged(object sender, EventArgs e)
        {
            if (fourthQ_box.Checked)
            {
                firstQ_box.Checked = false;
                secondQ_box.Checked = false;
                thirdQ_box.Checked = false;
                FinalGrade_cb.Checked = false;
            }
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            firstQ_box.Checked = false;
            secondQ_box.Checked = false;
            thirdQ_box.Checked = false;
            fourthQ_box.Checked = false;
        }
    }
}
