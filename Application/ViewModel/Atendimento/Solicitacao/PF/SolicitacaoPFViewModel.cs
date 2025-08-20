namespace Application.ViewModel.Atendimento.Solicitacao.PF
{
    using Domain.Logic.ConstantTypes.Art;
    using Domain.Logic.Entities.Administracao;
    using Domain.Logic.Entities.Atendimento;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Linq;
    using System.Web.Mvc;

    public class SolicitacaoPFViewModel : SolicitanteViewModel
    {
        public SolicitacaoPFViewModel()
        {
            Itens = new List<SolicitacaoItemArt>();
            PessoasJuridicas = new List<SelectListItem>();
        }

        public int SolicitacaoID { get; set; }

        [Display(Name = "Serviço:"), Required(ErrorMessage = "Selecione o serviço.")]
        public int? ServicoID { get; set; }
        public IQueryable<Servico> Servicos { get; set; }

        [Display(Name = "Com Registro de Atestado?"), Required(ErrorMessage = "Campo Obrigatório!")]
        public bool ComRegistroAtestado { get; set; }

        [Display(Name = "Motivo do Cancelamento:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public EMotivosCancelamentoART? MotivoCancelamentoArtValorID { get; set; }

        [Display(Name = "ART:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public string NumeroArt { get; set; }

        [Display(Name = "Justificativa:"), Required(ErrorMessage = "Campo Obrigatório!"), StringLength(500, ErrorMessage = "Máximo 500 caracteres!")]
        public string JustificativaExcepcionalidade { get; set; }

        [Display(Name = "Empresa:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public int? PessoaJuridicaExcepcionalidadeID { get; set; }
        public IEnumerable<SelectListItem> PessoasJuridicas { get; set; }

        public bool EhFuncionarioCrea { get; set; }
        public Solicitacao Solicitacao { get; set; }
        public List<SolicitacaoItemArt> Itens { get; set; }
    }
}