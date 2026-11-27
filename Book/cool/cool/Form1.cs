using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace cool
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cmbItems.Items.AddRange(new object[] { "Кошка", "Собака", "Зайчик", "Олень" });
            cmbItems.SelectedIndex = -1;

            cmbItems.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cmbItems.AutoCompleteSource = AutoCompleteSource.ListItems;
        }

        private void cmbltems_SelectedIndexChanged(object sender, EventArgs e)
        {
            lblInfo.Text = cmbItems.SelectedIndex >= 0
             ? $"Выбрано: {cmbItems.SelectedIndex}, индекс {cmbItems.SelectedIndex}"
             : "Ничего не выбрано";
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string text = txtValue.Text.Trim();
            if (text.Length == 0 || cmbItems.Items.Contains(text)) return;

            cmbItems.Items.Add(text);
            txtValue.Clear();
            lblInfo.Text = $"Добавлено. Всего пунктов: {cmbItems.Items.Count}";
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (cmbItems.SelectedIndex < 0)
            {
                lblInfo.Text = "Выберите пункт для удаления";
                return;
            }

            cmbItems.Items.Remove(cmbItems.SelectedIndex);
            cmbItems.Text = string.Empty;
            lblInfo.Text = $"Удалено. Всего пунктов: {cmbItems.Items.Count}";
        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            int index = cmbItems.FindStringExact (txtValue.Text.Trim());

            if (index >= 0)
            {
                cmbItems.SelectedIndex = index; // вызовет событие из функции 1
            }
            else
            {
                lblInfo.Text = "Пункт не найден";
            }
        }

        private void btnOpen_Click(object sender, EventArgs e)
        {
            cmbItems.Focus();
            cmbItems.DroppedDown = true;
        }
    }
}
