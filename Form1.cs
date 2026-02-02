using Picture_Mini_Project.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Picture_Mini_Project
{
    public partial class Form1 : Form
    {
        void UpdateImage() {
            if (RDBoy.Checked) {
                pictureBox1.Image = Resources.Boy;
                return;
            }
            if (RDGirl.Checked) { 
                pictureBox1.Image = Resources.Girl;
                return;
            }
            if (RDBook.Checked) { 
                pictureBox1.Image = Resources.Book;
                return;
            }
            if (RDPen.Checked) { 
                pictureBox1.Image = Resources.Pen;
                return;
            }

        }

        public Form1()
        {
            InitializeComponent();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void RDBoy_CheckedChanged(object sender, EventArgs e)
        {
            UpdateImage();
            LBTittle.Text = ((RadioButton)sender).Tag.ToString();

        }

        private void RDGirl_CheckedChanged(object sender, EventArgs e)
        {
            UpdateImage();

            LBTittle.Text = ((RadioButton)sender).Tag.ToString();

        }

        private void RDBook_CheckedChanged(object sender, EventArgs e)
        {
            UpdateImage();

            LBTittle.Text = ((RadioButton)sender).Tag.ToString();

        }

        private void RDPen_CheckedChanged(object sender, EventArgs e)
        {
            UpdateImage();

            
            LBTittle.Text = ((RadioButton)sender).Tag.ToString();

        }

        private void LBTittle_Click(object sender, EventArgs e)
        {

        }
    }
}
