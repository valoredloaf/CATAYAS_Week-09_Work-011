namespace CATAYAS_Week_08_Work_09
{
    partial class EmployeeForm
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
            groupBox1 = new GroupBox();
            cmboxgender = new ComboBox();
            txtboxaddress = new TextBox();
            dtpickerBirthday = new DateTimePicker();
            txtboxlname = new TextBox();
            txtboxmname = new TextBox();
            txtboxfname = new TextBox();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            btnClear = new Button();
            btnSave = new Button();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(cmboxgender);
            groupBox1.Controls.Add(txtboxaddress);
            groupBox1.Controls.Add(dtpickerBirthday);
            groupBox1.Controls.Add(txtboxlname);
            groupBox1.Controls.Add(txtboxmname);
            groupBox1.Controls.Add(txtboxfname);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(12, 16);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(619, 310);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Personal Details";
            groupBox1.Enter += groupBox1_Enter;
            // 
            // cmboxgender
            // 
            cmboxgender.FormattingEnabled = true;
            cmboxgender.Location = new Point(95, 135);
            cmboxgender.Name = "cmboxgender";
            cmboxgender.Size = new Size(488, 23);
            cmboxgender.TabIndex = 12;
            // 
            // txtboxaddress
            // 
            txtboxaddress.Location = new Point(95, 200);
            txtboxaddress.Multiline = true;
            txtboxaddress.Name = "txtboxaddress";
            txtboxaddress.Size = new Size(488, 90);
            txtboxaddress.TabIndex = 11;
            // 
            // dtpickerBirthday
            // 
            dtpickerBirthday.Location = new Point(95, 166);
            dtpickerBirthday.Name = "dtpickerBirthday";
            dtpickerBirthday.Size = new Size(488, 23);
            dtpickerBirthday.TabIndex = 10;
            // 
            // txtboxlname
            // 
            txtboxlname.Location = new Point(95, 102);
            txtboxlname.Name = "txtboxlname";
            txtboxlname.Size = new Size(488, 23);
            txtboxlname.TabIndex = 8;
            // 
            // txtboxmname
            // 
            txtboxmname.Location = new Point(95, 70);
            txtboxmname.Name = "txtboxmname";
            txtboxmname.Size = new Size(488, 23);
            txtboxmname.TabIndex = 7;
            // 
            // txtboxfname
            // 
            txtboxfname.Location = new Point(95, 38);
            txtboxfname.Name = "txtboxfname";
            txtboxfname.Size = new Size(488, 23);
            txtboxfname.TabIndex = 6;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(13, 200);
            label6.Name = "label6";
            label6.Size = new Size(49, 15);
            label6.TabIndex = 5;
            label6.Text = "Address";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(13, 172);
            label5.Name = "label5";
            label5.Size = new Size(51, 15);
            label5.TabIndex = 4;
            label5.Text = "Birhtday";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(12, 143);
            label4.Name = "label4";
            label4.Size = new Size(45, 15);
            label4.TabIndex = 3;
            label4.Text = "Gender";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(13, 110);
            label3.Name = "label3";
            label3.Size = new Size(61, 15);
            label3.TabIndex = 2;
            label3.Text = "Last name";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 78);
            label2.Name = "label2";
            label2.Size = new Size(77, 15);
            label2.TabIndex = 1;
            label2.Text = "Middle name";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(13, 45);
            label1.Name = "label1";
            label1.RightToLeft = RightToLeft.No;
            label1.Size = new Size(62, 15);
            label1.TabIndex = 0;
            label1.Text = "FIrst name";
            // 
            // btnClear
            // 
            btnClear.Location = new Point(12, 343);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(166, 23);
            btnClear.TabIndex = 1;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(463, 343);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(168, 23);
            btnSave.TabIndex = 2;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // EmployeeForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(643, 380);
            Controls.Add(btnSave);
            Controls.Add(btnClear);
            Controls.Add(groupBox1);
            Name = "EmployeeForm";
            Text = "EmployeeForm";
            Load += EmployeeForm_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private TextBox txtboxlname;
        private TextBox txtboxmname;
        private TextBox txtboxfname;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private TextBox txtboxaddress;
        private DateTimePicker dtpickerBirthday;
        private Button btnClear;
        private Button btnSave;
        private ComboBox cmboxgender;
    }
}