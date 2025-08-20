namespace Domain.Logic.Entities.Art.Poco.RepositorioNacional
{
    using System.Collections.Generic;

    public class ArtNacionalRetorno
    {
        public ArtNacionalRetorno()
        {
            arts = new List<object>();
        }

        public List<object> arts { get; set; }
    }
}