namespace MakeupClassManagementSystem.Student_Panel
{
    partial class Student_Dashboard_Form
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.panel1 = new System.Windows.Forms.Panel();
            this.Logout_Button = new System.Windows.Forms.Button();
            this.View_Notice_Button = new System.Windows.Forms.Button();
            this.Home_Button = new System.Windows.Forms.Button();
            this.Mycourses_Button = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.panel3 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.Search_Textbox = new System.Windows.Forms.TextBox();
            this.Search_Button = new System.Windows.Forms.Button();
            this.DisplayUpComingClass_Panel = new System.Windows.Forms.Panel();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel3.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Navy;
            this.panel1.Controls.Add(this.Logout_Button);
            this.panel1.Controls.Add(this.View_Notice_Button);
            this.panel1.Controls.Add(this.Home_Button);
            this.panel1.Controls.Add(this.Mycourses_Button);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(331, 690);
            this.panel1.TabIndex = 8;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // Logout_Button
            // 
            this.Logout_Button.BackColor = System.Drawing.Color.Red;
            this.Logout_Button.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Logout_Button.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.Logout_Button.Location = new System.Drawing.Point(14, 635);
            this.Logout_Button.Name = "Logout_Button";
            this.Logout_Button.Size = new System.Drawing.Size(299, 39);
            this.Logout_Button.TabIndex = 6;
            this.Logout_Button.Text = "Log Out";
            this.Logout_Button.UseVisualStyleBackColor = false;
            this.Logout_Button.Click += new System.EventHandler(this.Logout_Button_Click);
            // 
            // View_Notice_Button
            // 
            this.View_Notice_Button.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.View_Notice_Button.Location = new System.Drawing.Point(18, 322);
            this.View_Notice_Button.Name = "View_Notice_Button";
            this.View_Notice_Button.Size = new System.Drawing.Size(293, 66);
            this.View_Notice_Button.TabIndex = 4;
            this.View_Notice_Button.Text = "View Notice";
            this.View_Notice_Button.UseVisualStyleBackColor = true;
            this.View_Notice_Button.Click += new System.EventHandler(this.Notice_Button_Click);
            // 
            // Home_Button
            // 
            this.Home_Button.BackColor = System.Drawing.Color.Gold;
            this.Home_Button.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Home_Button.Location = new System.Drawing.Point(18, 125);
            this.Home_Button.Name = "Home_Button";
            this.Home_Button.Size = new System.Drawing.Size(293, 66);
            this.Home_Button.TabIndex = 2;
            this.Home_Button.Text = "Home";
            this.Home_Button.UseVisualStyleBackColor = false;
            this.Home_Button.Click += new System.EventHandler(this.Home_Button_Click);
            // 
            // Mycourses_Button
            // 
            this.Mycourses_Button.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Mycourses_Button.Location = new System.Drawing.Point(18, 223);
            this.Mycourses_Button.Name = "Mycourses_Button";
            this.Mycourses_Button.Size = new System.Drawing.Size(293, 66);
            this.Mycourses_Button.TabIndex = 1;
            this.Mycourses_Button.Text = "My Courses";
            this.Mycourses_Button.UseVisualStyleBackColor = true;
            this.Mycourses_Button.Click += new System.EventHandler(this.Mycourses_Button_Click);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.SystemColors.InactiveBorder;
            this.panel2.Controls.Add(this.DisplayUpComingClass_Panel);
            this.panel2.Controls.Add(this.panel3);
            this.panel2.Location = new System.Drawing.Point(330, 55);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(970, 636);
            this.panel2.TabIndex = 10;
            this.panel2.Paint += new System.Windows.Forms.PaintEventHandler(this.panel2_Paint);
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.RoyalBlue;
            this.panel3.Controls.Add(this.label1);
            this.panel3.Location = new System.Drawing.Point(0, 3);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(967, 50);
            this.panel3.TabIndex = 2;
            this.panel3.Paint += new System.Windows.Forms.PaintEventHandler(this.panel3_Paint);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label1.Location = new System.Drawing.Point(282, 5);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(401, 36);
            this.label1.TabIndex = 1;
            this.label1.Text = "Up Coming Make-up Classes";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // Search_Textbox
            // 
            this.Search_Textbox.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Search_Textbox.Location = new System.Drawing.Point(814, 11);
            this.Search_Textbox.Name = "Search_Textbox";
            this.Search_Textbox.Size = new System.Drawing.Size(359, 34);
            this.Search_Textbox.TabIndex = 9;
            this.Search_Textbox.TextChanged += new System.EventHandler(this.Search_Textbox_TextChanged);
            // 
            // Search_Button
            // 
            this.Search_Button.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Search_Button.Location = new System.Drawing.Point(1179, 8);
            this.Search_Button.Name = "Search_Button";
            this.Search_Button.Size = new System.Drawing.Size(106, 41);
            this.Search_Button.TabIndex = 11;
            this.Search_Button.Text = "Search";
            this.Search_Button.UseVisualStyleBackColor = true;
            this.Search_Button.Click += new System.EventHandler(this.Search_Button_Click);
            // 
            // DisplayUpComingClass_Panel
            // 
            this.DisplayUpComingClass_Panel.BackColor = System.Drawing.SystemColors.HighlightText;
            this.DisplayUpComingClass_Panel.Location = new System.Drawing.Point(17, 70);
            this.DisplayUpComingClass_Panel.Name = "DisplayUpComingClass_Panel";
            this.DisplayUpComingClass_Panel.Size = new System.Drawing.Size(929, 332);
            this.DisplayUpComingClass_Panel.TabIndex = 3;
            this.DisplayUpComingClass_Panel.Paint += new System.Windows.Forms.PaintEventHandler(this.DisplayUpComingClass_Panel_Paint);
            // 
            // Student_Dashboard_Form
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1298, 690);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.Search_Textbox);
            this.Controls.Add(this.Search_Button);
            this.Name = "Student_Dashboard_Form";
            this.Text = "Student_Dashboard_Form";
            this.Load += new System.EventHandler(this.Student_Dashboard_Form_Load);
            this.panel1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button Logout_Button;
        private System.Windows.Forms.Button View_Notice_Button;
        private System.Windows.Forms.Button Home_Button;
        private System.Windows.Forms.Button Mycourses_Button;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox Search_Textbox;
        private System.Windows.Forms.Button Search_Button;
        private System.Windows.Forms.Panel DisplayUpComingClass_Panel;
    }
}