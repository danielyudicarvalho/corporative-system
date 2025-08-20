namespace Business.Logic.Receiturario
{
    using Architecture;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Receituario;
    using Repository.Logic.Modules.IReceiturario;
    using Repository.Logic.Modules.Receituario;
    using System;
    using System.Linq;

    public class CulturaBusiness : BaseBusiness<Cultura>
    {
        private readonly ICulturaRepository repository;

        public CulturaBusiness()
        {
            repository = new CulturaRepository();
        }

        public IQueryable<Cultura> ObterTodasAtivas()
        {
            return repository.ObterSomente(x => x.SituacaoValorID == ESituacao.ATIVO).OrderBy(x => x.Nome);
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

        public Cultura Obter(int id)
        {
            return repository.Obter(x => x.CodigoCulturaIagroID == id);
        }
    }
}
