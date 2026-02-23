using Microsoft.EntityFrameworkCore;
using MvcCoreCryptography.Data;
using MvcCoreCryptography.Helpers;
using MvcCoreCryptography.Models;

namespace MvcCoreCryptography.Repositories
{
    public class RepositoryUsuarios : IRepositoryUsuarios
    {
        private UsuariosContext context;

        public RepositoryUsuarios(UsuariosContext context)
        {
            this.context = context;
        }

        public async Task<int> GetMaxIdUsuariosAsync()
        {
            if (context.Usuarios.Count() == 0)
            {
                return 1;
            }
            else
            {
                return await context.Usuarios.MaxAsync(z => z.IdUsuario) + 1;
            }
        }

        public async Task RegisterUserAsync(string nombre, string email, string imagen, string pass)
        {
            Usuario usuario = new Usuario();
            usuario.IdUsuario = await GetMaxIdUsuariosAsync();
            usuario.Nombre = nombre;
            usuario.Imagen = imagen;
            usuario.Email = email;

            //cada usuario tiene un salt diff
            usuario.Salt = HelperTools.GenerateSalt();
            usuario.Pass = HelperCrytography.EncriptarPass(pass, usuario.Salt);

            await context.Usuarios.AddAsync(usuario);
            await context.SaveChangesAsync();
        }

        //necesitamos un metodo para validar al usuario mediante login y pass
        //para la validacion de usuarios siempre debemos hacerlo mediante campos unique
        public async Task<Usuario> LogInUserAsync(string email, string pass)
        {
            //buscamos si existe el registro por su unique
            var consulta = from datos in context.Usuarios
                           where datos.Email == email
                           select datos;

            Usuario usuario = await consulta.FirstOrDefaultAsync();

            if (usuario == null)
            {
                return null;
            }
            else
            {
                //necesitamos su salt
                string salt = usuario.Salt;

                //ciframos el pass con su salt
                byte[] temp = HelperCrytography.EncriptarPass(pass, salt);

                //recuperamos los bytes[] del pass de la bbdd
                byte[] passBytes = usuario.Pass;
                bool response = HelperTools.CompareArrays(temp, passBytes);

                if (response)
                {
                    return usuario;
                }
                else
                {
                    return null;
                }
            }
        }
    }
}
