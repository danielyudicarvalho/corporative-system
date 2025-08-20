namespace Test.Logic.Builders.DividaAtiva
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.DividaAtiva;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro.Judicial;
    using Domain.Logic.Entities.DividaAtiva;
    using Domain.Logic.Entities.DividaAtiva.Executiva;
    using Domain.Logic.Entities.DividaAtiva.Executiva.Acompanhamento;
    using Domain.Logic.Entities.DividaAtiva.MemoriaCalculo;
    using Domain.Logic.Entities.Processo.Administrativo;
    using Domain.Logic.Entities.Processo.Administrativo.Documento;
    using System;
    using System.Collections.Generic;

    internal class DividaAtivaCobrancaExecucaoFiscalBuilder
    {
        private int _dividaAtivaCobrancaExecucaoFiscalID;
        private int? _processoAdministrativoID;
        private int? _dividaAtivaMemoriaCalculoID;
        private string _numeroProcessoJudicial;
        private DateTime? _dataDistribuicao;
        private DateTime? dataPeticao;
        private int? _orgaoJulgadorID;
        private int? _processoAdmDocumentoPeticaoID;
        private int? _ultimaMemoriaCalculoPagamentoID;
        private ETipoProcessoDividaAtiva? _tipoProcessoValorID;
        private ESituacaoDividaAtivaExecutiva _situacaoValorID;
        private int _usuarioCadastroID;
        private DateTime _dataCadastro;
        private OrgaoJulgador _orgaoJulgador;
        private DividaAtivaCobranca _dividaAtivaCobranca;
        private Usuario _usuarioCadastro;
        private ProcessoAdministrativo _processoAdministrativo;
        private DividaAtivaMemoriaCalculo _memoriaCalculo;
        private ProcessoAdmDocumento _documentoPeticao;
        private DividaAtivaCobrancaExecFiscMemoriaPag _ultimaMemoriaCalculoPagamento;

        private DividaAtivaMemoriaCalculo memoriaCalculoAcao; 
        private readonly List<DividaAtivaCertidao> _certidoesDividaAtiva = new List<DividaAtivaCertidao>();
        private readonly List<DividaAtivaCobrancaExecucaoFiscalMovimento> _movimentos = new List<DividaAtivaCobrancaExecucaoFiscalMovimento>();
        private readonly List<DividaAtivaCobrancaExecucaoFiscalMemoriaCalculo> _memoriasDeCalculo = new List<DividaAtivaCobrancaExecucaoFiscalMemoriaCalculo>();
        private readonly List<DividaAtivaCobrancaExecFiscMemoriaPag> _memoriasDeCalculoPagamento = new List<DividaAtivaCobrancaExecFiscMemoriaPag>();
        private readonly List<DividaAtivaExecucaoFiscalAcompanhamento> _acompanhamentos = new List<DividaAtivaExecucaoFiscalAcompanhamento>();

        internal static DividaAtivaCobrancaExecucaoFiscalBuilder CriarUmaNovaDividaAtivaCobrancaExecucaoFiscal()
        {
            return new DividaAtivaCobrancaExecucaoFiscalBuilder();
        }

        internal DividaAtivaCobrancaExecucaoFiscalBuilder ComDividaAtivaCobrancaExecucaoFiscalID(int dividaAtivaCobrancaExecucaoFiscalID)
        {
            _dividaAtivaCobrancaExecucaoFiscalID = dividaAtivaCobrancaExecucaoFiscalID;
            return this;
        }

        internal DividaAtivaCobrancaExecucaoFiscalBuilder ComOrgaoJulgador(OrgaoJulgador orgaoJulgador)
        {
            _orgaoJulgador = orgaoJulgador;
            _orgaoJulgadorID = orgaoJulgador.OrgaoJulgadorID;
            return this;
        }

        internal DividaAtivaCobrancaExecucaoFiscalBuilder ComDividaAtivaCobranca(DividaAtivaCobranca dividaAtivaCobranca)
        {
            _dividaAtivaCobranca = dividaAtivaCobranca;
            return this;
        }

        internal DividaAtivaCobrancaExecucaoFiscalBuilder ComUsuarioCadastro(Usuario usuarioCadastro)
        {
            _usuarioCadastro = usuarioCadastro;
            _usuarioCadastroID = usuarioCadastro.UsuarioID;
            return this;
        }

        internal DividaAtivaCobrancaExecucaoFiscalBuilder ComProcessoAdministrativo(ProcessoAdministrativo processoAdministrativo)
        {
            _processoAdministrativo = processoAdministrativo;
            _processoAdministrativoID = processoAdministrativo.ProcessoAdministrativoID;
            return this;
        }

        internal DividaAtivaCobrancaExecucaoFiscalBuilder ComDividaAtivaMemoriaCalculo(DividaAtivaMemoriaCalculo memoriaCalculo)
        {
            _memoriaCalculo = memoriaCalculo;
            _dividaAtivaMemoriaCalculoID = memoriaCalculo.DividaAtivaMemoriaCalculoID;
            return this;
        }

        internal DividaAtivaCobrancaExecucaoFiscalBuilder ComDividaAtivaMemoriaCalculoAcao(DividaAtivaMemoriaCalculo memoriaCalculoAcao)
        {
            this.memoriaCalculoAcao = memoriaCalculoAcao;
            return this;
        }

        internal DividaAtivaCobrancaExecucaoFiscalBuilder ComTipoProcesso(ETipoProcessoDividaAtiva tipoProcessoValorID)
        {
            _tipoProcessoValorID = tipoProcessoValorID;
            return this;
        }

        internal DividaAtivaCobrancaExecucaoFiscalBuilder ComSituacao(ESituacaoDividaAtivaExecutiva situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal DividaAtivaCobrancaExecucaoFiscalBuilder ComDividaAtivaMemoriaCalculoID(int dividaAtivaMemoriaCalculoID)
        {
            _dividaAtivaMemoriaCalculoID = dividaAtivaMemoriaCalculoID;
            return this;
        }

        internal DividaAtivaCobrancaExecucaoFiscalBuilder ComProcessoAdministrativoID(int processoAdministrativoID)
        {
            _processoAdministrativoID = processoAdministrativoID;
            return this;
        }

        internal DividaAtivaCobrancaExecucaoFiscalBuilder ComNumeroProcessoJudicial(string numeroProcessoJudicial)
        {
            _numeroProcessoJudicial = numeroProcessoJudicial;
            return this;
        }

        internal DividaAtivaCobrancaExecucaoFiscalBuilder ComDataDistribuicao(DateTime dataDistribuicao)
        {
            _dataDistribuicao = dataDistribuicao;
            return this;
        }

        internal DividaAtivaCobrancaExecucaoFiscalBuilder ComOrgaoJulgadorID(int orgaoJulgadorID)
        {
            _orgaoJulgadorID = orgaoJulgadorID;
            return this;
        }

        internal DividaAtivaCobrancaExecucaoFiscalBuilder ComUltimaMemoriaCalculoPagamentoID(int ultimaMemoriaCalculoPagamentoID)
        {
            _ultimaMemoriaCalculoPagamentoID = ultimaMemoriaCalculoPagamentoID;
            return this;
        }

        internal DividaAtivaCobrancaExecucaoFiscalBuilder ComUltimaMemoriaCalculoPagamento(DividaAtivaCobrancaExecFiscMemoriaPag ultimaMemoriaCalculoPagamento)
        {
            _ultimaMemoriaCalculoPagamento = ultimaMemoriaCalculoPagamento;
            _ultimaMemoriaCalculoPagamentoID = ultimaMemoriaCalculoPagamento.DividaAtivaCobrancaExecFiscMemoriaPagID;
            return this;
        }

        internal DividaAtivaCobrancaExecucaoFiscalBuilder ComProcessoAdmDocumentoPeticaoID(int processoAdmDocumentoPeticaoID)
        {
            _processoAdmDocumentoPeticaoID = processoAdmDocumentoPeticaoID;
            return this;
        }

        internal DividaAtivaCobrancaExecucaoFiscalBuilder ComDataPeticao(DateTime dataPeticao)
        {
            this.dataPeticao = dataPeticao;
            return this;
        }

        internal DividaAtivaCobrancaExecucaoFiscalBuilder ComDocumentoPeticao(ProcessoAdmDocumento documentoPeticao)
        {
            _documentoPeticao = documentoPeticao;
            _processoAdmDocumentoPeticaoID = documentoPeticao.ProcessoAdmDocumentoID;
            return this;
        }

        internal DividaAtivaCobrancaExecucaoFiscalBuilder ComSituacaoValorID(ESituacaoDividaAtivaExecutiva situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal DividaAtivaCobrancaExecucaoFiscalBuilder ComUsuarioCadastroID(int usuarioCadastroID)
        {
            _usuarioCadastroID = usuarioCadastroID;
            return this;
        }

        internal DividaAtivaCobrancaExecucaoFiscalBuilder ComDataCadastro(DateTime dataCadastro)
        {
            _dataCadastro = dataCadastro;
            return this;
        }

        internal DividaAtivaCobrancaExecucaoFiscalBuilder AdicionarMemoriaCalculo(DividaAtivaCobrancaExecucaoFiscalMemoriaCalculo memoriaCalculo)
        {
            _memoriasDeCalculo.Add(memoriaCalculo);
            return this;
        }

        internal DividaAtivaCobrancaExecucaoFiscalBuilder AdicionarMemoriaCalculoPagamento(DividaAtivaCobrancaExecFiscMemoriaPag memoriaCalculoPagamento)
        {
            _memoriasDeCalculoPagamento.Add(memoriaCalculoPagamento);
            return this;
        }

        internal DividaAtivaCobrancaExecucaoFiscalBuilder AdicionarCertidao(DividaAtivaCertidao certidao)
        {
            _certidoesDividaAtiva.Add(certidao);
            return this;
        }

        internal DividaAtivaCobrancaExecucaoFiscalBuilder AdicionarMovimento(DividaAtivaCobrancaExecucaoFiscalMovimento movimento)
        {
            _movimentos.Add(movimento);
            return this;
        }

        internal DividaAtivaCobrancaExecucaoFiscalBuilder AdicionarAcompanhamento(DividaAtivaExecucaoFiscalAcompanhamento acompanhamento)
        {
            _acompanhamentos.Add(acompanhamento);
            return this;
        }

        internal DividaAtivaCobrancaExecucaoFiscal Criar()
        {
            return new DividaAtivaCobrancaExecucaoFiscal
            {
                DividaAtivaCobrancaExecucaoFiscalID = _dividaAtivaCobrancaExecucaoFiscalID,
                ProcessoAdministrativoID = _processoAdministrativoID,
                DividaAtivaMemoriaCalculoID = _dividaAtivaMemoriaCalculoID,
                NumeroProcessoJudicial = _numeroProcessoJudicial,
                DataDistribuicao = _dataDistribuicao,
                OrgaoJulgadorID = _orgaoJulgadorID,
                UsuarioCadastroID = _usuarioCadastroID,
                DataCadastro = _dataCadastro,
                DataPeticao = dataPeticao,
                MemoriaCalculo = _memoriaCalculo,
                CertidoesDividaAtiva = _certidoesDividaAtiva,
                DividaAtivaCobranca = _dividaAtivaCobranca,
                MemoriasDeCalculo = _memoriasDeCalculo,
                Movimentos = _movimentos,
                OrgaoJulgador = _orgaoJulgador,
                ProcessoAdministrativo = _processoAdministrativo,
                SituacaoValorID = _situacaoValorID,
                TipoProcessoValorID = _tipoProcessoValorID,
                UsuarioCadastro = _usuarioCadastro,
                ProcessoAdmDocumentoPeticaoID = _processoAdmDocumentoPeticaoID,
                DocumentoPeticao = _documentoPeticao,
                MemoriasDeCalculoPagamento = _memoriasDeCalculoPagamento,
                UltimaMemoriaCalculoPagamento = _ultimaMemoriaCalculoPagamento,
                UltimaMemoriaCalculoPagamentoID = _ultimaMemoriaCalculoPagamentoID,
                Acompanhamentos = _acompanhamentos
            };
        }
    }
}