namespace Test.Logic.Builders.Processo.AutoInfracao
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Processo.AutoInfracao;
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.Entities.Cadastro.PF;
    using Domain.Logic.Entities.Fiscalizacao;
    using Domain.Logic.Entities.Fiscalizacao.Auto;
    using Domain.Logic.Entities.Processo;
    using Domain.Logic.Entities.Processo.Administrativo;
    using Domain.Logic.Entities.Processo.AutoInfracao;
    using Domain.Logic.Entities.Processo.AutoInfracao.Confissao;
    using Domain.Logic.Entities.Processo.AutoInfracao.Julgamento;
    using System;
    using System.Collections.Generic;

    internal class ProcessoAutoInfracaoBuilder
    {
        private int _processoAutoInfracaoID;
        private int _processoAdministrativoID;
        private int? _autoInfracaoID;
        private int _enderecoAutuadoID;
        private DateTime _dataAutuacao;
        private DateTime? _dataRecebimentoProcesso;
        private int _irregularidadeFiscalizadaID;
        private int _fiscalAutuacaoID;
        private ETipoProcessoAutoInfracao _tipoProcessoValorID;
        private ESituacaoProcessoAutoInfracao _situacaoValorID;
        private ESituacaoProcessoAutoInfracao situacaoAnteriorValorID;
        private EAcaoProcessoAutoInfracao _ultimaAcaoValorID;
        private int? _processoMotivoID;
        private string _justificativa;
        private int? _processoAIInstanciaJulgadoraID;
        private string _emailAutuadoGeracaoProcessoAI;
        private bool _bloquearEmissaoDeCertidao;
        private int? _processoAIJulgamentoValidoID;
        private int? _usuarioBloqueioDistribuicaoID;
        private EModalidadeCurso? _modalidadeValorID;
        private string _justificativaModalidade;
        private int? _processoMotivoModalidadeID;
        private int? _analistaRelatorDiligenciaImpedimentoPessoaID;
        private ETipoDiligenciaImpedimentoProcessoAutoInfracao? _tipoDiligenciaImpedimentoValorID;
        private Pessoa _analistaRelatorDiligenciaImpedimento;
        private ProcessoAdministrativo _processoAdministrativo;
        private AutoInfracao _autoInfracao;
        private EnderecoFiscalizacao _endereco;
        private IrregularidadeFiscalizada _irregularidadeFiscalizada;
        private PessoaFisica _fiscal;
        private ProcessoMotivo _processoMotivo;
        private ProcessoMotivo _processoMotivoModalidade;
        private ProcessoAIInstanciaJulgadora _processoAIInstanciaJulgadora;
        private ProcessoAIJulgamento _processoAIJulgamentoValido;
        private readonly List<ProcessoAIConfissaoDivida> _confissoesDividas = new List<ProcessoAIConfissaoDivida>();
        private readonly List<ProcessoAIJulgamento> _julgamentos = new List<ProcessoAIJulgamento>();

        internal static ProcessoAutoInfracaoBuilder CriarUmNovoProcessoAutoInfracao()
        {
            return new ProcessoAutoInfracaoBuilder();
        }

        internal ProcessoAutoInfracaoBuilder ComProcessoAutoInfracaoID(int processoAutoInfracaoID)
        {
            _processoAutoInfracaoID = processoAutoInfracaoID;
            return this;
        }

        internal ProcessoAutoInfracaoBuilder ComProcessoAdministrativoID(int processoAdministrativoID)
        {
            _processoAdministrativoID = processoAdministrativoID;
            return this;
        }

        internal ProcessoAutoInfracaoBuilder ComProcessoAdministrativo(ProcessoAdministrativo processoAdministrativo)
        {
            _processoAdministrativo = processoAdministrativo;
            _processoAdministrativoID = processoAdministrativo.ProcessoAdministrativoID;
            return this;
        }

        internal ProcessoAutoInfracaoBuilder ComAutoInfracaoID(int autoInfracaoID)
        {
            _autoInfracaoID = autoInfracaoID;
            return this;
        }

        internal ProcessoAutoInfracaoBuilder ComUsuarioBloqueioDistribuicaoID(int usuarioBloqueioDistribuicaoID)
        {
            this._usuarioBloqueioDistribuicaoID = usuarioBloqueioDistribuicaoID;
            return this;
        }

        internal ProcessoAutoInfracaoBuilder ComAutoInfracao(AutoInfracao autoInfracao)
        {
            _autoInfracao = autoInfracao;
            _autoInfracaoID = autoInfracao.AutoInfracaoID;
            return this;
        }

        internal ProcessoAutoInfracaoBuilder ComEnderecoAutuadoID(int enderecoAutuadoID)
        {
            _enderecoAutuadoID = enderecoAutuadoID;
            return this;
        }

        internal ProcessoAutoInfracaoBuilder ComEnderecoAutuado(EnderecoFiscalizacao endereco)
        {
            _endereco = endereco;
            _enderecoAutuadoID = endereco.EnderecoFiscalizacaoID;
            return this;
        }

        internal ProcessoAutoInfracaoBuilder ComDataAutuacao(DateTime dataAutuacao)
        {
            _dataAutuacao = dataAutuacao;
            return this;
        }

        internal ProcessoAutoInfracaoBuilder ComDataRecebimentoProcesso(DateTime dataRecebimentoProcesso)
        {
            _dataRecebimentoProcesso = dataRecebimentoProcesso;
            return this;
        }

        internal ProcessoAutoInfracaoBuilder ComIrregularidadeFiscalizada(IrregularidadeFiscalizada irregularidadeFiscalizada)
        {
            _irregularidadeFiscalizada = irregularidadeFiscalizada;
            _irregularidadeFiscalizadaID = irregularidadeFiscalizada.IrregularidadeFiscalizadaID;
            return this;
        }

        internal ProcessoAutoInfracaoBuilder ComIrregularidadeFiscalizadaID(int irregularidadeFiscalizadaID)
        {
            _irregularidadeFiscalizadaID = irregularidadeFiscalizadaID;
            return this;
        }

        internal ProcessoAutoInfracaoBuilder ComEmailAutuadoGeracaoProcessoAI(string emailAutuadoGeracaoProcessoAI)
        {
            _emailAutuadoGeracaoProcessoAI = emailAutuadoGeracaoProcessoAI;
            return this;
        }

        internal ProcessoAutoInfracaoBuilder ComFiscalAutuacaoID(int fiscalAutuacaoID)
        {
            _fiscalAutuacaoID = fiscalAutuacaoID;
            return this;
        }

        internal ProcessoAutoInfracaoBuilder ComFiscalAutuacao(PessoaFisica fiscal)
        {
            _fiscal = fiscal;
            _fiscalAutuacaoID = fiscal.PessoaID;
            return this;
        }

        internal ProcessoAutoInfracaoBuilder ComTipoProcessoValorID(ETipoProcessoAutoInfracao tipoProcessoValorID)
        {
            _tipoProcessoValorID = tipoProcessoValorID;
            return this;
        }

        internal ProcessoAutoInfracaoBuilder ComSituacaoValorID(ESituacaoProcessoAutoInfracao situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal ProcessoAutoInfracaoBuilder ComSituacaoAnteriroValorID(ESituacaoProcessoAutoInfracao situacaoAnteriorValorID)
        {
            this.situacaoAnteriorValorID = situacaoAnteriorValorID;
            return this;
        }

        internal ProcessoAutoInfracaoBuilder ComUltimaAcao(EAcaoProcessoAutoInfracao ultimaAcaoValorID)
        {
            _ultimaAcaoValorID = ultimaAcaoValorID;
            return this;
        }

        internal ProcessoAutoInfracaoBuilder ComJustificativa(string justificativa)
        {
            _justificativa = justificativa;
            return this;
        }

        internal ProcessoAutoInfracaoBuilder ComProcessoMotivoID(int processoMotivoID)
        {
            _processoMotivoID = processoMotivoID;
            return this;
        }

        internal ProcessoAutoInfracaoBuilder ComProcessoMotivo(ProcessoMotivo processoMotivo)
        {
            _processoMotivo = processoMotivo;
            _processoMotivoID = processoMotivo.ProcessoMotivoID;
            return this;
        }

        internal ProcessoAutoInfracaoBuilder AdicionarConfissaoDivida(ProcessoAIConfissaoDivida confissao)
        {
            _confissoesDividas.Add(confissao);
            return this;
        }

        internal ProcessoAutoInfracaoBuilder AdicionarJulgamento(ProcessoAIJulgamento processoAIJulgamento)
        {
            _julgamentos.Add(processoAIJulgamento);
            return this;
        }

        internal ProcessoAutoInfracaoBuilder ComProcessoAIInstanciaJulgadoraID(int processoAIInstanciaJulgadoraID)
        {
            _processoAIInstanciaJulgadoraID = processoAIInstanciaJulgadoraID;
            return this;
        }

        internal ProcessoAutoInfracaoBuilder ComProcessoAIInstanciaJulgadora(ProcessoAIInstanciaJulgadora processoAIInstanciaJulgadora)
        {
            _processoAIInstanciaJulgadora = processoAIInstanciaJulgadora;
            _processoAIInstanciaJulgadoraID = processoAIInstanciaJulgadora.ProcessoAIInstanciaJulgadoraID;
            return this;
        }

        internal ProcessoAutoInfracaoBuilder ComBloqueioDeEmissaoDeCertidao()
        {
            _bloquearEmissaoDeCertidao = true;
            return this;
        }

        internal ProcessoAutoInfracaoBuilder ComProcessoAIJulgamentoValidoID(int processoAIJulgamentoValidoID)
        {
            _processoAIJulgamentoValidoID = processoAIJulgamentoValidoID;
            return this;
        }

        internal ProcessoAutoInfracaoBuilder ComProcessoAIJulgamentoValido(ProcessoAIJulgamento processoAIJulgamentoValido)
        {
            _processoAIJulgamentoValido = processoAIJulgamentoValido;
            _processoAIJulgamentoValidoID = processoAIJulgamentoValido.ProcessoAIJulgamentoID;
            return this;
        }

        internal ProcessoAutoInfracaoBuilder ComModalidade(EModalidadeCurso modalidadeValorID)
        {
            _modalidadeValorID = modalidadeValorID;
            return this;
        }

        internal ProcessoAutoInfracaoBuilder ComJustificativaModalidade(string justificativaModalidade)
        {
            _justificativaModalidade = justificativaModalidade;
            return this;
        }

        internal ProcessoAutoInfracaoBuilder ComProcessoMotivoModalidadeID(int processoMotivoModalidadeID)
        {
            _processoMotivoModalidadeID = processoMotivoModalidadeID;
            return this;
        }

        internal ProcessoAutoInfracaoBuilder ComProcessoMotivoModalidade(ProcessoMotivo processoMotivoModalidade)
        {
            _processoMotivoModalidade = processoMotivoModalidade;
            _processoMotivoModalidadeID = processoMotivoModalidade.ProcessoMotivoID;
            return this;
        }

        internal ProcessoAutoInfracaoBuilder ComAnalistaRelatorDiligenciaImpedimentoPessoaID(int analistaRelatorDiligenciaImpedimentoPessoaID)
        {
            _analistaRelatorDiligenciaImpedimentoPessoaID = analistaRelatorDiligenciaImpedimentoPessoaID;
            return this;
        }

        internal ProcessoAutoInfracaoBuilder ComAnalistaRelatorDiligenciaImpedimentoPessoa(Pessoa analistaRelatorDiligenciaImpedimento)
        {
            _analistaRelatorDiligenciaImpedimento = analistaRelatorDiligenciaImpedimento;
            _analistaRelatorDiligenciaImpedimentoPessoaID = analistaRelatorDiligenciaImpedimento.PessoaID;
            return this;
        }

        internal ProcessoAutoInfracaoBuilder ComTipoDiligenciaImpedimento(ETipoDiligenciaImpedimentoProcessoAutoInfracao tipoDiligenciaImpedimentoValorID)
        {
            _tipoDiligenciaImpedimentoValorID = tipoDiligenciaImpedimentoValorID;
            return this;
        }

        internal ProcessoAutoInfracao Criar()
        {
            return new ProcessoAutoInfracao
            {
                ProcessoAutoInfracaoID = _processoAutoInfracaoID,
                ProcessoAdministrativoID = _processoAdministrativoID,
                ProcessoAdministrativo = _processoAdministrativo,
                BloquearEmissaoDeCertidao = _bloquearEmissaoDeCertidao,
                AutoInfracaoID = _autoInfracaoID,
                EnderecoAutuadoID = _enderecoAutuadoID,
                DataAutuacao = _dataAutuacao,
                DataRecebimentoProcesso = _dataRecebimentoProcesso,
                IrregularidadeFiscalizada = _irregularidadeFiscalizada,
                IrregularidadeFiscalizadaID = _irregularidadeFiscalizadaID,
                FiscalAutuacaoID = _fiscalAutuacaoID,
                TipoProcessoValorID = _tipoProcessoValorID,
                SituacaoValorID = _situacaoValorID,
                EmailAutuadoGeracaoProcessoAI = _emailAutuadoGeracaoProcessoAI,
                Endereco = _endereco,
                AutoInfracao = _autoInfracao,
                Fiscal = _fiscal,
                Justificativa = _justificativa,
                ProcessoAIInstanciaJulgadora = _processoAIInstanciaJulgadora,
                ProcessoAIInstanciaJulgadoraID = _processoAIInstanciaJulgadoraID,
                ProcessoMotivo = _processoMotivo,
                ProcessoMotivoID = _processoMotivoID,
                UltimaAcaoValorID = _ultimaAcaoValorID,
                ConfissoesDeDivida = _confissoesDividas,
                UsuarioBloqueioDistribuicaoID = _usuarioBloqueioDistribuicaoID,
                Julgamentos = _julgamentos,
                ProcessoAIJulgamentoValido = _processoAIJulgamentoValido,
                ProcessoAIJulgamentoValidoID = _processoAIJulgamentoValidoID,
                ModalidadeValorID = _modalidadeValorID,
                ProcessoMotivoModalidadeID = _processoMotivoModalidadeID,
                ProcessoMotivoModalidade = _processoMotivoModalidade,
                JustificativaModalidade = _justificativaModalidade,
                AnalistaRelatorDiligenciaImpedimento = _analistaRelatorDiligenciaImpedimento,
                AnalistaRelatorDiligenciaImpedimentoPessoaID = _analistaRelatorDiligenciaImpedimentoPessoaID,
                TipoDiligenciaImpedimentoValorID = _tipoDiligenciaImpedimentoValorID,
                SituacaoAnteriorValorID = situacaoAnteriorValorID
            };
        }
    }
}