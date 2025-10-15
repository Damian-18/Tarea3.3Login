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
    public partial class frmRegistrar : Form
    {
        private Form menuPrincipal;

        public frmRegistrar(Form menu)
        {
            InitializeComponent();
            this.menuPrincipal = menu;
            this.AcceptButton = btnRegistrar;
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            //Limpiar errores 
            errNombre.Clear();
            errApellido.Clear();
            errCorreo.Clear();
            errUsuario.Clear();
            errContraseña.Clear();


            bool datosValidos = true;

            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                errNombre.SetError(txtNombre, "El nombre es obligatorio.");
                datosValidos = false;
            }
            if (string.IsNullOrWhiteSpace(txtApellido.Text))
            {
                errApellido.SetError(txtApellido, "El apellido es obligatorio.");
                datosValidos = false;
            }
            if (string.IsNullOrWhiteSpace(txtCorreo.Text))
            {
                errCorreo.SetError(txtCorreo, "El correo electrónico es obligatorio.");
                datosValidos = false;
            }
            if (string.IsNullOrWhiteSpace(txtUsuario.Text))
            {
                errUsuario.SetError(txtUsuario, "El nombre de usuario es obligatorio.");
                datosValidos = false;
            }
            if (string.IsNullOrWhiteSpace(txtContraseña.Text))
            {
                errContraseña.SetError(txtContraseña, "La contraseña es obligatoria.");
                datosValidos = false;
            }

            if (!datosValidos)
            {
                return;
            }

            try
            {
                string connectionString = "Server=localhost;Database=secure_login_db;Uid=root;Pwd=cro24/siempre;";
                var userService = new Proyecto.Backend.UserService(connectionString);

                string resultado = userService.RegisterUser(
                    txtNombre.Text,
                    txtApellido.Text,
                    txtCorreo.Text,
                    txtUsuario.Text,
                    txtContraseña.Text
                );

                if (resultado.StartsWith("¡Usuario registrado exitosamente!"))
                {
                    MessageBox.Show(resultado, "Registro Exitoso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
                else
                {
                    MessageBox.Show(resultado, "Error en el Registro", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ocurrió un error inesperado al registrar el usuario: " + ex.Message, "Error Crítico", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }
        }
        

        private void frmRegistrar_Load(object sender, EventArgs e)
        {

        }

        private void frmRegistrar_FormClosed_1(object sender, FormClosedEventArgs e)
        {
            menuPrincipal.Show();
        }

        private void txtNombre_TextChanged(object sender, EventArgs e)
        {

        }
    }
}