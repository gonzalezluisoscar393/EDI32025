using Biblioteca.Abstactions;
using System.ComponentModel.DataAnnotations;

namespace Biblioteca.Entities
{
    public class Editorial : IEntidad, IClassMethods
    {
        public Editorial()
        {
            Libros = new HashSet<Libro>();
        }
        #region Properties
        public int Id { get; set; }
        [StringLength(30)]
        public string Nombre { get; private set; }
        #endregion

        #region Virtual
        public virtual ICollection<Libro> Libros { get; set; }
        #endregion

        #region setters y getters
        public void SetNombre(string nombre)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                throw new ArgumentException("El nombre del autor no puede estar vacío.");
            Nombre = nombre;
        }        
        public string GetName()
        {
            return string.Join(": ", this.GetName(), Nombre);
        }

        public string GetClassName()
        {
            return string.Join(": ", this.GetType().BaseType.Name, Nombre);
        }
        #endregion
    }
}
