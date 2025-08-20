namespace Application.ViewModel.Processo.AutoInfracao.Visualizar
{
    using Base;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Processo;
    using Domain.Logic.ConstantTypes.Processo.AutoInfracao;
    using Processo.Administrativo.Postagem;
    using System;
    using System.Collections.Generic;

    public class VisualizarProcessoAIJulgamentoViewModel : BaseViewModel
    {
        public int ProcessoAdministrativoID { get; set; }
        public int? ProcessoAIJulgamentoID { get; set; }
        public int ProcessoAIInstanciaJulgadoraID { get; set; }
        public int? RelatorPessoaID { get; set; }
        public string NomeRelatorProcesso { get; set; }
        public DateTime? DataRecebimentoRelator { get; set; }
        public DateTime? DataConclusaoRelator { get; set; }
        public string DescricaoProcessoAIInstanciaJulgadora { get; set; }
        public ETipoInstanciaJulgadora TipoInstanciaJulgadoraValorID { get; set; }
        public DateTime DataCadastro { get; set; }
        public DateTime DataEnvioInstancia { get; set; }
        public int? ExercicioSessao { get; set; }
        public int? NumeroSessao { get; set; }
        public ETipoSessao? TipoSessaoValorID { get; set; }
        public DateTime? DataDecisaoInstancia { get; set; }
        public ESituacaoPenalidade? SituacaoPenalidadeValorID { get; set; }
        public int? ProcessoMotivoID { get; set; }
        public string ProcessoMotivoDescricao { get; set; }
        public string NumeroAR { get; set; }
        public DateTime? DataEnvioAR { get; set; }
        public DateTime? DataRecebimentoAR { get; set; }
        public bool GeradoOficioManual { get; set; }
        public ENivelInstanciaProcesso NivelInstanciaValorID { get; set; }
        public ESituacaoProcessoAIJulgamento SituacaoValorID { get; set; }
        public int? ProcessoAdmDocumentoID { get; set; }
        public Guid? SumarioAnexoDecisaoInstanciaArquivoID { get; set; }
        public int? TituloID { get; set; }
        public string NossoNumeroBoleto { get; set; }
        public string PagadorFormatadoBoleto { get; set; }
        public ESituacaoBoleto? SituacaoBoletoValorID { get; set; }
        public int? BoletoID { get; set; }
        public DateTime? DataVencimentoBoleto { get; set; }
        public decimal? ValorBoleto { get; set; }
        public DateTime? DataPagamentoBoleto { get; set; }
        public decimal? ValorPagoBoleto { get; set; }
        public int? ProcessoAdmPostagemID { get; set; }
        public string TituloRelato { get; set; }
        public string Relato { get; set; }
        public int? AreaJulgamentoID { get; set; }
        public ESituacaoProcessoAIJulgamentoRelator? SituacaoRelatoValorID { get; set; }
        public ESituacaoPenalidade? SituacaoPenalidadeRelatoValorID { get; set; }
        public string MotivoPenalidadeRelato { get; set; }
        public string MotivoAlterarSituacaoRelato { get; set; }
        public string JustificativaAlterarSituacaoRelato { get; set; }
        public string UsuarioAlterarSituacaoRelato { get; set; }
        public DateTime? DataAlterarSituacaoRelato { get; set; }
        public DateTime? DataPrevisaoTermoInicial { get; set; }
        public string UsuarioCadastro { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public string UsuarioAtualizacao { get; set; }
        public bool PossuiInstrucaoTecnica { get; protected set; }

        public List<VisualizarProcessoAIJulgamentoOficioViewModel> Oficios { get; set; } = new List<VisualizarProcessoAIJulgamentoOficioViewModel>();
        public List<VisualizarProcessoAIJulgamentoHistoricoPenalidadeViewModel> HistoricoPenalidades { get; set; } = new List<VisualizarProcessoAIJulgamentoHistoricoPenalidadeViewModel>();
        public List<VisualizarProcessoAIJulgamentoInstrucaoTecnicaViewModel> HistoricoInstrucaoTecnicas { get; set; } = new List<VisualizarProcessoAIJulgamentoInstrucaoTecnicaViewModel>();

        public VisualizarProcessoAdmPostagemViewModel Postagem { get; set; }
        public VisualizarProcessoAIJulgamentoRelatorViewModel ProcessoAIJulgamentoRelator { get; set; }
        public VisualizarProcessoAIJulgamentoInstrucaoTecnicaViewModel InstrucaoTecnica { get; set; }

        public string CorDoPainel => SituacaoValorID == ESituacaoProcessoAIJulgamento.ATIVO ? "primary" : "danger";
    }
}