namespace Domain.Logic.Entities.Fiscalizacao.Poco
{
    using System.ComponentModel.DataAnnotations;

    public class EnderecoResponsavelComunicadoAutoPoco
    {
        public int ResponsavelFichaVisitaID { get; set; }

        [Display(Name = "Enviar comunicados por e-mail?")]
        public bool EnviarComunicadoPorEmail { get; set; }
        public EnderecoFiscalizacao EnderecoComunicado { get; set; }
        public EnderecoFiscalizacao EnderecoAuto { get; set; }
    }
}
