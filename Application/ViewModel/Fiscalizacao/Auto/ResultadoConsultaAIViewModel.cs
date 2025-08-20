using Domain.Logic.ConstantTypes;
using System;
using System.ComponentModel.DataAnnotations;

namespace Application.ViewModel.Fiscalizacao.Auto
{
    public class ResultadoConsultaAIViewModel
    {
        public int AutoInfracaoID { get; set; }
        [Display(Name = "Nº AI:")]
        public string NumeroProtocolo { get; set; }
        public int FichaVisitaID { get; set; }
        public string CpfCnpj { get; set; }
        public string NomeAutuado { get; set; }
        public DateTime DataCadastro { get; set; }
        public ESituacaoAutoInfracao SituacaoValorID { get; set; }
        public ESituacaoPostagem SituacaoPostagemValorID { get; set; }
        public Guid Numero { get; set; }
        public string NomeFiscal { get; set; }
        public string NomeIrregularidadeFiscalizada { get; set; }
        public string LocalObraServicoMotivoFiscalizacao { get; set; }
        public EModalidadeCurso? ModalidadeValorID { get; set; }
    }
}
