using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace NotePad
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void çIKToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void aÇToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog opd= new OpenFileDialog();   
            if(opd.ShowDialog()== DialogResult.OK){
                string dyolu = opd.FileName;
                StreamReader oku = new StreamReader(@dyolu);
                string satır;
                while ((satır = oku.ReadLine()) != null)
                {
                    richTextBox1.Text=richTextBox1.Text + "\n"+satır;
                }
                oku.Close();
            }

            

        }

        private void kAYDETToolStripMenuItem_Click(object sender, EventArgs e)
        {
           SaveFileDialog sfd = new SaveFileDialog();
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                string dyolu= sfd.FileName;
                StreamWriter yaz = new StreamWriter(@dyolu);
            yaz.Write(richTextBox1.Text);
                yaz.Close();
            }

        }

        private void fONTRENGİToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ColorDialog cd = new ColorDialog();
            if (cd.ShowDialog() == DialogResult.OK)
            {
                richTextBox1.ForeColor = cd.Color;  
            }
        }

        private void fONTToolStripMenuItem_Click(object sender, EventArgs e)
        {

            FontDialog fd = new FontDialog();
            if (fd.ShowDialog() == DialogResult.OK)
            {
                richTextBox1.Font = fd.Font;
            }
        }

        private void aRKAPLANRENGİToolStripMenuItem_Click(object sender, EventArgs e)
        {

            ColorDialog cd = new ColorDialog();
            if (cd.ShowDialog() == DialogResult.OK)
            {
                richTextBox1.BackColor = cd.Color;
            }
        }
    }
}
