using Biblioteca.Abstactions;

namespace Biblioteca.Entities
{
    public class Genero : IEntidad, IClassMethods
    {
        public Genero()
        {
            GenerosPorLibros = new HashSet<GeneroPorLibro>();
        }
        #region Properties
        public int Id { get; set; }
        public string Nombre { get; private set; }
        #endregion

        #region Virtual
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
