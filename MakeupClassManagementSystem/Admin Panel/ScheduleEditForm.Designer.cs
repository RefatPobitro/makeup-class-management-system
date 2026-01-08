namespace MakeupClassManagementSystem.Admin_Panel
{
    partial class ScheduleEditForm
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }
        private void InitializeComponent()
        {
            this.labelTeacher = new System.Windows.Forms.Label();
            this.labelCourse = new System.Windows.Forms.Label();
            this.labelType = new System.Windows.Forms.Label();
            this.labelDate = new System.Windows.Forms.Label();
            this.labelStart = new System.Windows.Forms.Label();
            this.labelEnd = new System.Windows.Forms.Label();
            this.labelRoom = new System.Windows.Forms.Label();
            this.labelNotes = new System.Windows.Forms.Label();
            this.comboTeacher = new System.Windows.Forms.ComboBox();
            this.comboCourse = new System.Windows.Forms.ComboBox();
            this.comboType = new System.Windows.Forms.ComboBox();
            this.datePicker = new System.Windows.Forms.DateTimePicker();
            this.startTimePicker = new System.Windows.Forms.DateTimePicker();
            this.endTimePicker = new System.Windows.Forms.DateTimePicker();
            this.txtRoom = new System.Windows.Forms.TextBox();
            this.txtNotes = new System.Windows.Forms.TextBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // labelTeacher
            this.labelTeacher.Text = "Teacher:";
            this.labelTeacher.Location = new System.Drawing.Point(30, 15);
            this.labelTeacher.Size = new System.Drawing.Size(80, 20);
            // comboTeacher
            this.comboTeacher.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboTeacher.Location = new System.Drawing.Point(110, 12);
            this.comboTeacher.Name = "comboTeacher";
            this.comboTeacher.Size = new System.Drawing.Size(180, 24);
            // labelCourse
            this.labelCourse.Text = "Course:";
            this.labelCourse.Location = new System.Drawing.Point(320, 15);
            this.labelCourse.Size = new System.Drawing.Size(80, 20);
            // comboCourse
            this.comboCourse.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboCourse.Location = new System.Drawing.Point(400, 12);
            this.comboCourse.Name = "comboCourse";
            this.comboCourse.Size = new System.Drawing.Size(180, 24);
            // labelType
            this.labelType.Text = "Type:";
            this.labelType.Location = new System.Drawing.Point(30, 55);
            this.labelType.Size = new System.Drawing.Size(80, 20);
            // comboType
            this.comboType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboType.Location = new System.Drawing.Point(110, 52);
            this.comboType.Name = "comboType";
            this.comboType.Size = new System.Drawing.Size(120, 24);
            // labelDate
            this.labelDate.Text = "Date:";
            this.labelDate.Location = new System.Drawing.Point(250, 55);
            this.labelDate.Size = new System.Drawing.Size(80, 20);
            // datePicker
            this.datePicker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.datePicker.Location = new System.Drawing.Point(320, 52);
            this.datePicker.Name = "datePicker";
            this.datePicker.Size = new System.Drawing.Size(120, 22);
            // labelStart
            this.labelStart.Text = "Start Time:";
            this.labelStart.Location = new System.Drawing.Point(30, 95);
            this.labelStart.Size = new System.Drawing.Size(80, 20);
            // startTimePicker
            this.startTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.Time;
            this.startTimePicker.ShowUpDown = true;
            this.startTimePicker.Location = new System.Drawing.Point(110, 92);
            this.startTimePicker.Name = "startTimePicker";
            this.startTimePicker.Size = new System.Drawing.Size(100, 22);
            // labelEnd
            this.labelEnd.Text = "End Time:";
            this.labelEnd.Location = new System.Drawing.Point(250, 95);
            this.labelEnd.Size = new System.Drawing.Size(80, 20);
            // endTimePicker
            this.endTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.Time;
            this.endTimePicker.ShowUpDown = true;
            this.endTimePicker.Location = new System.Drawing.Point(320, 92);
            this.endTimePicker.Name = "endTimePicker";
            this.endTimePicker.Size = new System.Drawing.Size(100, 22);
            // labelRoom
            this.labelRoom.Text = "Room:";
            this.labelRoom.Location = new System.Drawing.Point(30, 135);
            this.labelRoom.Size = new System.Drawing.Size(80, 20);
            // txtRoom
            this.txtRoom.Location = new System.Drawing.Point(110, 132);
            this.txtRoom.Name = "txtRoom";
            this.txtRoom.Size = new System.Drawing.Size(120, 22);
            // labelNotes
            this.labelNotes.Text = "Notes:";
            this.labelNotes.Location = new System.Drawing.Point(250, 135);
            this.labelNotes.Size = new System.Drawing.Size(80, 20);
            // txtNotes
            this.txtNotes.Location = new System.Drawing.Point(320, 132);
            this.txtNotes.Name = "txtNotes";
            this.txtNotes.Size = new System.Drawing.Size(260, 22);
            // btnSave
            this.btnSave.Location = new System.Drawing.Point(220, 180);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(120, 35);
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // ScheduleEditForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(620, 240);
            this.Controls.Add(this.labelTeacher);
            this.Controls.Add(this.comboTeacher);
            this.Controls.Add(this.labelCourse);
            this.Controls.Add(this.comboCourse);
            this.Controls.Add(this.labelType);
            this.Controls.Add(this.comboType);
            this.Controls.Add(this.labelDate);
            this.Controls.Add(this.datePicker);
            this.Controls.Add(this.labelStart);
            this.Controls.Add(this.startTimePicker);
            this.Controls.Add(this.labelEnd);
            this.Controls.Add(this.endTimePicker);
            this.Controls.Add(this.labelRoom);
            this.Controls.Add(this.txtRoom);
            this.Controls.Add(this.labelNotes);
            this.Controls.Add(this.txtNotes);
            this.Controls.Add(this.btnSave);
            this.Name = "ScheduleEditForm";
            this.Text = "Schedule Add/Edit";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
        private System.Windows.Forms.Label labelTeacher;
        private System.Windows.Forms.Label labelCourse;
        private System.Windows.Forms.Label labelType;
        private System.Windows.Forms.Label labelDate;
        private System.Windows.Forms.Label labelStart;
        private System.Windows.Forms.Label labelEnd;
        private System.Windows.Forms.Label labelRoom;
        private System.Windows.Forms.Label labelNotes;
        private System.Windows.Forms.ComboBox comboTeacher;
        private System.Windows.Forms.ComboBox comboCourse;
        private System.Windows.Forms.ComboBox comboType;
        private System.Windows.Forms.DateTimePicker datePicker;
        private System.Windows.Forms.DateTimePicker startTimePicker;
        private System.Windows.Forms.DateTimePicker endTimePicker;
        private System.Windows.Forms.TextBox txtRoom;
        private System.Windows.Forms.TextBox txtNotes;
        private System.Windows.Forms.Button btnSave;
    }
} 