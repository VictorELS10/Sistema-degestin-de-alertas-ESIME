using CRUDCORE.Models;
using Microsoft.EntityFrameworkCore;


namespace CRUDCORE.Servicios.Contrato
{
    public interface IUsuarioService
    { 
        Task<Usuario> GetUsuario(string correo, string clave);
        Task<Usuario> SaveUsuario(Usuario modelo);

        Task<List<Usuario>> GetUsuarios();



        // ===== NUEVO: Obtener usuario por Id =====
        // Esto se implementó para poder obtener un usuario específico antes de editar o eliminar
        Task<Usuario> GetUsuarioPorId(int idUsuario);

        // ===== NUEVO: Actualizar usuario =====
        // Esto se implementó para permitir la edición de datos de un usuario existente
        Task<bool> ActualizarUsuario(Usuario modelo);

        // ===== NUEVO: Eliminar usuario =====
        // Esto se implementó para permitir borrar un usuario de la base de datos
        Task<bool> EliminarUsuario(int idUsuario);


    }

}
