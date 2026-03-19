using ExcepcionesPropias.Excepciones;
using LogicaAccesoDatos.EF;
using LogicaNegocio.EntidadesDominio;
using LogicaNegocio.InterfacesRepositorios;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaAccesoDatos.Repositorios
{
    public class RepositorioUsuarioBD : IRepositorioUsuario
    {
        public PagoContext Contexto { get; set; }

        public RepositorioUsuarioBD(PagoContext ctx)
        {
            Contexto = ctx;
        }

        public void Add(Usuario obj)
        {
            if (obj == null) throw new DatosInvalidosException("No se proporciono usuario valido");

            if (FindByEmail(obj.Email) != null) throw new OperacionInvalidaException("Ya existe un usuario con ese email");

            obj.Validar();

            Contexto.Entry(obj).State = Microsoft.EntityFrameworkCore.EntityState.Added;
            Contexto.SaveChanges();
        }


        public void Update(Usuario obj)
        {
            if (obj != null)
            {
                var usuarioExistente = FindById(obj.Id);

                if (usuarioExistente == null) throw new DatosInvalidosException("No existe el usuario a modificar");

                Contexto.Entry(usuarioExistente).State = Microsoft.EntityFrameworkCore.EntityState.Detached;

                Contexto.Usuarios.Update(obj);
                Contexto.SaveChanges();
            }
            else
            {
                throw new DatosInvalidosException("No se proveen datos para la modificación");
            }
        }




        public void Remove(int id)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<Usuario> FindAll()
        {
            return Contexto.Usuarios.Include(u => u.Equipo).ToList();
        }

        public Usuario FindById(int id)
        {
            return Contexto.Usuarios.SingleOrDefault(u => u.Id == id);
        }        

        public Usuario FindByEmail(string email)
        {
            return Contexto.Usuarios.SingleOrDefault(u => u.Email == email);
        }

        public string RestablecerContrasenia(int usuarioId)
        {
            var usuario = FindById(usuarioId);
            if (usuario == null) throw new DatosInvalidosException("Usuario no encontrado");

            string nuevaPass = GenerarContraseniaSegura();
            usuario.Contrasenia = nuevaPass;

            ActualizarContrasenia(usuario);

            return nuevaPass;
        }

        public void ActualizarContrasenia(Usuario usuario)
        {
            var usuarioExistente = Contexto.Usuarios.Find(usuario.Id);
            if (usuarioExistente == null) throw new DatosInvalidosException("Usuario no encontrado");

            usuarioExistente.Contrasenia = usuario.Contrasenia;

            Contexto.SaveChanges();
        }

        private string GenerarContraseniaSegura()
        {
            return Guid.NewGuid()
                       .ToString("N")
                       .Substring(0, 8);
        }
    }
}
