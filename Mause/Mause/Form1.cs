using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Mause
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Person person = new Person ();

            person.Name = txtName.Text; //Установка имени
            person.Age = int.Parse(txtAge.Text); //установка возраста

            //Отображение информации
            lblInfo.Text = $"Name: {person.Name}, Age: {person.Age}";

        }
    }
}
