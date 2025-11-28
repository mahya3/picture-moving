using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApplication9
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            switch(e.KeyCode)
            {
                case Keys.Left:
                    pictureBox1.Left-=5;
                    break;
                case Keys.Right:
                    pictureBox1.Left+=5;
                    break;
                case Keys.Up:
                    pictureBox1.Top-=5;
                    break;
                case Keys.Down:
                    pictureBox1.Top += 5;
                    break;
            }

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
