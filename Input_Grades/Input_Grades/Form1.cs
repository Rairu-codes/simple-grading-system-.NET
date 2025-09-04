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
using System.Xml.Linq;
using MySql.Data.MySqlClient;
using System.Reflection.Emit;

namespace Input_Grades
{
    public partial class Input : Form
    {
        public Input()
        {
            InitializeComponent();
        }

        private void clear_Click(object sender, EventArgs e)
        {
            studid_tb.Clear();
            yrlvl_cb.SelectedIndex = -1;
            section_cb.SelectedIndex = -1;
            school_yr.SelectedIndex = -1;
            math_tb.Clear();
            science_tb.Clear();
            hekasi_tb.Clear();
            filipino_tb.Clear();
            english_tb.Clear();
            mapeh_tb.Clear();
            grade_label.Text = "";
            remarks_label.Text = "";
            checkBox1.Checked = false;
            checkBox2.Checked = false;
            checkBox3.Checked = false;
            checkBox4.Checked = false;

        }

        private void save_Click(object sender, EventArgs e)
        {
            if (checkBox1.Checked)
            {
                MySQLFunctions function = new MySQLFunctions();
                MySqlCommand cmd = new MySqlCommand();
                cmd.CommandText = cmd.CommandText = "INSERT INTO grading_1stqt(QuarterNo,Student_ID,Year_Level,Section,School Year,Math,Science,Hekasi,Filipino,English,MAPEH,Average,Remarks) VALUES(1,@studid,@year,@sec,@sy,@math,@sci,@hek,@fil,@eng,@mapeh,@avg,@remarks)";
                cmd.Parameters.AddWithValue("@studid", studid_tb.Text);
                cmd.Parameters.AddWithValue("@year", yrlvl_cb.Text);
                cmd.Parameters.AddWithValue("@sec", section_cb.Text);
                cmd.Parameters.AddWithValue("@sy", school_yr.Text);
                cmd.Parameters.AddWithValue("@math", math_tb.Text);
                cmd.Parameters.AddWithValue("@sci", science_tb.Text);
                cmd.Parameters.AddWithValue("@hek", hekasi_tb.Text);
                cmd.Parameters.AddWithValue("@fil", filipino_tb.Text);
                cmd.Parameters.AddWithValue("@eng", english_tb.Text);
                cmd.Parameters.AddWithValue("@mapeh", mapeh_tb.Text);
                cmd.Parameters.AddWithValue("@avg", grade_label.Text);
                cmd.Parameters.AddWithValue("@remarks", remarks_label.Text);

                DialogResult dialogResult = MessageBox.Show("Are you sure you want to save these data?", "SAVE DATA", MessageBoxButtons.YesNo);
                if (dialogResult == DialogResult.Yes)
                {
                    function.ExecuteCommand(cmd, "Successfully added to Grading System!");
                }
                else if (dialogResult == DialogResult.No)
                {
                    //do something else
                }

                cmd.CommandText = "Select * from grading_1stqt";
            }
            if (checkBox2.Checked)
            {
                MySQLFunctions function = new MySQLFunctions();
                MySqlCommand cmd = new MySqlCommand();
                cmd.CommandText = cmd.CommandText = "INSERT INTO grading_2ndqt(QuarterNo,Student_ID,Year_Level,Section,School Year,Math,Science,Hekasi,Filipino,English,MAPEH,Average,Remarks) VALUES(2,@studid,@year,@sec,@sy,@math,@sci,@hek,@fil,@eng,@mapeh,@avg,@remarks)";
                cmd.Parameters.AddWithValue("@studid", studid_tb.Text);
                cmd.Parameters.AddWithValue("@year", yrlvl_cb.Text);
                cmd.Parameters.AddWithValue("@sec", section_cb.Text);
                cmd.Parameters.AddWithValue("@sy", school_yr.Text);
                cmd.Parameters.AddWithValue("@math", math_tb.Text);
                cmd.Parameters.AddWithValue("@sci", science_tb.Text);
                cmd.Parameters.AddWithValue("@hek", hekasi_tb.Text);
                cmd.Parameters.AddWithValue("@fil", filipino_tb.Text);
                cmd.Parameters.AddWithValue("@eng", english_tb.Text);
                cmd.Parameters.AddWithValue("@mapeh", mapeh_tb.Text);
                cmd.Parameters.AddWithValue("@avg", grade_label.Text);
                cmd.Parameters.AddWithValue("@remarks", remarks_label.Text);


                DialogResult dialogResult = MessageBox.Show("Are you sure you want to save these data?", "SAVE DATA", MessageBoxButtons.YesNo);
                if (dialogResult == DialogResult.Yes)
                {
                    function.ExecuteCommand(cmd, "Successfully added to Grading System!");
                }
                else if (dialogResult == DialogResult.No)
                {
                    //do something else
                }
                cmd.CommandText = "Select * from grading_2ndqt";
            }
            if (checkBox3.Checked)
            {
                MySQLFunctions function = new MySQLFunctions();
                MySqlCommand cmd = new MySqlCommand();
                cmd.CommandText = cmd.CommandText = "INSERT INTO grading_3rdqt(QuarterNo,Student_ID,Year_Level,Section,School Year,Math,Science,Hekasi,Filipino,English,MAPEH,Average,Remarks) VALUES(3,@studid,@year,@sec,@sy,@math,@sci,@hek,@fil,@eng,@mapeh,@avg,@remarks)";
                cmd.Parameters.AddWithValue("@studid", studid_tb.Text);
                cmd.Parameters.AddWithValue("@year", yrlvl_cb.Text);
                cmd.Parameters.AddWithValue("@sec", section_cb.Text);
                cmd.Parameters.AddWithValue("@sy", school_yr.Text);
                cmd.Parameters.AddWithValue("@math", math_tb.Text);
                cmd.Parameters.AddWithValue("@sci", science_tb.Text);
                cmd.Parameters.AddWithValue("@hek", hekasi_tb.Text);
                cmd.Parameters.AddWithValue("@fil", filipino_tb.Text);
                cmd.Parameters.AddWithValue("@eng", english_tb.Text);
                cmd.Parameters.AddWithValue("@mapeh", mapeh_tb.Text);
                cmd.Parameters.AddWithValue("@avg", grade_label.Text);
                cmd.Parameters.AddWithValue("@remarks", remarks_label.Text);


                DialogResult dialogResult = MessageBox.Show("Are you sure you want to save these data?", "SAVE DATA", MessageBoxButtons.YesNo);
                if (dialogResult == DialogResult.Yes)
                {
                    function.ExecuteCommand(cmd, "Successfully added to Grading System!");
                }
                else if (dialogResult == DialogResult.No)
                {
                    //do something else
                }
                cmd.CommandText = "Select * from grading_3rdqt";
            }
            if (checkBox4.Checked)
            {
                MySQLFunctions function = new MySQLFunctions();
                MySqlCommand cmd = new MySqlCommand();
                cmd.CommandText = cmd.CommandText = "INSERT INTO grading_4thqt(QuarterNo,Student_ID,Year_Level,Section,School Year,Math,Science,Hekasi,Filipino,English,MAPEH,Average,Remarks) VALUES(4,@studid,@year,@sec,@sy,@math,@sci,@hek,@fil,@eng,@mapeh,@avg,@remarks)";
                cmd.Parameters.AddWithValue("@studid", studid_tb.Text);
                cmd.Parameters.AddWithValue("@year", yrlvl_cb.Text);
                cmd.Parameters.AddWithValue("@sec", section_cb.Text);
                cmd.Parameters.AddWithValue("@sy", school_yr.Text);
                cmd.Parameters.AddWithValue("@math", math_tb.Text);
                cmd.Parameters.AddWithValue("@sci", science_tb.Text);
                cmd.Parameters.AddWithValue("@hek", hekasi_tb.Text);
                cmd.Parameters.AddWithValue("@fil", filipino_tb.Text);
                cmd.Parameters.AddWithValue("@eng", english_tb.Text);
                cmd.Parameters.AddWithValue("@mapeh", mapeh_tb.Text);
                cmd.Parameters.AddWithValue("@avg", grade_label.Text);
                cmd.Parameters.AddWithValue("@remarks", remarks_label.Text);



                DialogResult dialogResult = MessageBox.Show("Are you sure you want to save these data?", "SAVE DATA", MessageBoxButtons.YesNo);
                if (dialogResult == DialogResult.Yes)
                {
                    function.ExecuteCommand(cmd, "Successfully added to Grading System!");
                }
                else if (dialogResult == DialogResult.No)
                {
                    //do something else
                }
                cmd.CommandText = "Select * from grading_4thqt";
            }
        }

        private void compute_Click(object sender, EventArgs e)
        {
            int math = int.Parse(math_tb.Text);
            int science = int.Parse(science_tb.Text);
            int hekasi = int.Parse(hekasi_tb.Text);
            int filipino = int.Parse(math_tb.Text);
            int english = int.Parse(english_tb.Text);
            int mapeh = int.Parse(mapeh_tb.Text);
            int total = (math + science + hekasi + filipino + english + mapeh);
            double avg = total / 6;

            float asd = (float)Convert.ToDouble(avg);

            grade_label.Text = asd.ToString();

            if (avg <= 74)
            {

                remarks_label.Text = "FAILED";
                remarks_label.ForeColor = Color.Red;
            }
            else
            {
                remarks_label.Text = "PASSED";
                remarks_label.ForeColor = Color.Green;


            }

        }

        private void delete_Click(object sender, EventArgs e)
        {
            if (checkBox1.Checked)
            {
                MySQLFunctions function = new MySQLFunctions();
                MySqlCommand cmd = new MySqlCommand();

                cmd.CommandText = "DELETE FROM 1st_quarter WHERE (Student_ID = " + studid_tb.Text + ")";

                dgdata.DataSource = function.getData(cmd);

                DialogResult dialogResult = MessageBox.Show("Are you sure you want to delete this data?", "DELETE", MessageBoxButtons.YesNo);
                if (dialogResult == DialogResult.Yes)
                {
                    MessageBox.Show("Successfully deleted data!");
                }
                else if (dialogResult == DialogResult.No)
                {
                    //do something else
                }


            }
            if (checkBox2.Checked)
            {
                MySQLFunctions function = new MySQLFunctions();
                MySqlCommand cmd = new MySqlCommand();

                cmd.CommandText = "DELETE FROM 2nd_quarter WHERE (Student_ID = " + studid_tb.Text + ")";

                dgdata.DataSource = function.getData(cmd);

                DialogResult dialogResult = MessageBox.Show("Are you sure you want to delete this data?", "DELETE", MessageBoxButtons.YesNo);
                if (dialogResult == DialogResult.Yes)
                {
                    MessageBox.Show("Successfully deleted data!");
                }
                else if (dialogResult == DialogResult.No)
                {
                    //do something else
                }
            }
            if (checkBox3.Checked)
            {
                MySQLFunctions function = new MySQLFunctions();
                MySqlCommand cmd = new MySqlCommand();

                cmd.CommandText = "DELETE FROM 3rd_quarter WHERE (Student_ID = " + studid_tb.Text + ")";

                dgdata.DataSource = function.getData(cmd);

                DialogResult dialogResult = MessageBox.Show("Are you sure you want to delete this data?", "DELETE", MessageBoxButtons.YesNo);
                if (dialogResult == DialogResult.Yes)
                {
                    MessageBox.Show("Successfully deleted data!");
                }
                else if (dialogResult == DialogResult.No)
                {
                    //do something else
                }
            }
            if (checkBox4.Checked)
            {
                MySQLFunctions function = new MySQLFunctions();
                MySqlCommand cmd = new MySqlCommand();

                cmd.CommandText = "DELETE FROM 4th_quarter WHERE (Student_ID = " + studid_tb.Text + ")";

                dgdata.DataSource = function.getData(cmd);

                DialogResult dialogResult = MessageBox.Show("Are you sure you want to delete this data?", "DELETE", MessageBoxButtons.YesNo);
                if (dialogResult == DialogResult.Yes)
                {
                    MessageBox.Show("Successfully deleted data!");
                }
                else if (dialogResult == DialogResult.No)
                {
                    //do something else
                }
            }
        }

        private void submit_Click(object sender, EventArgs e)
        {
            if (checkBox1.Checked)
            {
                MySQLFunctions function = new MySQLFunctions();

                MySqlCommand cmd = new MySqlCommand();
                cmd.CommandText = "Select * from grading_1stqt";

                dgdata.DataSource = function.getData(cmd);

            }
            if (checkBox2.Checked)
            {
                MySQLFunctions function = new MySQLFunctions();

                MySqlCommand cmd = new MySqlCommand();
                cmd.CommandText = "Select * from grading_2ndqt";

                dgdata.DataSource = function.getData(cmd);

            }
            if (checkBox3.Checked)
            {
                MySQLFunctions function = new MySQLFunctions();

                MySqlCommand cmd = new MySqlCommand();
                cmd.CommandText = "Select * from grading_3rdqt";

                dgdata.DataSource = function.getData(cmd);

            }
            if (checkBox4.Checked)
            {
                MySQLFunctions function = new MySQLFunctions();

                MySqlCommand cmd = new MySqlCommand();
                cmd.CommandText = "Select * from grading_4thqt";

                dgdata.DataSource = function.getData(cmd);

            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            MySQLFunctions function = new MySQLFunctions();
            if (checkBox1.Checked)
            {
                MySqlCommand cmd = new MySqlCommand();
                cmd.CommandText = "Select * from 1st_Quarter";

                dgdata.DataSource = function.getData(cmd);
            }
            if (checkBox2.Checked)
            {
                MySqlCommand cmd = new MySqlCommand();
                cmd.CommandText = "Select * from 2nd_Quarter";

                dgdata.DataSource = function.getData(cmd);
            }
            if (checkBox3.Checked)
            {
                MySqlCommand cmd = new MySqlCommand();
                cmd.CommandText = "Select * from 3rd_Quarter";

                dgdata.DataSource = function.getData(cmd);
            }
            if (checkBox4.Checked)
            {
                MySqlCommand cmd = new MySqlCommand();
                cmd.CommandText = "Select * from 4th_Quarter";

                dgdata.DataSource = function.getData(cmd);
            }
        }

        private void update_Click(object sender, EventArgs e)
        {
            MySQLFunctions function = new MySQLFunctions();
            MySqlCommand cmd = new MySqlCommand();
            if (checkBox1.Checked)
            {
                cmd.CommandText = "UPDATE `grading_system`.`1st_quarter` SET `Math` = '" + math_tb.Text + "', `Science` = '" + science_tb.Text + "', `Hekasi` = '" + hekasi_tb.Text + "', `Filipino` = '" + filipino_tb.Text + "', `English` = '" + english_tb.Text + "', `Mapeh` = '" + mapeh_tb.Text + "', `Average` = '" + grade_label + "', `Remarks` = '" + remarks_label.Text + "'WHERE (Student_ID = " + studid_tb.Text + ")";
                cmd.Parameters.AddWithValue("@year", yrlvl_cb.Text);
                cmd.Parameters.AddWithValue("@sec", section_cb.Text);
                cmd.Parameters.AddWithValue("@sy", school_yr.Text);
                cmd.Parameters.AddWithValue("@math", math_tb.Text);
                cmd.Parameters.AddWithValue("@sci", science_tb.Text);
                cmd.Parameters.AddWithValue("@hek", hekasi_tb.Text);
                cmd.Parameters.AddWithValue("@fil", filipino_tb.Text);
                cmd.Parameters.AddWithValue("@eng", english_tb.Text);
                cmd.Parameters.AddWithValue("@mapeh", mapeh_tb.Text);
                cmd.Parameters.AddWithValue("@avg", grade_label.Text);
                cmd.Parameters.AddWithValue("@remarks", remarks_label.Text);

                dgdata.DataSource = function.getData(cmd);

                DialogResult dialogResult = MessageBox.Show("Are you sure you want to update this data?", "UPDATE", MessageBoxButtons.YesNo);
                if (dialogResult == DialogResult.Yes)
                {
                    MessageBox.Show("Successfully updated data!");
                }
                else if (dialogResult == DialogResult.No)
                {
                    //do something else
                }
            }

            if (checkBox2.Checked)
            {
                cmd.CommandText = "UPDATE `grading_system`.`2nd_quarter` SET `Math` = '" + math_tb.Text + "', `Science` = '" + science_tb.Text + "', `Hekasi` = '" + hekasi_tb.Text + "', `Filipino` = '" + filipino_tb.Text + "', `English` = '" + english_tb.Text + "', `Mapeh` = '" + mapeh_tb.Text + "', `Average` = '" + grade_label + "', `Remarks` = '" + remarks_label.Text + "'WHERE (Student_ID = " + studid_tb.Text + ")";

                cmd.Parameters.AddWithValue("@math", math_tb.Text);
                cmd.Parameters.AddWithValue("@sci", science_tb.Text);
                cmd.Parameters.AddWithValue("@hek", hekasi_tb.Text);
                cmd.Parameters.AddWithValue("@fil", filipino_tb.Text);
                cmd.Parameters.AddWithValue("@eng", english_tb.Text);
                cmd.Parameters.AddWithValue("@mapeh", mapeh_tb.Text);
                cmd.Parameters.AddWithValue("@avg", grade_label.Text);
                cmd.Parameters.AddWithValue("@remarks", remarks_label.Text);

                dgdata.DataSource = function.getData(cmd);

                DialogResult dialogResult = MessageBox.Show("Are you sure you want to update this data?", "UPDATE", MessageBoxButtons.YesNo);
                if (dialogResult == DialogResult.Yes)
                {
                    MessageBox.Show("Successfully updated data!");
                }
                else if (dialogResult == DialogResult.No)
                {
                    //do something else
                }
            }

            if (checkBox3.Checked)
            {
                cmd.CommandText = "UPDATE `grading_system`.`3rd_quarter` SET `Math` = '" + math_tb.Text + "', `Science` = '" + science_tb.Text + "', `Hekasi` = '" + hekasi_tb.Text + "', `Filipino` = '" + filipino_tb.Text + "', `English` = '" + english_tb.Text + "', `Mapeh` = '" + mapeh_tb.Text + "', `Average` = '" + grade_label + "', `Remarks` = '" + remarks_label.Text + "'WHERE (Student_ID = " + studid_tb.Text + ")";

                cmd.Parameters.AddWithValue("@year", yrlvl_cb.Text);
                cmd.Parameters.AddWithValue("@sec", section_cb.Text);
                cmd.Parameters.AddWithValue("@sy", school_yr.Text);
                cmd.Parameters.AddWithValue("@math", math_tb.Text);
                cmd.Parameters.AddWithValue("@sci", science_tb.Text);
                cmd.Parameters.AddWithValue("@hek", hekasi_tb.Text);
                cmd.Parameters.AddWithValue("@fil", filipino_tb.Text);
                cmd.Parameters.AddWithValue("@eng", english_tb.Text);
                cmd.Parameters.AddWithValue("@mapeh", mapeh_tb.Text);
                cmd.Parameters.AddWithValue("@avg", grade_label.Text);
                cmd.Parameters.AddWithValue("@remarks", remarks_label.Text);

                dgdata.DataSource = function.getData(cmd);

                DialogResult dialogResult = MessageBox.Show("Are you sure you want to update this data?", "UPDATE", MessageBoxButtons.YesNo);
                if (dialogResult == DialogResult.Yes)
                {
                    MessageBox.Show("Successfully updated data!");
                }
                else if (dialogResult == DialogResult.No)
                {
                    //do something else
                }
            }

            if (checkBox4.Checked)
            {
                cmd.CommandText = "UPDATE `grading_system`.`4th_quarter` SET `Math` = '" + math_tb.Text + "', `Science` = '" + science_tb.Text + "', `Hekasi` = '" + hekasi_tb.Text + "', `Filipino` = '" + filipino_tb.Text + "', `English` = '" + english_tb.Text + "', `Mapeh` = '" + mapeh_tb.Text + "', `Average` = '" + grade_label + "', `Remarks` = '" + remarks_label.Text + "'WHERE (Student_ID = " + studid_tb.Text + ")";

                cmd.Parameters.AddWithValue("@year", yrlvl_cb.Text);
                cmd.Parameters.AddWithValue("@sec", section_cb.Text);
                cmd.Parameters.AddWithValue("@sy", school_yr.Text);
                cmd.Parameters.AddWithValue("@math", math_tb.Text);
                cmd.Parameters.AddWithValue("@sci", science_tb.Text);
                cmd.Parameters.AddWithValue("@hek", hekasi_tb.Text);
                cmd.Parameters.AddWithValue("@fil", filipino_tb.Text);
                cmd.Parameters.AddWithValue("@eng", english_tb.Text);
                cmd.Parameters.AddWithValue("@mapeh", mapeh_tb.Text);
                cmd.Parameters.AddWithValue("@avg", grade_label.Text);
                cmd.Parameters.AddWithValue("@remarks", remarks_label.Text);

                dgdata.DataSource = function.getData(cmd);

                DialogResult dialogResult = MessageBox.Show("Are you sure you want to update this data?", "UPDATE", MessageBoxButtons.YesNo);
                if (dialogResult == DialogResult.Yes)
                {
                    MessageBox.Show("Successfully updated data!");
                }
                else if (dialogResult == DialogResult.No)
                {
                    //do something else
                }
            }


        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked)
            {
                checkBox2.Checked = false;
                checkBox3.Checked = false;
                checkBox4.Checked = false;
            }
        }

        private void back_btn_Click(object sender, EventArgs e)
        {
            this.Hide();
            menu m = new menu();
            m.ShowDialog();
        }

        private void dgdata_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void yrlvl_cb_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox2.Checked)
            {
                checkBox1.Checked = false;
                checkBox3.Checked = false;
                checkBox4.Checked = false;
            }
        }

        private void checkBox3_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox3.Checked)
            {
                checkBox1.Checked = false;
                checkBox2.Checked = false;
                checkBox4.Checked = false;
            }
        }

        private void checkBox4_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox4.Checked)
            {
                checkBox1.Checked = false;
                checkBox2.Checked = false;
                checkBox3.Checked = false;
            }
        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel5_Paint(object sender, PaintEventArgs e)
        {

        }

        private void display_avg_Click(object sender, EventArgs e)
        {
            MySQLFunctions function = new MySQLFunctions();
            MySqlCommand cmd = new MySqlCommand();
            cmd.CommandText = "Select * from final_grade";

            dgData2.DataSource = function.getData(cmd);
        }

        private void Input_Load(object sender, EventArgs e)
        {

        }

        private void compute_fg_Click(object sender, EventArgs e)
        {
            int first = int.Parse(first_tb.Text);
            int second = int.Parse(second_tb.Text);
            int third = int.Parse(third_tb.Text);
            int fourth = int.Parse(fourth_tb.Text);

            int total = (first + second + third + fourth);
            double avg = total / 4;

            float asd = (float)Convert.ToDouble(avg);

            final_avg.Text = asd.ToString();

            if (avg <= 74)
            {

                final_remarks.Text = "FAILED";
                final_remarks.ForeColor = Color.Red;
            }
            else
            {
                final_remarks.Text = "PASSED";
                final_remarks.ForeColor = Color.Green;

            }

            if (avg >= 90)
            {
                descriptor.Text = "OutStanding";
                descriptor.ForeColor = Color.Green;
            }
            else
            {
                if (avg <= 89)
                {
                    descriptor.Text = "Very Satisfactory";
                    descriptor.ForeColor = Color.Blue;
                }
                if (avg <= 84)
                {
                    descriptor.Text = "Satisfactory";
                    descriptor.ForeColor = Color.Blue;
                }
                if (avg <= 79)
                {
                    descriptor.Text = "Fairly Satisfactory";
                    descriptor.ForeColor = Color.Blue;
                }
                if (avg <= 74)
                {
                    descriptor.Text = "Did not meet";
                    descriptor.ForeColor = Color.Red;
                }


            }
        }

        private void save_fg_Click(object sender, EventArgs e)
        {
            MySQLFunctions function = new MySQLFunctions();
            MySqlCommand cmd = new MySqlCommand();
            cmd.CommandText = cmd.CommandText = "INSERT INTO finalgrade_tbl(Student_ID,School_Year,1st_Quarter,2nd_Quarter,3rd_Quarter,4th_Quarter,Final_Grade,Descriptor,Remarks) VALUES(@studid,@year,@1st,@2nd,@3rd,@4th,@fg,@desc,@remarks)";
            cmd.Parameters.AddWithValue("@studid", studid_tb.Text);
            cmd.Parameters.AddWithValue("@year", school_yr.Text);
            cmd.Parameters.AddWithValue("@1st", first_tb.Text);
            cmd.Parameters.AddWithValue("@2nd", second_tb.Text);
            cmd.Parameters.AddWithValue("@3rd", third_tb.Text);
            cmd.Parameters.AddWithValue("@4th", fourth_tb.Text);
            cmd.Parameters.AddWithValue("@fg", final_avg.Text);
            cmd.Parameters.AddWithValue("@desc", descriptor.Text);
            cmd.Parameters.AddWithValue("@remarks", remarks_label.Text);

            DialogResult dialogResult = MessageBox.Show("Are you sure you want to save these data?", "SAVE DATA", MessageBoxButtons.YesNo);
            if (dialogResult == DialogResult.Yes)
            {
                function.ExecuteCommand(cmd, "Successfully added to Grading System!");
            }
            else if (dialogResult == DialogResult.No)
            {
                //do something else
            }
        }

        private void clear_fg_Click(object sender, EventArgs e)
        {

            first_tb.Clear();
            second_tb.Clear();
            third_tb.Clear();
            fourth_tb.Clear();
        }
    }
}

