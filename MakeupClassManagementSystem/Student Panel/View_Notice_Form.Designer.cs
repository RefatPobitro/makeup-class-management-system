namespace MakeupClassManagementSystem.Student_Panel
{
    partial class View_Notice_Form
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
            this.panel1.TabIndex = 12;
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
            this.View_Notice_Button.BackColor = System.Drawing.Color.Gold;
            this.View_Notice_Button.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.View_Notice_Button.Location = new System.Drawing.Point(18, 322);
            this.View_Notice_Button.Name = "View_Notice_Button";
            this.View_Notice_Button.Size = new System.Drawing.Size(293, 66);
            this.View_Notice_Button.TabIndex = 4;
            this.View_Notice_Button.Text = "View Notice";
            this.View_Notice_Button.UseVisualStyleBackColor = false;
            // 
            // Home_Button
            // 
            this.Home_Button.BackColor = System.Drawing.SystemColors.ButtonHighlight;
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
            this.panel2.Controls.Add(this.panel3);
            this.panel2.Location = new System.Drawing.Point(329, 55);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(970, 636);
            this.panel2.TabIndex = 14;
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.RoyalBlue;
            this.panel3.Controls.Add(this.label1);
            this.panel3.Location = new System.Drawing.Point(0, 3);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(967, 49);
            this.panel3.TabIndex = 2;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label1.Location = new System.Drawing.Point(383, 4);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(217, 36);
            this.label1.TabIndex = 1;
            this.label1.Text = "Recent Notices";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // Search_Textbox
            // 
            this.Search_Textbox.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Search_Textbox.Location = new System.Drawing.Point(813, 11);
            this.Search_Textbox.Name = "Search_Textbox";
            this.Search_Textbox.Size = new System.Drawing.Size(359, 34);
            this.Search_Textbox.TabIndex = 13;
            // 
            // Search_Button
            // 
            this.Search_Button.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Search_Button.Location = new System.Drawing.Point(1178, 8);
            this.Search_Button.Name = "Search_Button";
            this.Search_Button.Size = new System.Drawing.Size(106, 41);
            this.Search_Button.TabIndex = 15;
            this.Search_Button.Text = "Search";
            this.Search_Button.UseVisualStyleBackColor = true;
            // 
            // View_Notice_Form
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1298, 690);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.Search_Textbox);
            this.Controls.Add(this.Search_Button);
            this.Name = "View_Notice_Form";
            this.Text = "View_Notice";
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
    }
}