namespace Test.Logic.Builders.Receituario.Externa
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Receituario.Credenciamento;
    using Domain.Logic.Entities.Receituario.Externa;
    using System;
    using System.Collections.Generic;

    internal class ReceitaAgroExternaBuilder
    {
        private int _receitaAgroExternaID;
        private int _receitaAgroCredenciamentoProfissionalID;
        private string _cpfProfissional;
        private string _nomeProfissional;
        private ESituacaoReceitaAgroExterna _situacaoValorID;
        private string _numeroReceita;
        private DateTime _dataEmissao;
        private int _localDescarteEmbalagemID;
        private int _culturaIDIAGRO;
        private string _nomeProdutor;
        private string _cpfCnpjProdutor;
        private string _localizacaoPropriedadeRural;
        private int _codigoIBGE;
        private string _inscricaoEstadual;
        private string _nomePropriedade;
        private ReceitaAgroCredenciamentoProfissional _profissionalCredenciado;
        private readonly List<ReceitaAgroExternaRecomendacaoTecnica> _recomendacoes = new List<ReceitaAgroExternaRecomendacaoTecnica>();

        internal static ReceitaAgroExternaBuilder CriarUmaNovaReceitaAgroExterna()
        {
            return new ReceitaAgroExternaBuilder();
        }

        internal ReceitaAgroExternaBuilder ComReceitaAgroExternaID(int receitaAgroExternaID)
        {
            _receitaAgroExternaID = receitaAgroExternaID;
            return this;
        }

        internal ReceitaAgroExternaBuilder ComReceitaAgroCredenciamentoProfissionalID(int receitaAgroCredenciamentoProfissionalID)
        {
            _receitaAgroCredenciamentoProfissionalID = receitaAgroCredenciamentoProfissionalID;
            return this;
        }

        internal ReceitaAgroExternaBuilder ComReceitaAgroCredenciamentoProfissional(ReceitaAgroCredenciamentoProfissional receitaAgroCredenciamentoProfissional)
        {
            _profissionalCredenciado = receitaAgroCredenciamentoProfissional;
            _receitaAgroCredenciamentoProfissionalID = receitaAgroCredenciamentoProfissional.ReceitaAgroCredenciamentoProfissionalID;
            return this;
        }

        internal ReceitaAgroExternaBuilder ComCpfProfissional(string cpfProfissional)
        {
            _cpfProfissional = cpfProfissional;
            return this;
        }

        internal ReceitaAgroExternaBuilder ComNomeProfissional(string nomeProfissional)
        {
            _nomeProfissional = nomeProfissional;
            return this;
        }

        internal ReceitaAgroExternaBuilder ComSituacao(ESituacaoReceitaAgroExterna situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal ReceitaAgroExternaBuilder ComNumeroReceita(string numeroReceita)
        {
            _numeroReceita = numeroReceita;
            return this;
        }

        internal ReceitaAgroExternaBuilder ComDataEmissao(DateTime dataEmissao)
        {
            _dataEmissao = dataEmissao;
            return this;
        }

        internal ReceitaAgroExternaBuilder ComLocalDescarteEmbalagemID(int localDescarteEmbalagemID)
        {
            _localDescarteEmbalagemID = localDescarteEmbalagemID;
            return this;
        }

        internal ReceitaAgroExternaBuilder ComCulturaIDIAGRO(int culturaIDIAGRO)
        {
            _culturaIDIAGRO = culturaIDIAGRO;
            return this;
        }

        internal ReceitaAgroExternaBuilder ComNomeProdutor(string nomeProdutor)
        {
            _nomeProdutor = nomeProdutor;
            return this;
        }

        internal ReceitaAgroExternaBuilder ComCpfCnpjProdutor(string cpfCnpjProdutor)
        {
            _cpfCnpjProdutor = cpfCnpjProdutor;
            return this;
        }

        internal ReceitaAgroExternaBuilder ComLocalizacaoPropriedadeRural(string localizacaoPropriedadeRural)
        {
            _localizacaoPropriedadeRural = localizacaoPropriedadeRural;
            return this;
        }

        internal ReceitaAgroExternaBuilder ComCodigoIBGE(int codigoIBGE)
        {
            _codigoIBGE = codigoIBGE;
            return this;
        }

        internal ReceitaAgroExternaBuilder ComInscricaoEstadual(string inscricaoEstadual)
        {
            _inscricaoEstadual = inscricaoEstadual;
            return this;
        }

        internal ReceitaAgroExternaBuilder ComNomePropriedade(string nomePropriedade)
        {
            _nomePropriedade = nomePropriedade;
            return this;
        }

        internal ReceitaAgroExternaBuilder AdicionarRecomendacao(ReceitaAgroExternaRecomendacaoTecnica receitaAgroExternaRecomendacaoTecnica)
        {
            _recomendacoes.Add(receitaAgroExternaRecomendacaoTecnica);
            return this;
        }

        internal ReceitaAgroExterna Criar()
        {
            return new ReceitaAgroExterna
            {
                CodigoIBGE = _codigoIBGE,
                CpfCnpjProdutor = _cpfCnpjProdutor,
                CpfProfissional = _cpfProfissional,
                CulturaIDIAGRO = _culturaIDIAGRO,
                DataEmissao = _dataEmissao,
                InscricaoEstadual = _inscricaoEstadual,
                LocalDescarteEmbalagemID = _localDescarteEmbalagemID,
                LocalizacaoPropriedadeRural = _localizacaoPropriedadeRural,
                NomeProdutor = _nomeProdutor,
                NomeProfissional = _nomeProfissional,
                NomePropriedade = _nomePropriedade,
                NumeroReceita = _numeroReceita,
                ProfissionalCredenciado = _profissionalCredenciado,
                ReceitaAgroCredenciamentoProfissionalID = _receitaAgroCredenciamentoProfissionalID,
                ReceitaAgroExternaID = _receitaAgroExternaID,
                Recomendacoes = _recomendacoes,
                SituacaoValorID = _situacaoValorID
            };
        }
    }
}