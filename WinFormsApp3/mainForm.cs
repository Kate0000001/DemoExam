using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WinFormsApp3;

namespace bootsShop
{
    public partial class mainForm : Form
    {
        private readonly Service service;
        public mainForm(Service service)
        {

            InitializeComponent();
            var data = new Data();
            var work = new sqlWork(data);
            this.service = service;
        }

        private void mainForm_Load(object sender, EventArgs e)
        {
            userInfo.Text = service.getSFS();
        }
    }
}
