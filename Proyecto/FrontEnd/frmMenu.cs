using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Proyecto.FrontEnd
{
    public partial class frmMenu : Form
    {

        private Form loginOriginal;
        public frmMenu()
        {
            InitializeComponent();
        }
        public frmMenu(Form loginForm)
        {
            InitializeComponent();
            this.loginOriginal = loginForm;
        }
        private void btnSalir_Click(object sender, EventArgs e)
        {

            loginOriginal.Show();
            this.Close();
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            frmRegistrar registrarForm = new frmRegistrar(this);
            registrarForm.Show();
            this.Hide();
        }

        private void btnVerUsuarios_Click(object sender, EventArgs e)
        {

            frmUsuarios verUsuariosForm = new frmUsuarios(this);
            verUsuariosForm.Show();
            this.Hide();
        }

        private void frmMenu_Load(object sender, EventArgs e)
        {

        }

        private void frmMenu_FormClosed(object sender, FormClosedEventArgs e)
        {
            this.Dispose();
        }
    }
}