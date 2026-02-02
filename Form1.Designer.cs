namespace Picture_Mini_Project
{
    partial class Form1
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
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.RDPen = new System.Windows.Forms.RadioButton();
            this.RDGirl = new System.Windows.Forms.RadioButton();
            this.RDBook = new System.Windows.Forms.RadioButton();
            this.RDBoy = new System.Windows.Forms.RadioButton();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.LBTittle = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.RDPen);
            this.groupBox1.Controls.Add(this.RDGirl);
            this.groupBox1.Controls.Add(this.RDBook);
            this.groupBox1.Controls.Add(this.RDBoy);
            this.groupBox1.Location = new System.Drawing.Point(57, 346);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(661, 48);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            // 
            // RDPen
            // 
            this.RDPen.AutoSize = true;
            this.RDPen.Location = new System.Drawing.Point(495, 14);
            this.RDPen.Name = "RDPen";
            this.RDPen.Size = new System.Drawing.Size(51, 20);
            this.RDPen.TabIndex = 3;
            this.RDPen.TabStop = true;
            this.RDPen.Tag = "Pen";
            this.RDPen.Text = "pen";
            this.RDPen.UseVisualStyleBackColor = true;
            this.RDPen.CheckedChanged += new System.EventHandler(this.RDPen_CheckedChanged);
            // 
            // RDGirl
            // 
            this.RDGirl.AutoSize = true;
            this.RDGirl.Location = new System.Drawing.Point(180, 14);
            this.RDGirl.Name = "RDGirl";
            this.RDGirl.Size = new System.Drawing.Size(48, 20);
            this.RDGirl.TabIndex = 2;
            this.RDGirl.TabStop = true;
            this.RDGirl.Tag = "Girl";
            this.RDGirl.Text = "Girl";
            this.RDGirl.UseVisualStyleBackColor = true;
            this.RDGirl.CheckedChanged += new System.EventHandler(this.RDGirl_CheckedChanged);
            // 
            // RDBook
            // 
            this.RDBook.AutoSize = true;
            this.RDBook.Location = new System.Drawing.Point(332, 14);
            this.RDBook.Name = "RDBook";
            this.RDBook.Size = new System.Drawing.Size(60, 20);
            this.RDBook.TabIndex = 1;
            this.RDBook.TabStop = true;
            this.RDBook.Tag = "Book";
            this.RDBook.Text = "Book";
            this.RDBook.UseVisualStyleBackColor = true;
            this.RDBook.CheckedChanged += new System.EventHandler(this.RDBook_CheckedChanged);
            // 
            // RDBoy
            // 
            this.RDBoy.AutoSize = true;
            this.RDBoy.Location = new System.Drawing.Point(38, 14);
            this.RDBoy.Name = "RDBoy";
            this.RDBoy.Size = new System.Drawing.Size(52, 20);
            this.RDBoy.TabIndex = 0;
            this.RDBoy.TabStop = true;
            this.RDBoy.Tag = "Boy";
            this.RDBoy.Text = "Boy";
            this.RDBoy.UseVisualStyleBackColor = true;
            this.RDBoy.CheckedChanged += new System.EventHandler(this.RDBoy_CheckedChanged);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::Picture_Mini_Project.Properties.Resources.Book;
            this.pictureBox1.Location = new System.Drawing.Point(162, 67);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(410, 235);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 1;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // LBTittle
            // 
            this.LBTittle.AutoSize = true;
            this.LBTittle.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LBTittle.Location = new System.Drawing.Point(316, 9);
            this.LBTittle.Name = "LBTittle";
            this.LBTittle.Size = new System.Drawing.Size(63, 32);
            this.LBTittle.TabIndex = 2;
            this.LBTittle.Text = "Boy";
            this.LBTittle.Click += new System.EventHandler(this.LBTittle_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.LBTittle);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.groupBox1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.RadioButton RDPen;
        private System.Windows.Forms.RadioButton RDGirl;
        private System.Windows.Forms.RadioButton RDBook;
        private System.Windows.Forms.RadioButton RDBoy;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label LBTittle;
    }
}

