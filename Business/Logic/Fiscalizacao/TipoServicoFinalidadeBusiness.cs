namespace Business.Logic.Fiscalizacao
{
    using System;
    using Architecture;
    using Domain.Logic.Entities.Fiscalizacao;
    using Repository.Logic.Modules.Fiscalizacao;
    using Repository.Logic.Modules.IFiscalizacao;
    using System.Linq;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Fiscalizacao;

    public class TipoServicoFinalidadeBusiness : BaseBusiness<TipoServicoFinalidade>
    {
        private readonly ITipoServicoFinalidadeRepository repository;

        public TipoServicoFinalidadeBusiness()
        {
            repository = new TipoServicoFinalidadeRepository();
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

        public TipoServicoFinalidade Obter(int id)
        {
            return repository.Obter(x => x.TipoServicoFinalidadeID == id);
        }

        public IQueryable<TipoServicoFinalidade> ObterTodosAtivos()
        {
            return repository.ObterSomente(x => x.SituacaoValorID == ESituacaoTipoServicoFinalidade.ATIVO);
        }

        public IQueryable<TipoServicoFinalidade> ObterTodosAtivosPorTipoCedulaRural(ETipoFinalidade tipoFinalidadeID)
        {
            return repository.ObterSomente(x => x.TipoFinalidadeID == (int)tipoFinalidadeID && x.SituacaoValorID == ESituacaoTipoServicoFinalidade.ATIVO);
        }
    }
}
