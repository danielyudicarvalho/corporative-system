namespace Core.Logic.Fiscalizacao.Poco
{
    using System.ComponentModel.DataAnnotations;

    public class EnderecoResponsavelComunicadoPoco
    {
        public int ResponsavelFichaVisitaID { get; set; }

        [Display(Name = "Enviar comunicados por e-mail?")]
        public bool EnviarComunicadoPorEmail { get; set; }

        public EnderecoFiscalizacao EnderecoComunicado { get; set; }
    }
}
