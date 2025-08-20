namespace Business.Logic.Fiscalizacao
{
    using System;
    using Architecture;
    using Domain.Logic.Entities.Fiscalizacao;
    using Repository.Logic.Modules.Fiscalizacao;
    using Repository.Logic.Modules.IFiscalizacao;
    using System.Linq;
    using Domain.Logic.ConstantTypes;

    public class TipoFinalidadeBusiness : BaseBusiness<TipoFinalidade>
    {
        private ITipoFinalidadeRepository _repository;
        private ITipoFinalidadeRepository repository => _repository ?? (_repository = new TipoFinalidadeRepository());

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

        public TipoFinalidade Obter(int id)
        {
            return repository.Obter(x => x.TipoFinalidadeID == id);
        }

        public IQueryable<TipoFinalidade> ObterTodosAtivos()
        {
            return repository.ObterSomente(x => x.SituacaoValorID == ESituacaoTipoFinalidade.ATIVO);
        }
    }
}
