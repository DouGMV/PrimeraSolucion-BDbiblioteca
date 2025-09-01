using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BLL;

namespace Win_UI
{
    public partial class FormAutor : Form
    {
        ClassAutor LogicaAutor;
        public FormAutor()
        {
            InitializeComponent();
            LogicaAutor = new ClassAutor();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = LogicaAutor.ListadoAutores();
            dataGridView1.Refresh();
        }
    }
}
