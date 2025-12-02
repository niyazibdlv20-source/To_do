namespace To_Do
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            contextMenuStrip1 = new ContextMenuStrip(components);
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            dateTimePicker1 = new DateTimePicker();
            panel1 = new Panel();
            info = new PictureBox();
            label1 = new Label();
            pictureBox1 = new PictureBox();
            add = new Button();
            dataGridView1 = new DataGridView();
            task = new DataGridViewTextBoxColumn();
            description = new DataGridViewTextBoxColumn();
            date = new DataGridViewTextBoxColumn();
            status = new DataGridViewCheckBoxColumn();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)info).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.ImageScalingSize = new Size(20, 20);
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(61, 4);
            // 
            // textBox1
            // 
            textBox1.Font = new Font("Segoe UI", 10.8F);
            textBox1.Location = new Point(15, 143);
            textBox1.Name = "textBox1";
            textBox1.PlaceholderText = "Görüləcək işin başlığı";
            textBox1.Size = new Size(291, 31);
            textBox1.TabIndex = 1;
            // 
            // textBox2
            // 
            textBox2.Font = new Font("Segoe UI", 10.8F);
            textBox2.Location = new Point(15, 206);
            textBox2.Name = "textBox2";
            textBox2.PlaceholderText = "Görüləcək işin təsviri";
            textBox2.Size = new Size(291, 31);
            textBox2.TabIndex = 2;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Font = new Font("Segoe UI", 10.8F);
            dateTimePicker1.Location = new Point(15, 269);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(291, 31);
            dateTimePicker1.TabIndex = 3;
            // 
            // panel1
            // 
            panel1.BackColor = Color.Blue;
            panel1.Controls.Add(info);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(pictureBox1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(858, 125);
            panel1.TabIndex = 4;
            // 
            // info
            // 
            info.Image = (Image)resources.GetObject("info.Image");
            info.Location = new Point(796, 12);
            info.Name = "info";
            info.Size = new Size(50, 50);
            info.SizeMode = PictureBoxSizeMode.Zoom;
            info.TabIndex = 12;
            info.TabStop = false;
            info.Click += info_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Showcard Gothic", 24F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(352, 37);
            label1.Name = "label1";
            label1.Size = new Size(154, 50);
            label1.TabIndex = 11;
            label1.Text = "TO  DO";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(258, 31);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(125, 62);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 10;
            pictureBox1.TabStop = false;
            // 
            // add
            // 
            add.BackColor = Color.Blue;
            add.Cursor = Cursors.Hand;
            add.FlatStyle = FlatStyle.Popup;
            add.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            add.ForeColor = Color.White;
            add.Location = new Point(186, 330);
            add.Name = "add";
            add.Size = new Size(117, 48);
            add.TabIndex = 5;
            add.Text = "Əlavə et";
            add.UseVisualStyleBackColor = false;
            add.Click += add_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.AllowUserToResizeColumns = false;
            dataGridView1.AllowUserToResizeRows = false;
            dataGridView1.BackgroundColor = Color.White;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { task, description, date, status });
            dataGridView1.Location = new Point(321, 125);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 30;
            dataGridView1.Size = new Size(537, 268);
            dataGridView1.TabIndex = 6;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // task
            // 
            task.HeaderText = "Başlıq";
            task.MinimumWidth = 6;
            task.Name = "task";
            task.Width = 110;
            // 
            // description
            // 
            description.HeaderText = "Təsvir";
            description.MinimumWidth = 6;
            description.Name = "description";
            description.Width = 195;
            // 
            // date
            // 
            date.HeaderText = "Tarix";
            date.MinimumWidth = 6;
            date.Name = "date";
            date.Width = 110;
            // 
            // status
            // 
            status.HeaderText = "Vəziyyət";
            status.MinimumWidth = 6;
            status.Name = "status";
            status.Resizable = DataGridViewTriState.True;
            status.SortMode = DataGridViewColumnSortMode.Automatic;
            status.Width = 90;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(0, 192, 0);
            ClientSize = new Size(858, 393);
            Controls.Add(dataGridView1);
            Controls.Add(add);
            Controls.Add(panel1);
            Controls.Add(dateTimePicker1);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "To Do";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)info).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ContextMenuStrip contextMenuStrip1;
        private TextBox textBox1;
        private TextBox textBox2;
        private DateTimePicker dateTimePicker1;
        private Panel panel1;
        private Button add;
        private DataGridView dataGridView1;
        private Label label1;
        private PictureBox pictureBox1;
        private PictureBox info;
        private DataGridViewTextBoxColumn task;
        private DataGridViewTextBoxColumn description;
        private DataGridViewTextBoxColumn date;
        private DataGridViewCheckBoxColumn status;
    }
}
