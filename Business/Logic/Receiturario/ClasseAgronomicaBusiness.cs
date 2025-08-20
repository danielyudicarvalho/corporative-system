using System;
using System.Linq;
using Business.Architecture;
using Domain.Logic.ConstantTypes;
using Domain.Logic.Entities.Receituario;
using Repository.Logic.Modules.IReceiturario;
using Repository.Logic.Modules.Receituario;

namespace Business.Logic.Receiturario
{
    public class ClasseAgronomicaBusiness : BaseBusiness<ClasseAgronomica>
    {
        private readonly IClasseAgronomicaRepository repository;

        public ClasseAgronomicaBusiness()
        {
            repository = new ClasseAgronomicaRepository();
        }

        public ClasseAgronomica Obter(int id)
        {
            return repository.Obter(x => x.CodigoClasseIagroID == id);
        }

        public IQueryable<ClasseAgronomica> ObterTodasAtivas()
        {
            return repository.ObterSomente(x => x.SituacaoValorID == ESituacao.ATIVO).OrderBy(x => x.Nome);
        }

        public IQueryable<ClasseAgronomica> ObterPorProdutoComercial(int codigoProdutoIagroID)
        {
            return repository.ObterSomente(x => x.SituacaoValorID == ESituacao.ATIVO && x.Agrotoxicos.Any(u=>u.CodigoProdutoIagroID == codigoProdutoIagroID)).OrderBy(x => x.Nome);
        }


        public override void ConsultarPaginacao()
        {
            throw new NotImplementedException();
        }

        protected override int ContarPaginacao()
        {
            throw new NotImplementedException();
        }
       
        protected override void PrepararParametrosDaConsulta()
        {
            throw new NotImplementedException();
        }

        protected override bool EstadoValido()
        {
            throw new NotImplementedException();
        }


    }
}
