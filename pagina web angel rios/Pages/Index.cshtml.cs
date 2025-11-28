using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MySql.Data.MySqlClient;

namespace pagina_web_angel_rios.Pages
{
    public class IndexModel : PageModel
    {
        [BindProperty] public string Nombre { get; set; }
        [BindProperty] public string Apellido { get; set; }
        [BindProperty] public string Correo { get; set; }
        [BindProperty] public string Telefono { get; set; }
        [BindProperty] public string Direccion { get; set; }
        [BindProperty] public string Contraseña { get; set; }
        [BindProperty] public DateTime FechaRegistro { get; set; }
        [BindProperty] public string Genero { get; set; }



        public string Mensaje { get; set; }

        public int IdGenero { get; set; }


        public void OnPost()
        {
            string connectionString = "server=localhost;port=3306;database=empresa;user=root;password=1414";

            using var connection = new MySqlConnection(connectionString);
            connection.Open();

            // Insertar género
            string insertGenero = "INSERT INTO genero (genero) VALUES (@genero)";
            using var cmdGenero = new MySqlCommand(insertGenero, connection);
            cmdGenero.Parameters.AddWithValue("@genero", Genero);
            cmdGenero.ExecuteNonQuery();

            // Obtener el id_genero recién insertado
            long idGenero = cmdGenero.LastInsertedId;

            // Insertar usuario con el id_genero
            string insertUsuario = @"INSERT INTO usuarios 
        (nombre, apellido, correo, telefono, direccion, contraseña, fecha_registro, id_genero) 
        VALUES (@nombre, @apellido, @correo, @telefono, @direccion, @contraseña, @fecha_registro, @id_genero)";

            using var cmdUsuario = new MySqlCommand(insertUsuario, connection);
            cmdUsuario.Parameters.AddWithValue("@nombre", Nombre);
            cmdUsuario.Parameters.AddWithValue("@apellido", Apellido);
            cmdUsuario.Parameters.AddWithValue("@correo", Correo);
            cmdUsuario.Parameters.AddWithValue("@telefono", Telefono);
            cmdUsuario.Parameters.AddWithValue("@direccion", Direccion);
            cmdUsuario.Parameters.AddWithValue("@contraseña", Contraseña);
            cmdUsuario.Parameters.AddWithValue("@fecha_registro", FechaRegistro);
            cmdUsuario.Parameters.AddWithValue("@id_genero", idGenero);

            _ = cmdUsuario.ExecuteNonQuery();
            

            Mensaje = $"¡Registro exitoso para {Nombre} {Apellido} con género '{Genero}'!";
        }
    }
}