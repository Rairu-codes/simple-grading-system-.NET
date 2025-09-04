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

namespace Input_Grades
{
    public partial class menu : Form
    {
        public menu()
        {
            InitializeComponent();
        }

        private void input_btn_Click(object sender, EventArgs e)
        {
            
            
        }
        private void view_btn_Click(object sender, EventArgs e)
        {
           
        }

        private void input_btn_Click_1(object sender, EventArgs e)
        {
            this.Hide();
            Input inputGrade = new Input();
            inputGrade.ShowDialog();
            
        }

        private void view_btn_Click_1(object sender, EventArgs e)
        {
            this.Hide();
            ViewGrades view = new ViewGrades();
            view.ShowDialog();
            
        }
    }
}
