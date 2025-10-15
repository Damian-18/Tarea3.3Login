using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Proyecto.Pojos;
namespace Proyecto.Backend
{
    public class UserService
    {
        private readonly UserRepository _userRepository;

        public UserService(string connectionString)
        {
            _userRepository = new UserRepository(connectionString);
        }

        /// <summary>
        /// Valida las credenciales de un usuario.
        /// </summary>
        /// <returns>True si el login es correcto, False en caso contrario.</returns>
        public bool AuthenticateUser(string username, string password)
        {
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                return false; // Datos de entrada no válidos
            }

            User user = _userRepository.GetUserByUsername(username);
            if (user == null)
            {
                return false; // El usuario no existe
            }

            // Hasheamos la contraseña ingresada y la comparamos con la almacenada
            string hashedPassword = PasswordHasher.HashPassword(password);

            return user.PasswordHash == hashedPassword;
        }

        /// <summary>
        /// Registra un nuevo usuario después de validar los datos.
        /// </summary>
        /// <returns>Un mensaje de éxito o de error.</returns>
        public string RegisterUser(string firstName, string lastName, string email, string username, string password)
        {
            // Validación de datos requeridos
            if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName) ||
                string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                return "Error: Todos los campos son obligatorios.";
            }

            // Validación de longitud
            if (username.Length < 4)
            {
                return "Error: El nombre de usuario debe tener al menos 4 caracteres.";
            }

            // Verificar si el usuario ya existe
            if (_userRepository.GetUserByUsername(username) != null)
            {
                return "Error: El nombre de usuario ya está en uso.";
            }

            // Si todo es correcto, procedemos a crear el usuario
            var newUser = new User
            {
                FirstName = firstName,
                LastName = lastName,
                Email = email,
                Username = username,
                PasswordHash = PasswordHasher.HashPassword(password), // Encriptamos la contraseña
                CreatedDate = DateTime.Now
            };

            _userRepository.AddUser(newUser);

            return "¡Usuario registrado exitosamente!";
        }

        /// <summary>
        /// Obtiene la lista de todos los usuarios para mostrarla en el GRID. 
        /// </summary>
        public List<User> GetRegisteredUsers()
        {
            return _userRepository.GetAllUsers();
        }
    }
}
