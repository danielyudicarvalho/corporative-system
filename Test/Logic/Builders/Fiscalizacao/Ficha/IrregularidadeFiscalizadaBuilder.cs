namespace Test.Logic.Builders.Fiscalizacao.Ficha
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Fiscalizacao;
    using Domain.Logic.Entities.Fiscalizacao.FichaVisita;
    using System.Collections.Generic;

    internal class IrregularidadeFiscalizadaBuilder
    {
        private int _irregularidadeFiscalizadaID;
        private string _nome;
        private string _descricao;
        private int _infracaoID;
        private int _penalidadeID;
        private ESituacaoIrregularidadeFiscalizada _situacaoValorID;
        private Penalidade _penalidade;
        private Infracao _infracao;
        private readonly List<IrregularidadeAtividadeResponsavelFichaVisita> _irregularidadesFiscalizadas = new List<IrregularidadeAtividadeResponsavelFichaVisita>();

        internal static IrregularidadeFiscalizadaBuilder CriarUmaNovaIrregularidadeFiscalizada()
        {
            return new IrregularidadeFiscalizadaBuilder();
        }

        internal IrregularidadeFiscalizadaBuilder ComIrregularidadeFiscalizadaID(int irregularidadeFiscalizadaID)
        {
            _irregularidadeFiscalizadaID = irregularidadeFiscalizadaID;
            return this;
        }

        internal IrregularidadeFiscalizadaBuilder ComNome(string nome)
        {
            _nome = nome;
            return this;
        }

        internal IrregularidadeFiscalizadaBuilder ComDescricao(string descricao)
        {
            _descricao = descricao;
            return this;
        }

        internal IrregularidadeFiscalizadaBuilder ComInfracaoID(int infracaoID)
        {
            _infracaoID = infracaoID;
            return this;
        }

        internal IrregularidadeFiscalizadaBuilder ComInfracao(Infracao infracao)
        {
            _infracao = infracao;
            _infracaoID = infracao.InfracaoID;
            return this;
        }

        internal IrregularidadeFiscalizadaBuilder ComPenalidadeID(int penalidadeID)
        {
            _penalidadeID = penalidadeID;
            return this;
        }

        internal IrregularidadeFiscalizadaBuilder ComPenalidade(Penalidade penalidade)
        {
            _penalidade = penalidade;
            _penalidadeID = penalidade.PenalidadeID;
            return this;
        }

        internal IrregularidadeFiscalizadaBuilder ComSituacao(ESituacaoIrregularidadeFiscalizada situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal IrregularidadeFiscalizadaBuilder AdicionarIrregularidadeAtividadeResponsavelFichaVisita(IrregularidadeAtividadeResponsavelFichaVisita irregularidadeAtividadeResponsavelFichaVisita)
        {
            _irregularidadesFiscalizadas.Add(irregularidadeAtividadeResponsavelFichaVisita);
            return this;
        }

        internal IrregularidadeFiscalizada Criar()
        {
            return new IrregularidadeFiscalizada
            {
                Descricao = _descricao,
                Infracao = _infracao,
                InfracaoID = _infracaoID,
                IrregularidadeFiscalizadaID = _irregularidadeFiscalizadaID,
                IrregularidadesFiscalizadas = _irregularidadesFiscalizadas,
                Nome = _nome,
                Penalidade = _penalidade,
                PenalidadeID = _penalidadeID,
                SituacaoValorID = _situacaoValorID
            };
        }
    }
}