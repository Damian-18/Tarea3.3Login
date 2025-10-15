using Proyecto.FrontEnd;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Proyecto
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
            this.AcceptButton = btnIniciar;
        }

        private void btnIniciar_Click(object sender, EventArgs e)
        {
            errorUsuario.Clear();
            errorContraseña.Clear();

            bool datosValidos = true; 

            if (string.IsNullOrWhiteSpace(txtUsuario.Text))
            {
                errorUsuario.SetError(txtUsuario, "El nombre de usuario es obligatorio.");
                datosValidos = false; // Marcamos que la validación falló.
            }

            if (string.IsNullOrWhiteSpace(txtContra.Text))
            {
                errorContraseña.SetError(txtContra, "La contraseña es obligatoria.");
                datosValidos = false; // Marcamos que la validación falló.
            }

            // Si algún campo estuvo vacío, detenemos la ejecución aquí.
            if (!datosValidos)
            {
                return;
            }

            // Autenticar con el Backend 
            try
            {
                string connectionString = "Server=localhost;Database=secure_login_db;Uid=root;Pwd=cro24/siempre;";


                var userService = new Proyecto.Backend.UserService(connectionString);

                // Llamamos al método que valida en la base de datos.
                bool loginExitoso = userService.AuthenticateUser(txtUsuario.Text, txtContra.Text);

                if (loginExitoso)
                {
                    
                    MessageBox.Show("¡Bienvenido!", "Inicio de Sesión Exitoso", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    frmMenu menuForm = new frmMenu(this); 
                    menuForm.Show();                  
                    this.Hide();                      
                }
                else
                {
                    // Si el usuario o la contraseña no coinciden con la base de datos.
                    MessageBox.Show("Usuario o contraseña incorrectos.", "Error de Autenticación", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                // Capturamos cualquier otro error
                MessageBox.Show("Ocurrió un error al intentar iniciar sesión: " + ex.Message, "Error Crítico", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }
        }

        private void Login_Load(object sender, EventArgs e)
        {

        }

        private void btnIniciar_KeyPress(object sender, KeyPressEventArgs e)
        {

        }

        private void Login_FormClosed(object sender, FormClosedEventArgs e)
        {
            this.Dispose();
        }
    }
}
