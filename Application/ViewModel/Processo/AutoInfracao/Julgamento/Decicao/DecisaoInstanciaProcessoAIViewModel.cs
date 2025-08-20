namespace Application.ViewModel.Processo.AutoInfracao.Julgamento.Decicao
{
    using Cadastro.Arquivo.Anexo;
    using Domain.Logic.ConstantTypes.Processo;
    using Domain.Logic.ConstantTypes.Processo.AutoInfracao;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Linq;
    using System.Web.Mvc;

    public class DecisaoInstanciaProcessoAIViewModel : BaseInformarJulgamentoOuDecisaoViewModel
    {
        public int ProcessoAutoInfracaoID { get; set; }
        public int ProcessoAIJulgamentoID { get; set; }
        public int AreaAtualID { get; set; }
        public ETipoInstanciaJulgadora? TipoInstanciaJulgadoraValorID { get; set; }

        [Display(Name = "Situação:")]
        public ESituacaoPenalidade? SituacaoPenalidadeRelatoValorID { get; set; }

        [Display(Name = "Motivo:")]
        public string MotivoSituacaoPenalidade { get; set; }

        [Display(Name = "Instância Julgadora:")]
        public string InstanciaJulgadora { get; set; }

        [Display(Name = "Número da Sessão:"), Required(ErrorMessage = "Campo obrigatório!")]
        public int? NumeroSessao { get; set; }

        [Display(Name = "Exercício da Sessão:"), Required(ErrorMessage = "Campo obrigatório!")]
        public int? ExercicioSessao { get; set; }

        [Display(Name = "Tipo da Sessão:"), Required(ErrorMessage = "Campo obrigatório!")]
        public ETipoSessao? TipoSessaoValorID { get; set; }

        [Display(Name = "Data da Decisão:"), Required(ErrorMessage = "Campo obrigatório!")]
        public DateTime? DataDecisaoInstancia { get; set; }

        [Display(Name = "Situação da Penalidade:"), Required(ErrorMessage = "Campo obrigatório!")]
        public ESituacaoPenalidadeInformarJulgamentoOuDecisao? SituacaoPenalidadeValorID { get; set; }

        [Display(Name = "Motivo:"), Required(ErrorMessage = "Campo obrigatório!")]
        public int? ProcessoMotivoID { get; set; }
        public IEnumerable<ProcessoMotivoViewModel> Motivos { get; set; } = new List<ProcessoMotivoViewModel>();

        [Display(Name = "Coordenador/Coordenador Adjunto da Câmara :"), Required(ErrorMessage = "Campo obrigatório!")]
        public int? UsuarioID { get; set; }
        public IEnumerable<SelectListItem> Usuarios { get; set; } = new List<SelectListItem>();

        [Display(Name = "Anexo da Decisão:"), Required(ErrorMessage = "Campo obrigatório!")]
        public NovoAnexoViewModel Anexo { get; set; }

        public string StyleDivProcessoMotivo => $"style=display:{(new[] { ESituacaoPenalidadeInformarJulgamentoOuDecisao.Nulidade, ESituacaoPenalidadeInformarJulgamentoOuDecisao.Arquivamento }.Contains(SituacaoPenalidadeValorID ?? 0) ? "block" : "none")};";
    }
}