using System;
using System.Linq;
using Business.Architecture;
using Domain.Logic.ConstantTypes;
using Domain.Logic.Entities.Receituario;
using Repository.Logic.Modules.IReceiturario;
using Repository.Logic.Modules.Receituario;

namespace Business.Logic.Receiturario
{
    public class ClasseToxicologicaBusiness : BaseBusiness<ClasseToxicologica>
    {
        private readonly IClasseToxicologicaRepository repository;

        public ClasseToxicologicaBusiness()
        {
            repository = new ClasseToxicologicaRepository();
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

        public IQueryable<ClasseToxicologica> ObterTodosAtivos()
        {
            return repository.ObterSomente(x => x.SituacaoValorID == ESituacao.ATIVO).OrderBy(u => u.Nome);
        }

        public IQueryable<ClasseToxicologica> ObterPorProdutoComercial(int codigoProdutoIagroID)
        {
            return repository.ObterSomente(x => x.SituacaoValorID == ESituacao.ATIVO && x.ProdutosComercias.Any(u=>u.CodigoProdutoIagroID == codigoProdutoIagroID)).OrderBy(u => u.Nome);
        }
    }
}
