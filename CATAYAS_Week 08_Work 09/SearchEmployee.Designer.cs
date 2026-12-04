namespace CATAYAS_Week_08_Work_09
{
    partial class SearchEmployee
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
            label1 = new Label();
            txtboxIDNumber = new TextBox();
            btnSearchID = new Button();
            grpboxProfile = new GroupBox();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            txtboxFname = new TextBox();
            txtboxMname = new TextBox();
            txtboxLname = new TextBox();
            txtboxGender = new TextBox();
            txtboxBday = new TextBox();
            txtboxAddress = new TextBox();
            grpboxProfile.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(18, 15);
            label1.Name = "label1";
            label1.Size = new Size(95, 15);
            label1.TabIndex = 0;
            label1.Text = "Enter ID Number";
            // 
            // txtboxIDNumber
            // 
            txtboxIDNumber.Location = new Point(22, 35);
            txtboxIDNumber.Name = "txtboxIDNumber";
            txtboxIDNumber.Size = new Size(290, 23);
            txtboxIDNumber.TabIndex = 1;
            // 
            // btnSearchID
            // 
            btnSearchID.Location = new Point(323, 36);
            btnSearchID.Name = "btnSearchID";
            btnSearchID.Size = new Size(129, 23);
            btnSearchID.TabIndex = 2;
            btnSearchID.Text = "Search";
            btnSearchID.UseVisualStyleBackColor = true;
            // 
            // grpboxProfile
            // 
            grpboxProfile.Controls.Add(txtboxAddress);
            grpboxProfile.Controls.Add(txtboxBday);
            grpboxProfile.Controls.Add(txtboxGender);
            grpboxProfile.Controls.Add(txtboxLname);
            grpboxProfile.Controls.Add(txtboxMname);
            grpboxProfile.Controls.Add(txtboxFname);
            grpboxProfile.Controls.Add(label7);
            grpboxProfile.Controls.Add(label6);
            grpboxProfile.Controls.Add(label5);
            grpboxProfile.Controls.Add(label4);
            grpboxProfile.Controls.Add(label3);
            grpboxProfile.Controls.Add(label2);
            grpboxProfile.Location = new Point(22, 64);
            grpboxProfile.Name = "grpboxProfile";
            grpboxProfile.Size = new Size(430, 319);
            grpboxProfile.TabIndex = 3;
            grpboxProfile.TabStop = false;
            grpboxProfile.Text = "Personal Profile";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(6, 36);
            label2.Name = "label2";
            label2.Size = new Size(64, 15);
            label2.TabIndex = 0;
            label2.Text = "First Name";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(7, 72);
            label3.Name = "label3";
            label3.Size = new Size(79, 15);
            label3.TabIndex = 1;
            label3.Text = "Middle Name";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(8, 109);
            label4.Name = "label4";
            label4.Size = new Size(63, 15);
            label4.TabIndex = 2;
            label4.Text = "Last Name";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(8, 145);
            label5.Name = "label5";
            label5.Size = new Size(45, 15);
            label5.TabIndex = 3;
            label5.Text = "Gender";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(9, 180);
            label6.Name = "label6";
            label6.Size = new Size(51, 15);
            label6.TabIndex = 4;
            label6.Text = "Birthday";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(9, 216);
            label7.Name = "label7";
            label7.Size = new Size(49, 15);
            label7.TabIndex = 5;
            label7.Text = "Address";
            // 
            // txtboxFname
            // 
            txtboxFname.Location = new Point(91, 31);
            txtboxFname.Name = "txtboxFname";
            txtboxFname.Size = new Size(318, 23);
            txtboxFname.TabIndex = 6;
            // 
            // txtboxMname
            // 
            txtboxMname.Location = new Point(91, 66);
            txtboxMname.Name = "txtboxMname";
            txtboxMname.Size = new Size(318, 23);
            txtboxMname.TabIndex = 7;
            // 
            // txtboxLname
            // 
            txtboxLname.Location = new Point(91, 102);
            txtboxLname.Name = "txtboxLname";
            txtboxLname.Size = new Size(318, 23);
            txtboxLname.TabIndex = 8;
            // 
            // txtboxGender
            // 
            txtboxGender.Location = new Point(91, 139);
            txtboxGender.Name = "txtboxGender";
            txtboxGender.Size = new Size(318, 23);
            txtboxGender.TabIndex = 9;
            // 
            // txtboxBday
            // 
            txtboxBday.Location = new Point(91, 174);
            txtboxBday.Name = "txtboxBday";
            txtboxBday.Size = new Size(318, 23);
            txtboxBday.TabIndex = 10;
            // 
            // txtboxAddress
            // 
            txtboxAddress.Location = new Point(91, 211);
            txtboxAddress.Multiline = true;
            txtboxAddress.Name = "txtboxAddress";
            txtboxAddress.Size = new Size(318, 92);
            txtboxAddress.TabIndex = 11;
            // 
            // SearchEmployee
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(464, 395);
            Controls.Add(grpboxProfile);
            Controls.Add(btnSearchID);
            Controls.Add(txtboxIDNumber);
            Controls.Add(label1);
            Name = "SearchEmployee";
            Text = "SearchEmployee";
            grpboxProfile.ResumeLayout(false);
            grpboxProfile.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtboxIDNumber;
        private Button btnSearchID;
        private GroupBox grpboxProfile;
        private TextBox txtboxAddress;
        private TextBox txtboxBday;
        private TextBox txtboxGender;
        private TextBox txtboxLname;
        private TextBox txtboxMname;
        private TextBox txtboxFname;
        private Label label7;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
    }
}