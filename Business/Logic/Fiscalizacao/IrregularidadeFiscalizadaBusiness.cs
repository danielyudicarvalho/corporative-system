namespace Business.Logic.Fiscalizacao
{
    using Architecture;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.Entities.Fiscalizacao;
    using Repository.Logic.Modules.Fiscalizacao;
    using Repository.Logic.Modules.Fiscalizacao.FichaVisita;
    using Repository.Logic.Modules.IFiscalizacao;
    using Repository.Logic.Modules.IFiscalizacao.FichaVisita;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    public class IrregularidadeFiscalizadaBusiness : BaseBusiness<IrregularidadeFiscalizada>
    {
        private readonly IIrregularidadeFiscalizadaRepository _repository;
        private readonly IAtividadeResponsavelFichaVisitaRepository _atividadeResponsavelFichaVisitaRepository;

        public IrregularidadeFiscalizadaBusiness()
        {
            _repository = new IrregularidadeFiscalizadaRepository();
            _atividadeResponsavelFichaVisitaRepository = new AtividadeResponsavelFichaVisitaRepository();
        }

        public override void ConsultarPaginacao()
        {
            throw new NotImplementedException();
        }

        protected override int ContarPaginacao()
        {
            throw new NotImplementedException();
        }

        protected override bool EstadoValido()
        {
            throw new NotImplementedException();
        }

        protected override void PrepararParametrosDaConsulta()
        {
            throw new NotImplementedException();
        }

        public IrregularidadeFiscalizada Obter(int id)
        {
            return _repository.Obter(x => x.IrregularidadeFiscalizadaID == id);
        }

        public string ObterTextoPadraoPorAtividadeResponsavelFichaVisita(int atividadeResponsavelFichaVisitaID, int irregularidadeFiscalizadaID)
        {
            var atividade = _atividadeResponsavelFichaVisitaRepository.ObterPorID(atividadeResponsavelFichaVisitaID);
            if (atividade == null) return string.Empty;

            var irregularidade = Obter(irregularidadeFiscalizadaID);
            if (irregularidade?.MensagemPadrao == null) return string.Empty;

            irregularidade.FormatarMensagemPadrao(atividade);
            return irregularidade.MensagemPadrao.MensagemFormatada;
        }

        public List<IrregularidadeFiscalizada> ObterTodasAtivas()
        {
            return _repository.ObterTodasAtivas().ToList();
        }

        public List<IrregularidadeFiscalizada> ObterAtivasPorTipoPessoa(ETipoPessoa tipoPessoaValorID)
        {
            return _repository.ObterAtivasPorTipoPessoa(tipoPessoaValorID).OrderBy(x => x.Nome).ToList();
        }
    }
}