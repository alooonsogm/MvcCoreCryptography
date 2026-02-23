using Microsoft.EntityFrameworkCore;
using MvcCoreCryptography.Data;
using MvcCoreCryptography.Helpers;
using MvcCoreCryptography.Models;

namespace MvcCoreCryptography.Repositories
{
    public class RepositoryUsuarios
    {
        private UsuariosContext context;

        public RepositoryUsuarios(UsuariosContext context)
        {
            this.context = context;
        }

        private async Task<int> GetMaxIdUsuariosAsync()
        {
            if(this.context.Usuarios.Count() == 0)
            {
                return 1;
            }
            else
            {
                return await this.context.Usuarios.MaxAsync(z => z.IdUsuario) + 1;
            }
        }

        public async Task RegisterUserAsync(string nombre, string email, string imagen, string password)
        {
            Usuario user = new Usuario();
            user.IdUsuario = await this.GetMaxIdUsuariosAsync();
            user.Nombre = nombre;
            user.Email = email;
            user.Imagen = imagen;
            //Cada usuario tendra un salt diferente.
            user.Salt = HelperTools.GenerateSalt();
            user.Password = HelperCryptography.EncryptPassword(password, user.Salt);
            await this.context.Usuarios.AddAsync(user);
            await this.context.SaveChangesAsync();
        }

        //Necesitamos un metodo para validar al usuario, mediante su login y password.
        //Para la validacion de usuarios seimpre debemos hacerlo mediante campos unique: (email, dni, etc.)
        public async Task<Usuario> LogInUserAsync(string email, string password)
        {
            //Buscamos si existe el registro por su campo unico (email)
            var consulta = from datos in this.context.Usuarios where datos.Email == email select datos;
            Usuario user = await consulta.FirstOrDefaultAsync();
            if (user == null)
            {
                return null;
            }
            else
            {
                //Necesitamos el salt del usuario.
                string salt = user.Salt;
                //ciframos el password con su salt a nivel byte[]
                byte[] temp = HelperCryptography.EncryptPassword(password, salt);
                //Recuperamos los bytes[] del password de la base de datos.
                byte[] passByte = user.Password;
                bool response = HelperTools.CompareArrays(temp, passByte);
                if (response == true)
                {
                    return user;
                }
                else
                {
                    return null;
                }
            }
        }
    }
}
