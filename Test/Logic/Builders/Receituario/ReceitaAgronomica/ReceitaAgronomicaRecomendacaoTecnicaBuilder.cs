namespace Test.Logic.Builders.Receituario.ReceitaAgronomica
{
    using Domain.Logic.Entities.Receituario;
    internal class ReceitaAgronomicaRecomendacaoTecnicaBuilder
    {
        private int receitaAgronomicaID;
        private int? diagnosticoIDIAGRO;
        private string diagnosticoDescricao;
        private int? produtoIDIAGRO;
        private string produtoDescricao;
        private int? classeAgronomicaIDIAGRO;
        private string classeAgronomicaDescricao;
        private int? classeToxicologicaIDIAGRO;
        private string classeToxicologicaDescricao;
        private int? modalidadeIDIAGRO;
        private string modalidadeDescricao;
        private decimal areaTratar;
        private short numeroAplicacao;
        private string epocaAplicacao;
        private decimal quantidadeTotal;
        private short intervaloSeguranca;
        private string observacao;
        private decimal dose;
        private decimal volumeCalda;
        private string nomePopularDiagnostico;
        private string instrucoesAplicacaoAerea;
        private int unidadeMedidaDoseID;
        private int unidadeMedidaVolumeCaladaID;
        private int? unidadeMedidaTotalID;


        internal static ReceitaAgronomicaRecomendacaoTecnicaBuilder CriarUmaNovaReceitaAgronomicaRecomendacaoTecnicaBuilder()
        {
            return new ReceitaAgronomicaRecomendacaoTecnicaBuilder();
        }

        internal ReceitaAgronomicaRecomendacaoTecnicaBuilder ComReceitaAgronomicaID(int receitaAgronomicaID)
        {
            this.receitaAgronomicaID = receitaAgronomicaID;
            return this;
        }


        internal ReceitaAgronomicaRecomendacaoTecnicaBuilder ComProdutoIDIAGRO(int produtoIDIAGRO)
        {
            this.produtoIDIAGRO = produtoIDIAGRO;
            return this;
        }

        internal ReceitaAgronomicaRecomendacaoTecnicaBuilder ComProdutoDescricao(string produtoDescricao)
        {
            this.produtoDescricao = produtoDescricao;
            return this;
        }

        internal ReceitaAgronomicaRecomendacaoTecnicaBuilder ComDiagnosticoIDIAGRO(int diagnosticoIDIAGRO)
        {
            this.diagnosticoIDIAGRO = diagnosticoIDIAGRO;
            return this;
        }

        internal ReceitaAgronomicaRecomendacaoTecnicaBuilder ComDiagnosticoDescricao(string diagnosticoDescricao)
        {
            this.diagnosticoDescricao = diagnosticoDescricao;
            return this;
        }

        internal ReceitaAgronomicaRecomendacaoTecnicaBuilder ComAreaTratar(decimal areaTratar)
        {
            this.areaTratar = areaTratar;
            return this;
        }

        internal ReceitaAgronomicaRecomendacaoTecnicaBuilder ComClasseAgronomicaIDIAGRO(int classeAgronomicaIDIAGRO)
        {
            this.classeAgronomicaIDIAGRO = classeAgronomicaIDIAGRO;
            return this;
        }

        internal ReceitaAgronomicaRecomendacaoTecnicaBuilder ComClasseAgronomicaDescricao(string classeAgronomicaDescricao)
        {
            this.classeAgronomicaDescricao = classeAgronomicaDescricao;
            return this;
        }

        internal ReceitaAgronomicaRecomendacaoTecnicaBuilder ComClasseToxicologicaDescricao(string classeToxicologicaDescricao)
        {
            this.classeToxicologicaDescricao = classeToxicologicaDescricao;
            return this;
        }

        internal ReceitaAgronomicaRecomendacaoTecnicaBuilder ComClasseToxicologicaIDIAGRO(int classeToxicologicaIDIAGRO)
        {
            this.classeToxicologicaIDIAGRO = classeToxicologicaIDIAGRO;
            return this;
        }

        internal ReceitaAgronomicaRecomendacaoTecnicaBuilder ComModalidadeIDIAGRO(int modalidadeIDIAGRO)
        {
            this.modalidadeIDIAGRO = modalidadeIDIAGRO;
            return this;
        }

        internal ReceitaAgronomicaRecomendacaoTecnicaBuilder ComModalidadeDescricao(string modalidadeDescricao)
        {
            this.modalidadeDescricao = modalidadeDescricao;
            return this;
        }

        internal ReceitaAgronomicaRecomendacaoTecnicaBuilder ComNumeroAplicacao(short numeroAplicacao)
        {
            this.numeroAplicacao = numeroAplicacao;
            return this;
        }

        internal ReceitaAgronomicaRecomendacaoTecnicaBuilder ComEpocaAplicacao(string epocaAplicacao)
        {
            this.epocaAplicacao = epocaAplicacao;
            return this;
        }

        internal ReceitaAgronomicaRecomendacaoTecnicaBuilder ComQuantidadeTotal(decimal quantidadeTotal)
        {
            this.quantidadeTotal = quantidadeTotal;
            return this;
        }

        internal ReceitaAgronomicaRecomendacaoTecnicaBuilder ComUnidadeMedidaTotalID(int unidadeMedidaTotalID)
        {
            this.unidadeMedidaTotalID = unidadeMedidaTotalID;
            return this;
        }

        internal ReceitaAgronomicaRecomendacaoTecnicaBuilder ComIntervaloSeguranca(short intervaloSeguranca)
        {
            this.intervaloSeguranca = intervaloSeguranca;
            return this;
        }

        internal ReceitaAgronomicaRecomendacaoTecnicaBuilder ComObservacao(string observacao)
        {
            this.observacao = observacao;
            return this;
        }

        internal ReceitaAgronomicaRecomendacaoTecnicaBuilder ComDose(decimal dose)
        {
            this.dose = dose;
            return this;
        }

        internal ReceitaAgronomicaRecomendacaoTecnicaBuilder ComVolumeCalda(decimal volumeCalda)
        {
            this.volumeCalda = volumeCalda;
            return this;
        }

        internal ReceitaAgronomicaRecomendacaoTecnicaBuilder ComUnidadeMedidaVolumeCaladaID(int unidadeMedidaVolumeCaladaID)
        {
            this.unidadeMedidaVolumeCaladaID = unidadeMedidaVolumeCaladaID;
            return this;
        }

        internal ReceitaAgronomicaRecomendacaoTecnicaBuilder ComUnidadeMedidaDoseID(int unidadeMedidaDoseID)
        {
            this.unidadeMedidaDoseID = unidadeMedidaDoseID;
            return this;
        }

        internal ReceitaAgronomicaRecomendacaoTecnicaBuilder ComNomePopularDiagnostico(string nomePopularDiagnostico)
        {
            this.nomePopularDiagnostico = nomePopularDiagnostico;
            return this;
        }

        internal ReceitaAgronomicaRecomendacaoTecnicaBuilder ComInstrucoesAplicacaoAerea(string instrucoesAplicacaoAerea)
        {
            this.instrucoesAplicacaoAerea = instrucoesAplicacaoAerea;
            return this;
        }
        internal ReceitaAgronomicaRecomendacaoTecnica Criar()
        {
            return new ReceitaAgronomicaRecomendacaoTecnica
            {
                ReceitaAgronomicaID = receitaAgronomicaID,
                ProdutoIDIAGRO = produtoIDIAGRO,
                ProdutoDescricao = produtoDescricao,
                DiagnosticoIDIAGRO = diagnosticoIDIAGRO,
                DiagnosticoDescricao = diagnosticoDescricao,
                AreaTratar = areaTratar,
                ClasseAgronomicaIDIAGRO = classeAgronomicaIDIAGRO,
                ClasseAgronomicaDescricao = classeAgronomicaDescricao,
                ClasseToxicologicaDescricao = classeToxicologicaDescricao,
                ClasseToxicologicaIDIAGRO = classeToxicologicaIDIAGRO,
                ModalidadeIDIAGRO = modalidadeIDIAGRO,
                ModalidadeDescricao = modalidadeDescricao,
                NumeroAplicacao = numeroAplicacao,
                EpocaAplicacao = epocaAplicacao,
                QuantidadeTotal = quantidadeTotal,
                UnidadeMedidaTotalID =  unidadeMedidaTotalID,
                IntervaloSeguranca = intervaloSeguranca,
                Observacao = observacao,
                Dose = dose,
                VolumeCalda = volumeCalda,
                UnidadeMedidaVolumeCaladaID = unidadeMedidaVolumeCaladaID,
                UnidadeMedidaDoseID = unidadeMedidaDoseID,
                NomePopularDiagnostico = nomePopularDiagnostico,
                InstrucoesAplicacaoAerea = instrucoesAplicacaoAerea
            };
        }

    }
}
