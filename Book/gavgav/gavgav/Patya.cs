using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace gavgav
{
    public partial class Patya : Form
    {
        public Patya()
        {
            InitializeComponent();
        }

        private void формыToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void кошкиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form1 gavno = new Form1();
            gavno.Show();
        }

        private void собакиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form2 gavno = new Form2();
            gavno.Show();
        }

        private void птицыToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form3 gavno = new Form3();
            gavno.Show();
        }

        private void закрытьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
