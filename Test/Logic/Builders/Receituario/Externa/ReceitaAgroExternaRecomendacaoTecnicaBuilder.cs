namespace Test.Logic.Builders.Receituario.Externa
{
    using Domain.Logic.Entities.Receituario.Externa;

    internal class ReceitaAgroExternaRecomendacaoTecnicaBuilder
    {
        private int _receitaAgroExternaRecomendacaoTecnicaID;
        private int _receitaAgroExternaID;
        private int _diagnosticoIDIAGRO;
        private string _nomePopularDiagnostico;
        private int _produtoIDIAGRO;
        private decimal _areaTratar;
        private decimal _dose;
        private int _unidadeMedidaDoseID;
        private short _intervaloSeguranca;
        private decimal _quantidadeTotal;
        private int _unidadeMedidaTotalID;
        private decimal _volumeCalda;
        private int _unidadeMedidaVolumeCaldaID;
        private int _modalidadeIDIAGRO;
        private short _numeroAplicacao;
        private string _epocaAplicacao;
        private string _observacao;
        private int _classeAgronomicaIDIAGRO;
        private string _instrucoesAplicacaoAerea;
        private ReceitaAgroExterna _receitaAgroExterna;

        internal static ReceitaAgroExternaRecomendacaoTecnicaBuilder CriarUmaNovaReceitaAgroExternaRecomendacaoTecnica()
        {
            return new ReceitaAgroExternaRecomendacaoTecnicaBuilder();
        }

        internal ReceitaAgroExternaRecomendacaoTecnicaBuilder ComReceitaAgroExternaRecomendacaoTecnicaID(int receitaAgroExternaRecomendacaoTecnicaID)
        {
            _receitaAgroExternaRecomendacaoTecnicaID = receitaAgroExternaRecomendacaoTecnicaID;
            return this;
        }

        internal ReceitaAgroExternaRecomendacaoTecnicaBuilder ComReceitaAgroExternaID(int receitaAgroExternaID)
        {
            _receitaAgroExternaID = receitaAgroExternaID;
            return this;
        }

        internal ReceitaAgroExternaRecomendacaoTecnicaBuilder ComReceitaAgroExterna(ReceitaAgroExterna receitaAgroExterna)
        {
            _receitaAgroExterna = receitaAgroExterna;
            _receitaAgroExternaID = receitaAgroExterna.ReceitaAgroExternaID;
            return this;
        }

        internal ReceitaAgroExternaRecomendacaoTecnicaBuilder ComDiagnosticoIDIAGRO(int diagnosticoIDIAGRO)
        {
            _diagnosticoIDIAGRO = diagnosticoIDIAGRO;
            return this;
        }

        internal ReceitaAgroExternaRecomendacaoTecnicaBuilder ComNomePopularDiagnostico(string nomePopularDiagnostico)
        {
            _nomePopularDiagnostico = nomePopularDiagnostico;
            return this;
        }

        internal ReceitaAgroExternaRecomendacaoTecnicaBuilder ComProdutoIDIAGRO(int produtoIDIAGRO)
        {
            _produtoIDIAGRO = produtoIDIAGRO;
            return this;
        }

        internal ReceitaAgroExternaRecomendacaoTecnicaBuilder ComAreaTratar(decimal areaTratar)
        {
            _areaTratar = areaTratar;
            return this;
        }

        internal ReceitaAgroExternaRecomendacaoTecnicaBuilder ComDose(decimal dose)
        {
            _dose = dose;
            return this;
        }

        internal ReceitaAgroExternaRecomendacaoTecnicaBuilder ComUnidadeMedidaDoseID(int unidadeMedidaDoseID)
        {
            _unidadeMedidaDoseID = unidadeMedidaDoseID;
            return this;
        }

        internal ReceitaAgroExternaRecomendacaoTecnicaBuilder ComIntervaloSeguranca(short intervaloSeguranca)
        {
            _intervaloSeguranca = intervaloSeguranca;
            return this;
        }

        internal ReceitaAgroExternaRecomendacaoTecnicaBuilder ComQuantidadeTotal(decimal quantidadeTotal)
        {
            _quantidadeTotal = quantidadeTotal;
            return this;
        }

        internal ReceitaAgroExternaRecomendacaoTecnicaBuilder ComUnidadeMedidaTotalID(int unidadeMedidaTotalID)
        {
            _unidadeMedidaTotalID = unidadeMedidaTotalID;
            return this;
        }

        internal ReceitaAgroExternaRecomendacaoTecnicaBuilder ComVolumeCalda(decimal volumeCalda)
        {
            _volumeCalda = volumeCalda;
            return this;
        }

        internal ReceitaAgroExternaRecomendacaoTecnicaBuilder ComUnidadeMedidaVolumeCaldaID(int unidadeMedidaVolumeCaldaID)
        {
            _unidadeMedidaVolumeCaldaID = unidadeMedidaVolumeCaldaID;
            return this;
        }

        internal ReceitaAgroExternaRecomendacaoTecnicaBuilder ComModalidadeIDIAGRO(int modalidadeIDIAGRO)
        {
            _modalidadeIDIAGRO = modalidadeIDIAGRO;
            return this;
        }

        internal ReceitaAgroExternaRecomendacaoTecnicaBuilder ComNumeroAplicacao(short numeroAplicacao)
        {
            _numeroAplicacao = numeroAplicacao;
            return this;
        }

        internal ReceitaAgroExternaRecomendacaoTecnicaBuilder ComEpocaAplicacao(string epocaAplicacao)
        {
            _epocaAplicacao = epocaAplicacao;
            return this;
        }

        internal ReceitaAgroExternaRecomendacaoTecnicaBuilder ComObservacao(string observacao)
        {
            _observacao = observacao;
            return this;
        }

        internal ReceitaAgroExternaRecomendacaoTecnicaBuilder ComClasseAgronomicaIDIAGRO(int classeAgronomicaIDIAGRO)
        {
            _classeAgronomicaIDIAGRO = classeAgronomicaIDIAGRO;
            return this;
        }

        internal ReceitaAgroExternaRecomendacaoTecnicaBuilder ComInstrucoesAplicacaoAerea(string instrucoesAplicacaoAerea)
        {
            _instrucoesAplicacaoAerea = instrucoesAplicacaoAerea;
            return this;
        }

        internal ReceitaAgroExternaRecomendacaoTecnica Criar()
        {
            return new ReceitaAgroExternaRecomendacaoTecnica
            {
                AreaTratar = _areaTratar,
                ClasseAgronomicaIDIAGRO = _classeAgronomicaIDIAGRO,
                DiagnosticoIDIAGRO = _diagnosticoIDIAGRO,
                Dose = _dose,
                EpocaAplicacao = _epocaAplicacao,
                InstrucoesAplicacaoAerea = _instrucoesAplicacaoAerea,
                IntervaloSeguranca = _intervaloSeguranca,
                ModalidadeIDIAGRO = _modalidadeIDIAGRO,
                NomePopularDiagnostico = _nomePopularDiagnostico,
                NumeroAplicacao = _numeroAplicacao,
                Observacao = _observacao,
                ProdutoIDIAGRO = _produtoIDIAGRO,
                QuantidadeTotal = _quantidadeTotal,
                ReceitaAgroExterna = _receitaAgroExterna,
                ReceitaAgroExternaID = _receitaAgroExternaID,
                ReceitaAgroExternaRecomendacaoTecnicaID = _receitaAgroExternaRecomendacaoTecnicaID,
                UnidadeMedidaDoseID = _unidadeMedidaDoseID,
                UnidadeMedidaTotalID = _unidadeMedidaTotalID,
                UnidadeMedidaVolumeCaldaID = _unidadeMedidaVolumeCaldaID,
                VolumeCalda = _volumeCalda
            };
        }
    }
}