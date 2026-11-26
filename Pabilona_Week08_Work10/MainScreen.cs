using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Pabilona_Week08_Work10
{
    public partial class MainScreen : Form
    {
        public MainScreen()
        {
            InitializeComponent();
        }

        private void newToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmEmployeeForm frmEmployeeForm = new FrmEmployeeForm();
            frmEmployeeForm.MdiParent = this;
            frmEmployeeForm.Show();
        }

        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmSearchEmployee frmSearch = new FrmSearchEmployee();
            frmSearch.MdiParent = this;
            frmSearch.Show();
        }

        private void viewListToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmEmployeeList frmList = new FrmEmployeeList();
            frmList.MdiParent = this;
            frmList.Show();
        }
    }
}
