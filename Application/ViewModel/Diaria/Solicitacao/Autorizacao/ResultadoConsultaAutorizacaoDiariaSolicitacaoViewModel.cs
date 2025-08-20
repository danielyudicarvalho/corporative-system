namespace Application.ViewModel.Diaria.Solicitacao.Autorizacao
{
    using Cadastro.Arquivo.Anexo;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Diaria;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using Visualizar;

    public class ResultadoConsultaAutorizacaoDiariaSolicitacaoViewModel
    {
        public Guid Id { get; set; }
        public int DiariaSolicitacaoID { get; set; }
        public string NumeroProtocoloFormatado { get; set; }
        public string PessoaFisica { get; set; }
        public ETipoBeneficiario TipoBeneficiarioValorID { get; set; }
        public ETipoParticipacao TipoParticipacaoValorID { get; set; }
        public ESituacaoDiariaSolicitacao SituacaoValorID { get; set; }

        [Display(Name = "Objetivo da Viagem:")]
        public string Objetivo { get; set; }

        [Display(Name = "Justificativa:")]
        public string Justificativa { get; set; }

        [Display(Name = "Motivo:")]
        public string Motivo { get; set; }

        [Display(Name = "Motivo:")]
        public string MotivoBloqueio { get; set; }

        public NovoAnexoViewModel Anexo { get; private set; }
        public bool Selecionada { get; set; }
        public DateTime? DataConclusao { get; set; }

        public IList<VisualizarDiariaSolicitacaoRoteiroViewModel> RoteirosAtivos { get; set; } = new List<VisualizarDiariaSolicitacaoRoteiroViewModel>();

        public void AdicionarRelatorio(byte[] relatorio)
        {
            Anexo = new NovoAnexoViewModel
            {
                Arquivo = relatorio,
                NomeArquivo = $"Solicitação de Diária {DiariaSolicitacaoID}.pdf"
            };
        }
    }
}