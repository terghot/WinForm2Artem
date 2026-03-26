namespace WinForm2Artem
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            textBox3 = new TextBox();
            dataGridView1 = new DataGridView();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            btnLoad = new Button();
            btnAdd = new Button();
            label5 = new Label();
            textBox4 = new TextBox();
            btnDelete = new Button();
            radiobtnDB = new RadioButton();
            groupBox1 = new GroupBox();
            radioBtnFile = new RadioButton();
            pictureBox1 = new PictureBox();
            button1 = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // textBox1
            // 
            textBox1.Location = new Point(147, 472);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(175, 35);
            textBox1.TabIndex = 1;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(147, 550);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(175, 35);
            textBox2.TabIndex = 2;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(147, 634);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(175, 35);
            textBox3.TabIndex = 3;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(681, 30);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 72;
            dataGridView1.Size = new Size(722, 507);
            dataGridView1.TabIndex = 4;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10F);
            label1.Location = new Point(13, 472);
            label1.Name = "label1";
            label1.Size = new Size(78, 32);
            label1.TabIndex = 5;
            label1.Text = "Name";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 11F);
            label2.Location = new Point(13, 550);
            label2.Name = "label2";
            label2.Size = new Size(61, 36);
            label2.TabIndex = 6;
            label2.Text = "Age";
            label2.Click += label2_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 11F);
            label3.Location = new Point(7, 634);
            label3.Name = "label3";
            label3.Size = new Size(84, 36);
            label3.TabIndex = 7;
            label3.Text = "Photo";
            // 
            // btnLoad
            // 
            btnLoad.Location = new Point(7, 684);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(131, 40);
            btnLoad.TabIndex = 8;
            btnLoad.Text = "Загрузить";
            btnLoad.UseVisualStyleBackColor = true;
            btnLoad.Click += btnLoad_Click;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(7, 752);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(131, 40);
            btnAdd.TabIndex = 9;
            btnAdd.Text = "Добавить";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9F);
            label5.Location = new Point(139, 825);
            label5.Name = "label5";
            label5.Size = new Size(45, 30);
            label5.TabIndex = 10;
            label5.Text = "----";
            label5.Click += label5_Click;
            // 
            // textBox4
            // 
            textBox4.Location = new Point(223, 825);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(175, 35);
            textBox4.TabIndex = 11;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(7, 825);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(131, 40);
            btnDelete.TabIndex = 12;
            btnDelete.Text = "Удалить(Id)";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // radiobtnDB
            // 
            radiobtnDB.AutoSize = true;
            radiobtnDB.Checked = true;
            radiobtnDB.Location = new Point(6, 47);
            radiobtnDB.Name = "radiobtnDB";
            radiobtnDB.Size = new Size(162, 34);
            radiobtnDB.TabIndex = 13;
            radiobtnDB.TabStop = true;
            radiobtnDB.Text = "DBRepository";
            radiobtnDB.UseVisualStyleBackColor = true;
            radiobtnDB.CheckedChanged += radiobtnDB_CheckedChanged;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(radioBtnFile);
            groupBox1.Controls.Add(radiobtnDB);
            groupBox1.Location = new Point(365, 472);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(247, 182);
            groupBox1.TabIndex = 14;
            groupBox1.TabStop = false;
            // 
            // radioBtnFile
            // 
            radioBtnFile.AutoSize = true;
            radioBtnFile.Location = new Point(6, 87);
            radioBtnFile.Name = "radioBtnFile";
            radioBtnFile.Size = new Size(166, 34);
            radioBtnFile.TabIndex = 14;
            radioBtnFile.Text = "FileRepository";
            radioBtnFile.UseVisualStyleBackColor = true;
            radioBtnFile.CheckedChanged += radioBtnFile_CheckedChanged;
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(7, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(544, 326);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 15;
            pictureBox1.TabStop = false;
            // 
            // button1
            // 
            button1.Location = new Point(7, 344);
            button1.Name = "button1";
            button1.Size = new Size(234, 58);
            button1.TabIndex = 16;
            button1.Text = "загрузить фото";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(12F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1446, 976);
            Controls.Add(button1);
            Controls.Add(pictureBox1);
            Controls.Add(groupBox1);
            Controls.Add(btnDelete);
            Controls.Add(textBox4);
            Controls.Add(label5);
            Controls.Add(btnAdd);
            Controls.Add(btnLoad);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(dataGridView1);
            Controls.Add(textBox3);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private TextBox textBox1;
        private TextBox textBox2;
        private TextBox textBox3;
        private DataGridView dataGridView1;
        private Label label1;
        private Label label2;
        private Label label3;
        private Button btnLoad;
        private Button btnAdd;
        private Label label5;
        private TextBox textBox4;
        private Button btnDelete;
        private RadioButton radiobtnDB;
        private GroupBox groupBox1;
        private RadioButton radioBtnFile;
        private PictureBox pictureBox1;
        private Button button1;
    }
}
