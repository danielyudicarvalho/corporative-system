namespace Test.Logic.Builders.Fiscalizacao.Ficha
{
    using Domain.Logic.Entities.Fiscalizacao;
    using Domain.Logic.Entities.Fiscalizacao.Comunicado;
    using Domain.Logic.Entities.Fiscalizacao.FichaVisita;
    using System.Collections.Generic;

    internal class IrregularidadeAtividadeResponsavelFichaVisitaBuilder
    {
        private int _irregularidadeAtividadeID;
        private int _irregularidadeFiscalizadaID;
        private int _atividadeResponsavelFichaVisitaID;
        private bool _deveGerarComunicado;
        private AtividadeResponsavelFichaVisita _atividadeResponsavelFichaVisita;
        private IrregularidadeFiscalizada _irregularidadeFiscalizada;
        private readonly List<ComunicadoFiscalizacao> _comunicados = new List<ComunicadoFiscalizacao>();

        internal static IrregularidadeAtividadeResponsavelFichaVisitaBuilder CriarUmaIrregularidadeAtividadeResponsavelFichaVisita()
        {
            return new IrregularidadeAtividadeResponsavelFichaVisitaBuilder();
        }

        internal IrregularidadeAtividadeResponsavelFichaVisitaBuilder ComIrregularidadeAtividadeID(int irregularidadeAtividadeID)
        {
            _irregularidadeAtividadeID = irregularidadeAtividadeID;
            return this;
        }

        internal IrregularidadeAtividadeResponsavelFichaVisitaBuilder ComIrregularidadeFiscalizadaID(int irregularidadeFiscalizadaID)
        {
            _irregularidadeFiscalizadaID = irregularidadeFiscalizadaID;
            return this;
        }

        internal IrregularidadeAtividadeResponsavelFichaVisitaBuilder ComIrregularidadeFiscalizada(IrregularidadeFiscalizada irregularidadeFiscalizada)
        {
            _irregularidadeFiscalizada = irregularidadeFiscalizada;
            _irregularidadeFiscalizadaID = irregularidadeFiscalizada.IrregularidadeFiscalizadaID;
            return this;
        }

        internal IrregularidadeAtividadeResponsavelFichaVisitaBuilder ComAtividadeResponsavelFichaVisitaID(int atividadeResponsavelFichaVisitaID)
        {
            _atividadeResponsavelFichaVisitaID = atividadeResponsavelFichaVisitaID;
            return this;
        }

        internal IrregularidadeAtividadeResponsavelFichaVisitaBuilder ComAtividadeResponsavelFichaVisita(AtividadeResponsavelFichaVisita atividadeResponsavelFichaVisita)
        {
            _atividadeResponsavelFichaVisita = atividadeResponsavelFichaVisita;
            _atividadeResponsavelFichaVisitaID = atividadeResponsavelFichaVisita.AtividadeResponsavelFichaVisitaID;
            return this;
        }

        internal IrregularidadeAtividadeResponsavelFichaVisitaBuilder DeveGerarComunicado()
        {
            _deveGerarComunicado = true;
            return this;
        }

        internal IrregularidadeAtividadeResponsavelFichaVisitaBuilder AdicionarComunicado(ComunicadoFiscalizacao comunicadoFiscalizacao)
        {
            _comunicados.Add(comunicadoFiscalizacao);
            return this;
        }

        internal IrregularidadeAtividadeResponsavelFichaVisita Criar()
        {
            return new IrregularidadeAtividadeResponsavelFichaVisita
            {
                AtividadeResponsavelFichaVisita = _atividadeResponsavelFichaVisita,
                AtividadeResponsavelFichaVisitaID = _atividadeResponsavelFichaVisitaID,
                Comunicados = _comunicados,
                DeveGerarComunicado = _deveGerarComunicado,
                IrregularidadeAtividadeID = _irregularidadeAtividadeID,
                IrregularidadeFiscalizada = _irregularidadeFiscalizada,
                IrregularidadeFiscalizadaID = _irregularidadeFiscalizadaID
            };
        }
    }
}