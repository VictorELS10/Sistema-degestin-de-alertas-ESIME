using CRUDCORE.Models;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore;
using CRUDCORE.Servicios.Contrato;

namespace CRUDCORE.Servicios.Implementacion
{

    public class UsuarioService : IUsuarioService
    {
        private readonly DbcrudcoreContext _dbContext;
        public UsuarioService(DbcrudcoreContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Usuario> GetUsuario(string correo, string clave)
        {
            Usuario usuario_encontrado = await _dbContext.Usuarios.Where(u => u.Correo == correo && u.Clave == clave)
                 .FirstOrDefaultAsync();

            return usuario_encontrado;
        }

        public async Task<Usuario> SaveUsuario(Usuario modelo)
        {
            _dbContext.Usuarios.Add(modelo);
            await _dbContext.SaveChangesAsync();
            return modelo;
        }

        public async Task<List<Usuario>> GetUsuarios()
        {
            return await _dbContext.Usuarios.ToListAsync();
        }









        // ===== NUEVO: Obtener usuario por Id =====
        // Esto se implementó para poder obtener un usuario específico antes de editar o eliminar
        public async Task<Usuario> GetUsuarioPorId(int idUsuario)
        {
            return await _dbContext.Usuarios
                .FirstOrDefaultAsync(u => u.IdUsuario == idUsuario);
        }

        // ===== NUEVO: Actualizar usuario =====
        // Esto se implementó para permitir la edición de datos de un usuario existente
        public async Task<bool> ActualizarUsuario(Usuario modelo)
        {
            var usuarioExistente = await _dbContext.Usuarios
                .FirstOrDefaultAsync(u => u.IdUsuario == modelo.IdUsuario);

            if (usuarioExistente == null) return false;

            // Actualizamos solo los campos necesarios (nombre, correo, clave, etc.)
            usuarioExistente.NombreUsuario = modelo.NombreUsuario;
            usuarioExistente.Correo = modelo.Correo;
            usuarioExistente.Clave = modelo.Clave;

            _dbContext.Usuarios.Update(usuarioExistente);
            await _dbContext.SaveChangesAsync();
            return true;
        }

        // ===== NUEVO: Eliminar usuario =====
        // Esto se implementó para permitir borrar un usuario de la base de datos
        public async Task<bool> EliminarUsuario(int idUsuario)
        {
            var usuarioExistente = await _dbContext.Usuarios
                .FirstOrDefaultAsync(u => u.IdUsuario == idUsuario);

            if (usuarioExistente == null) return false;

            _dbContext.Usuarios.Remove(usuarioExistente);
            await _dbContext.SaveChangesAsync();
            return true;
        }


    }
}
