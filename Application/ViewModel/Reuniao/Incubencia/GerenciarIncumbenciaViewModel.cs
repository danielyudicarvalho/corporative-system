namespace Application.ViewModel.Reuniao.Incubencia
{
    using Ata;
    using Base;
    using Agenda.Visualizar;
    using Domain.Logic.ConstantTypes;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    public class GerenciarIncumbenciaViewModel : BaseViewModel
    {
        public Guid Codigo { get; set; }
        public int ReuniaoID { get; set; }
        public int ReuniaoPautaID { get; set; }
        public int? ProcessoAdministrativoID { get; set; }
        public VisualizarAgendaReuniaoViewModel Agenda { get; set; }

        [Display(Name = "Situação:")]
        public ESituacaoReuniao SituacaoValorID { get; set; }

        [Display(Name = "Quantidade Necessária Quórum:")]
        public int QuantidadeQuorum { get; set; }

        [Display(Name = "Número de decisão inicial informado:")]
        public int? UltimoNumeroDecisao { get; set; }

        [Display(Name = "Maior número de decisão gerada:")]
        public int MaiorNumeroDecisaoGerada { get; set; }

        [Display(Name = "Usuário:")]
        public string UsuarioCadastro { get; set; }

        [Display(Name = "Data:")]
        public DateTime DataCadastro { get; set; }

        [Display(Name = "Usuário:")]
        public string UsuarioAtualizacao { get; set; }

        [Display(Name = "Data:")]
        public DateTime? DataAtualizacao { get; set; }
        public bool PodeInformarUltimoNumeroDecisao { get; protected set; }

        public bool PodeGerarDecisaoGenerica { get; protected set; }
        public bool PodeGerarDecisaoAI { get; protected set; }
        public bool PodeGerarDecisaoAtendimento { get; protected set; }
        public bool PodeGerarDecisaoProcessoAdm { get; protected set; }
        public bool PodeInformarProcessoAdm { get; protected set; }
        public bool PodeGerarAta { get; protected set; }

        public int TotalDeDecisoesGenericasFinalizadas { get; set; }
        public int TotalDeDecisoesGenericasPendentes { get; set; }
        public int  TotalDeDecisoesAIFinalizadas { get; set; }
        public int TotalDeDecisoesAIPendentes { get; set; }
        public int TotalDeDecisoesAtendimentoFinalizadas { get; set; }
        public int TotalDeDecisoesAtendimentoPendentes { get; set; }
        public int TotalDeDecisoesProcessoAdmFinalizadas { get; set; }
        public int TotalDeDecisoesProcessoAdmPendentes { get; set; }
        public int TotalDeDecisoesGeradas { get; set; }

        public List<VisualizarReuniaoAtaViewModel> Atas = new List<VisualizarReuniaoAtaViewModel>();


    }
}
