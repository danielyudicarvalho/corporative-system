namespace Business.Logic.Cadastro
{
    using Architecture;
    using Core.Logic.Art;
    using Core.Logic.ConstantTypes;
    using Repository.Logic.Modules.Art;
    using Repository.Logic.Modules.IArt;
    using System;
    using System.Linq;

    public class UnidadeAtividadeArtBusiness : BaseBusiness<UnidadeAtividadeArt>
    {
        private readonly IUnidadeAtividadeArtRepository repository;

        public UnidadeAtividadeArtBusiness()
        {
            repository = new UnidadeAtividadeArtRepository();
        }

        public override void ConsultarPaginacao()
        {
            throw new NotImplementedException();
        }

        public UnidadeAtividadeArt Obter(int id)
        {
            return repository.Obter(x => x.UnidadeAtividadeArtID == id);
        }

        public IQueryable<UnidadeAtividadeArt> ObterTodos()
        {
            return repository.ObterTodos();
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

        public IQueryable<UnidadeAtividadeArt> ObterUnidadesArtPorTipo(ETipoArt tipoArt)
        {
            return repository.ObterSomente(x => x.TiposArt.Any(u => u.ValorID == (int)tipoArt)).OrderBy(x => x.Descricao);
        }
    }
}
