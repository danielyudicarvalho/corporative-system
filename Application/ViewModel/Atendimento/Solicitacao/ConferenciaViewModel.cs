using System;
using System.ComponentModel.DataAnnotations;
using Domain.Logic.ConstantTypes.Administracao;
using Domain.Logic.Entities.Atendimento;
using Domain.Logic.Entities.Cadastro.Arquivo;

namespace Application.ViewModel.Atendimento.Solicitacao
{
    [Serializable]
    public class ConferenciaViewModel
    {
        public int? SituacaoID { get; set; }
        public int? TipoAnexoID { get; set; }
        public int QtdAnexos { get; set; }
        public int NumeroAnexo { get; set; }
        public int SolicitacaoItemID { get; set; }
        public int SolicitacaoID { get; set; }
        public ETipoAnexoServico TipoAnexoValorID { get; set; }
        public int? Pagina { get; set; }
        public bool Proxima { get; set; }
        public bool Anterior { get; set; }
        public bool Valida { get; set; }
        public bool Ultima { get; set; }
        public bool Primeira { get; set; }
        public bool AnexoConferido { get; set; }
        public SumarioAnexo SumarioAnexo { get; set; }
        public SolicitacaoItem SolicitacaoItem { get; set; }

        [Display(Name = "Reapresentar:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public bool Reapresentar { get; set; }

        [Display(Name = "Observação:")]
        public string Observacao { get; set; }
    }
}