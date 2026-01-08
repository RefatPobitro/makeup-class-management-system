namespace MakeupClassManagementSystem.Admin_Panel
{
    partial class Admin_Dashboard_Form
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
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.panel1 = new System.Windows.Forms.Panel();
            this.Logout_Button = new System.Windows.Forms.Button();
            this.View_Notice_Button = new System.Windows.Forms.Button();
            this.Home_Button = new System.Windows.Forms.Button();
            this.Mycourses_Button = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.CancleSchedule_button = new System.Windows.Forms.Button();
            this.Update_button = new System.Windows.Forms.Button();
            this.Add_button = new System.Windows.Forms.Button();
            this.Delete_button = new System.Windows.Forms.Button();
            this.dataGridView2 = new System.Windows.Forms.DataGridView();
            this.panel4 = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.Search_Textbox = new System.Windows.Forms.TextBox();
            this.Search_Button = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).BeginInit();
            this.panel4.SuspendLayout();
            this.panel3.SuspendLayout();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.BackgroundColor = System.Drawing.Color.Honeydew;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(0, 53);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(1500, 350);
            this.dataGridView1.TabIndex = 4;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.DarkCyan;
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
            this.View_Notice_Button.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.View_Notice_Button.Location = new System.Drawing.Point(18, 322);
            this.View_Notice_Button.Name = "View_Notice_Button";
            this.View_Notice_Button.Size = new System.Drawing.Size(293, 66);
            this.View_Notice_Button.TabIndex = 4;
            this.View_Notice_Button.Text = "User List";
            this.View_Notice_Button.UseVisualStyleBackColor = true;
            this.View_Notice_Button.Click += new System.EventHandler(this.View_Notice_Button_Click);
            // 
            // Home_Button
            // 
            this.Home_Button.BackColor = System.Drawing.Color.DarkOrange;
            this.Home_Button.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Home_Button.Location = new System.Drawing.Point(18, 125);
            this.Home_Button.Name = "Home_Button";
            this.Home_Button.Size = new System.Drawing.Size(293, 66);
            this.Home_Button.TabIndex = 2;
            this.Home_Button.Text = "Home";
            this.Home_Button.UseVisualStyleBackColor = false;
            // 
            // Mycourses_Button
            // 
            this.Mycourses_Button.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Mycourses_Button.Location = new System.Drawing.Point(18, 223);
            this.Mycourses_Button.Name = "Mycourses_Button";
            this.Mycourses_Button.Size = new System.Drawing.Size(293, 66);
            this.Mycourses_Button.TabIndex = 1;
            this.Mycourses_Button.Text = "New Registered";
            this.Mycourses_Button.UseVisualStyleBackColor = true;
            this.Mycourses_Button.Click += new System.EventHandler(this.Mycourses_Button_Click);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.SystemColors.InactiveBorder;
            this.panel2.Controls.Add(this.CancleSchedule_button);
            this.panel2.Controls.Add(this.Update_button);
            this.panel2.Controls.Add(this.Add_button);
            this.panel2.Controls.Add(this.Delete_button);
            this.panel2.Controls.Add(this.dataGridView2);
            this.panel2.Controls.Add(this.panel4);
            this.panel2.Controls.Add(this.dataGridView1);
            this.panel2.Controls.Add(this.panel3);
            this.panel2.Location = new System.Drawing.Point(329, 55);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1550, 950);
            this.panel2.TabIndex = 14;
            // 
            // CancleSchedule_button
            // 
            this.CancleSchedule_button.BackColor = System.Drawing.Color.Crimson;
            this.CancleSchedule_button.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CancleSchedule_button.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.CancleSchedule_button.Location = new System.Drawing.Point(700, 567);
            this.CancleSchedule_button.Name = "CancleSchedule_button";
            this.CancleSchedule_button.Size = new System.Drawing.Size(255, 40);
            this.CancleSchedule_button.TabIndex = 10;
            this.CancleSchedule_button.Text = "Cancel Schedule";
            this.CancleSchedule_button.UseVisualStyleBackColor = false;
            // 
            // Update_button
            // 
            this.Update_button.BackColor = System.Drawing.Color.RoyalBlue;
            this.Update_button.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Update_button.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.Update_button.Location = new System.Drawing.Point(721, 254);
            this.Update_button.Name = "Update_button";
            this.Update_button.Size = new System.Drawing.Size(114, 40);
            this.Update_button.TabIndex = 9;
            this.Update_button.Text = "Update";
            this.Update_button.UseVisualStyleBackColor = false;
            // 
            // Add_button
            // 
            this.Add_button.BackColor = System.Drawing.Color.Green;
            this.Add_button.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Add_button.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.Add_button.Location = new System.Drawing.Point(599, 254);
            this.Add_button.Name = "Add_button";
            this.Add_button.Size = new System.Drawing.Size(114, 40);
            this.Add_button.TabIndex = 8;
            this.Add_button.Text = "Add";
            this.Add_button.UseVisualStyleBackColor = false;
            // 
            // Delete_button
            // 
            this.Delete_button.BackColor = System.Drawing.Color.Crimson;
            this.Delete_button.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Delete_button.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.Delete_button.Location = new System.Drawing.Point(841, 254);
            this.Delete_button.Name = "Delete_button";
            this.Delete_button.Size = new System.Drawing.Size(114, 40);
            this.Delete_button.TabIndex = 7;
            this.Delete_button.Text = "Delete";
            this.Delete_button.UseVisualStyleBackColor = false;
            // 
            // dataGridView2
            // 
            this.dataGridView2.BackgroundColor = System.Drawing.Color.Honeydew;
            this.dataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView2.Location = new System.Drawing.Point(2, 368);
            this.dataGridView2.Name = "dataGridView2";
            this.dataGridView2.RowHeadersWidth = 51;
            this.dataGridView2.RowTemplate.Height = 24;
            this.dataGridView2.Size = new System.Drawing.Size(1500, 350);
            this.dataGridView2.TabIndex = 6;
            // 
            // panel4
            // 
            this.panel4.BackColor = System.Drawing.Color.Crimson;
            this.panel4.Controls.Add(this.label2);
            this.panel4.Location = new System.Drawing.Point(2, 318);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(1500, 50);
            this.panel4.TabIndex = 5;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label2.Location = new System.Drawing.Point(234, 7);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(477, 36);
            this.label2.TabIndex = 1;
            this.label2.Text = "Booked Schedule and Class Room";
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.RoyalBlue;
            this.panel3.Controls.Add(this.label1);
            this.panel3.Location = new System.Drawing.Point(0, 3);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(1500, 50);
            this.panel3.TabIndex = 2;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label1.Location = new System.Drawing.Point(240, 5);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(497, 36);
            this.label1.TabIndex = 1;
            this.label1.Text = "Available Schedule and Class Room";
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
            // Admin_Dashboard_Form
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1600, 1000);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.Search_Textbox);
            this.Controls.Add(this.Search_Button);
            this.Name = "Admin_Dashboard_Form";
            this.Text = "Admin Dashboard";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).EndInit();
            this.panel4.ResumeLayout(false);
            this.panel4.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button Logout_Button;
        private System.Windows.Forms.Button View_Notice_Button;
        private System.Windows.Forms.Button Home_Button;
        private System.Windows.Forms.Button Mycourses_Button;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.DataGridView dataGridView2;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox Search_Textbox;
        private System.Windows.Forms.Button Search_Button;
        private System.Windows.Forms.Button Delete_button;
        private System.Windows.Forms.Button CancleSchedule_button;
        private System.Windows.Forms.Button Update_button;
        private System.Windows.Forms.Button Add_button;
    }
}