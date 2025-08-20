namespace Test.Logic.Builders.DividaAtiva
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Processo.Administrativo;
    using Domain.Logic.ConstantTypes.Processo.AutoInfracao;
    using Domain.Logic.Entities.DividaAtiva;
    using Domain.Logic.Entities.Fiscalizacao;
    using Domain.Logic.Entities.Processo.AutoInfracao;
    using System;

    internal class DividaAtivaAIBuilder
    {
        private int _dividaAtivaID;
        private int _enderecoAutuadoID;
        private DateTime _dataAutuacao;
        private decimal _valorOriginal;
        private decimal _valorDevido;
        private int _irregularidadeFiscalizadaID;
        private ESituacaoPenalidadeDividaAtiva _situacaoPenalidadeValorID;
        private string _numeroAR;
        private DateTime? _dataRecebimentoAR;
        private DateTime? _dataPublicacaoDiarioOficial;
        private ETipoPublicacaoDiarioOficial? _tipoPublicacaoDiarioOficialValorID;
        private DateTime _dataTermoInicial;
        private DateTime _dataInicioJuros;
        private DateTime _dataPrescricao;
        private ESituacaoDividaAtivaAI _situacaoValorID;
        private ETipoProcessoAutoInfracao _tipoProcessoValorID;
        private int _processoAIInstanciaJulgadoraID;
        private string _resumo;
        private DividaAtiva _dividaAtiva;
        private ProcessoAIInstanciaJulgadora _processoAIInstanciaJulgadora;
        private EnderecoFiscalizacao _enderecoAutuado;
        private IrregularidadeFiscalizada _irregularidadeFiscalizada;

        internal static DividaAtivaAIBuilder CriarUmaNovaDividaAtivaAI()
        {
            return new DividaAtivaAIBuilder();
        }

        internal DividaAtivaAIBuilder ComDividaAtivaID(int dividaAtivaID)
        {
            _dividaAtivaID = dividaAtivaID;
            return this;
        }

        internal DividaAtivaAIBuilder ComDividaAtiva(DividaAtiva dividaAtiva)
        {
            _dividaAtiva = dividaAtiva;
            _dividaAtivaID = dividaAtiva.DividaAtivaID;
            return this;
        }

        internal DividaAtivaAIBuilder ComEnderecoAutuadoID(int enderecoAutuadoID)
        {
            _enderecoAutuadoID = enderecoAutuadoID;
            return this;
        }

        internal DividaAtivaAIBuilder ComEnderecoAutuado(EnderecoFiscalizacao enderecoAutuado)
        {
            _enderecoAutuado = enderecoAutuado;
            _enderecoAutuadoID = enderecoAutuado.EnderecoFiscalizacaoID;
            return this;
        }

        internal DividaAtivaAIBuilder ComDataAutuacao(DateTime dataAutuacao)
        {
            _dataAutuacao = dataAutuacao;
            return this;
        }

        internal DividaAtivaAIBuilder ComValorOriginal(decimal valorOriginal)
        {
            _valorOriginal = valorOriginal;
            return this;
        }

        internal DividaAtivaAIBuilder ComValorDevido(decimal valorDevido)
        {
            _valorDevido = valorDevido;
            return this;
        }

        internal DividaAtivaAIBuilder ComIrregularidadeFiscalizadaID(int irregularidadeFiscalizadaID)
        {
            _irregularidadeFiscalizadaID = irregularidadeFiscalizadaID;
            return this;
        }

        internal DividaAtivaAIBuilder ComIrregularidadeFiscalizada(IrregularidadeFiscalizada irregularidadeFiscalizada)
        {
            _irregularidadeFiscalizada = irregularidadeFiscalizada;
            _irregularidadeFiscalizadaID = irregularidadeFiscalizada.IrregularidadeFiscalizadaID;
            return this;
        }

        internal DividaAtivaAIBuilder ComSituacaoPenalidade(ESituacaoPenalidadeDividaAtiva situacaoPenalidadeValorID)
        {
            _situacaoPenalidadeValorID = situacaoPenalidadeValorID;
            return this;
        }

        internal DividaAtivaAIBuilder ComNumeroAR(string numeroAR)
        {
            _numeroAR = numeroAR;
            return this;
        }

        internal DividaAtivaAIBuilder ComDataRecebimentoAR(DateTime dataRecebimentoAR)
        {
            _dataRecebimentoAR = dataRecebimentoAR;
            return this;
        }

        internal DividaAtivaAIBuilder ComDataPublicacaoDiarioOficial(DateTime dataPublicacaoDiarioOficial)
        {
            _dataPublicacaoDiarioOficial = dataPublicacaoDiarioOficial;
            return this;
        }

        internal DividaAtivaAIBuilder ComTipoPublicacaoDiarioOficial(ETipoPublicacaoDiarioOficial tipoPublicacaoDiarioOficialValorID)
        {
            _tipoPublicacaoDiarioOficialValorID = tipoPublicacaoDiarioOficialValorID;
            return this;
        }

        internal DividaAtivaAIBuilder ComDataTermoInicial(DateTime dataTermoInicial)
        {
            _dataTermoInicial = dataTermoInicial;
            return this;
        }

        internal DividaAtivaAIBuilder ComDataInicioJuros(DateTime dataInicioJuros)
        {
            _dataInicioJuros = dataInicioJuros;
            return this;
        }

        internal DividaAtivaAIBuilder ComDataPrescricao(DateTime dataPrescricao)
        {
            _dataPrescricao = dataPrescricao;
            return this;
        }

        internal DividaAtivaAIBuilder ComSituacao(ESituacaoDividaAtivaAI situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal DividaAtivaAIBuilder ComTipoProcesso(ETipoProcessoAutoInfracao tipoProcessoValorID)
        {
            _tipoProcessoValorID = tipoProcessoValorID;
            return this;
        }

        internal DividaAtivaAIBuilder ComProcessoAIInstanciaJulgadoraID(int processoAIInstanciaJulgadoraID)
        {
            _processoAIInstanciaJulgadoraID = processoAIInstanciaJulgadoraID;
            return this;
        }

        internal DividaAtivaAIBuilder ComProcessoAIInstanciaJulgadora(ProcessoAIInstanciaJulgadora processoAIInstanciaJulgadora)
        {
            _processoAIInstanciaJulgadora = processoAIInstanciaJulgadora;
            _processoAIInstanciaJulgadoraID = processoAIInstanciaJulgadora.ProcessoAIInstanciaJulgadoraID;
            return this;
        }

        internal DividaAtivaAIBuilder ComResumo(string resumo)
        {
            _resumo = resumo;
            return this;
        }

        internal DividaAtivaAI Criar()
        {
            return new DividaAtivaAI
            {
                DividaAtiva = _dividaAtiva,
                DividaAtivaID = _dividaAtivaID,
                EnderecoAutuado = _enderecoAutuado,
                DataAutuacao = _dataAutuacao,
                DataPrescricao = _dataPrescricao,
                DataPublicacaoDiarioOficial = _dataPublicacaoDiarioOficial,
                DataRecebimentoAR = _dataRecebimentoAR,
                DataTermoInicial = _dataTermoInicial,
                DataInicioJuros = _dataInicioJuros,
                EnderecoAutuadoID = _enderecoAutuadoID,
                IrregularidadeFiscalizada = _irregularidadeFiscalizada,
                IrregularidadeFiscalizadaID = _irregularidadeFiscalizadaID,
                NumeroAR = _numeroAR,
                SituacaoPenalidadeValorID = _situacaoPenalidadeValorID,
                ValorDevido = _valorDevido,
                ValorOriginal = _valorOriginal,
                SituacaoValorID = _situacaoValorID,
                TipoPublicacaoDiarioOficialValorID = _tipoPublicacaoDiarioOficialValorID,
                ProcessoAIInstanciaJulgadoraID = _processoAIInstanciaJulgadoraID,
                ProcessoAIInstanciaJulgadora = _processoAIInstanciaJulgadora,
                TipoProcessoValorID = _tipoProcessoValorID,
                Resumo = _resumo
            };
        }
    }
}