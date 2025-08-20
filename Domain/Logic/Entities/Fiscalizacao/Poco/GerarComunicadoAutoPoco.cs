namespace Domain.Logic.Entities.Fiscalizacao.Poco
{
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Linq;
    using FichaVisita;

    public class GerarComunicadoAutoPoco
    {
        public GerarComunicadoAutoPoco()
        {
            EnderecosComunicado = new List<EnderecoResponsavelComunicadoAutoPoco>();
            Irregularidades = new List<IrregularidadeAtividadeResponsavelFichaVisita>();
        }

        public int FichaVisitaID { get; set; }
        public bool PodeEnviarTodosPorEmail => Responsaveis.Any(r => r.EmailFoiInformado) && Responsaveis.Count() > 1;

        [Display(Name = "Enviar todos os comunicados por e-mail, desde que o responsável possua e-mail informado?")]
        public bool EnviarTodosComunicadoPorEmail { get; set; }

        [Display(Name = "Cep:")]
        public string Cep { get; set; }

        [Display(Name = "Nº Caixa Postal:")]
        public string CaixaPostal { get; set; }

        [Display(Name = "Cadastrar Caixa Postal?")]
        public bool CadastrarCaixaPostal { get; set; }

        public List<EnderecoResponsavelComunicadoAutoPoco> EnderecosComunicado { get; set; }
        public List<EnderecoResponsavelComunicadoAutoPoco> EnderecosAuto { get; set; }

        public IEnumerable<IrregularidadeAtividadeResponsavelFichaVisita> Irregularidades { get; set; }
        public IEnumerable<ResponsavelFichaVisita> Responsaveis => Irregularidades.Select(i => i.AtividadeResponsavelFichaVisita.ResponsavelFichaVisita).Distinct()
            .OrderBy(x => x.Nome);
    }
}
