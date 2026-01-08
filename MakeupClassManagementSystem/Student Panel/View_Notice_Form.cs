using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MakeupClassManagementSystem.Student_Panel
{
    public partial class View_Notice_Form : Form
    {
        public View_Notice_Form()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Home_Button_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Mycourses_Button_Click(object sender, EventArgs e)
        {
            var form = new St_MyCourses_Form(0);
            form.FormClosed += (s, args) => this.Show();
            this.Hide();
            form.Show();
        }

        private void Logout_button_Click(object sender, EventArgs e)
        {
            Application.Restart();
        }

        private void Logout_Button_Click(object sender, EventArgs e)
        {
            Application.Restart();
        }
    }
}
