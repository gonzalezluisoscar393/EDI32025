using Biblioteca.Abstactions;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Biblioteca.Entities
{
    public class Libro : IEntidad, IClassMethods
    {
        public Libro()
        {
            AutoresPorLibros = new HashSet<AutorPorLibro>();
            GenerosPorLibros = new HashSet<GeneroPorLibro>();
        }
        #region Properties
        public int Id { get; set; }
        [StringLength(10)]
        public string Nombre { get; set; }
        public int Pages { get; set; }
        public DateTime FechaPublicación { get; set; }
        [ForeignKey(nameof(Editorial))]
        public int IdEditorial { get; set; }
        #endregion

        #region Virtual
        public virtual Editorial Editorial { get; set; }
        public virtual ICollection<AutorPorLibro> AutoresPorLibros { get; set; }
        public virtual ICollection<GeneroPorLibro> GenerosPorLibros { get; set; }
        #endregion

        #region setters y getters
        public void SetNombre(string nombre)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                throw new ArgumentException("El nombre del autor no puede estar vacío.");
            Nombre = nombre;
        }
        public string GetClassName()
        {
            return string.Join(": ", this.GetType().BaseType.Name, Nombre);
        }
        #endregion
    }
}
