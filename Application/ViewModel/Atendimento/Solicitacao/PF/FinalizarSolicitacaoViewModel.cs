namespace Application.ViewModel.Atendimento.Solicitacao.PF
{
    using Domain.Logic.ConstantTypes.Atendimento;
    using Domain.Logic.Entities.Atendimento;
    using Domain.Logic.Entities.Cadastro;
    using System.ComponentModel.DataAnnotations;
    using System.Linq;
    using System.Web.Mvc;

    public class FinalizarSolicitacaoViewModel : SolicitanteViewModel
    {
        [Required(ErrorMessage = "Selecione uma forma."), Display(Name = "Qual a forma de validação da documentação exigida?")]
        public ETipoEntregaDocumento? TipoEntregaDocumentoValorID { get; set; }

        [Required(ErrorMessage = "Selecione o Local para apresentar a documentação."), Display(Name = "Local para Entrega da Carteira ou Apresentar Documentação:")]
        public int? MunicipioID { get; set; }
        public IQueryable<Municipio> Municipios { get; set; }

        [Required(ErrorMessage = "Informe o motivo."), Display(Name = "Motivo:"), StringLength(256, ErrorMessage = "O motivo deve conter no máximo 256 caracteres.")]
        public string Motivo { get; set; }

        [Required(ErrorMessage = "Fazer a Declaração de Autenticidade de Documentos Anexos."), Display(Name = "Declaro e Confirmo:")]
        public bool DeclaracaoObrigatoria { get; set; }

        [Required(ErrorMessage = "Confirmar a Declaração com Senha."), Display(Name = "Confirmar a Declaração com Senha:")]
        [AllowHtml]
        public string Senha { get; set; }

        public Solicitacao Solicitacao { get; set; }

        public EServicoPF? ServicoPessoaFisicaValorID => (EServicoPF?)Solicitacao?.ServicoID;

        public int? MensagemPadraoID { get; set; }

        public string MensagemPadrao { get; set; }

        public int? UsuarioDeclaracaoID { get; set; }
    }
}