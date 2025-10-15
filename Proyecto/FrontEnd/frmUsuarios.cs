using Proyecto.Backend;
using System;
using System.Collections.Generic;
using System.Windows.Forms;
using Proyecto.Pojos;

namespace Proyecto.FrontEnd
{
    public partial class frmUsuarios : Form
    {
        private Form menuPrincipal;
        public frmUsuarios(Form menu)
        {
            InitializeComponent();
            this.menuPrincipal = menu;
        }

        private void frmUsuarios_Load(object sender, EventArgs e)
        {
            CargarUsuarios();
        }

        public void CargarUsuarios()
        {
            try
            {
                string connectionString = "Server=localhost;Database=secure_login_db;Uid=root;Pwd=cro24/siempre;";
                var userService = new Proyecto.Backend.UserService(connectionString);
                // Obtiene la lista de usuarios desde el backend
                List<User> usuarios = userService.GetRegisteredUsers();
                // Asigna la lista de usuarios como fuente de datos del DataGridView
                dgvUsuarios.DataSource = usuarios;

                dgvUsuarios.Columns["Id"].Visible = false;
                dgvUsuarios.Columns["PasswordHash"].Visible = false;

                dgvUsuarios.Columns["Username"].HeaderText = "Usuario";
                dgvUsuarios.Columns["FirstName"].HeaderText = "Nombre";
                dgvUsuarios.Columns["LastName"].HeaderText = "Apellido";
                dgvUsuarios.Columns["Email"].HeaderText = "Correo";
                dgvUsuarios.Columns["CreatedDate"].HeaderText = "Fecha de Creación";

                dgvUsuarios.Columns["Username"].DisplayIndex = 0;
                dgvUsuarios.Columns["FirstName"].DisplayIndex = 1;
                dgvUsuarios.Columns["LastName"].DisplayIndex = 2;
                dgvUsuarios.Columns["Email"].DisplayIndex = 3;
                dgvUsuarios.Columns["CreatedDate"].DisplayIndex = 4;

                // Ajustar el tamaño de las columnas para que ocupen todo el espacio
                dgvUsuarios.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar los usuarios: " + ex.Message, "Error Crítico", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        

        private void frmUsuarios_FormClosed_1(object sender, FormClosedEventArgs e)
        {
            menuPrincipal.Show();
        }
    }
}