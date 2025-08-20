using System;
using System.Linq;
using Business.Architecture;
using Domain.Logic.ConstantTypes;
using Domain.Logic.Entities.Receituario;
using Repository.Logic.Modules.IReceiturario;
using Repository.Logic.Modules.Receituario;

namespace Business.Logic.Receiturario
{
    public class UnidadeMedidaAgrotoxicoBusiness : BaseBusiness<UnidadeMedidaAgrotoxico>
    {
        private readonly IUnidadeMedidaAgrotoxicoRepository repository;

        public UnidadeMedidaAgrotoxicoBusiness()
        {
            repository = new UnidadeMedidaAgrotoxicoRepository();
        }

        public UnidadeMedidaAgrotoxico Obter(int id)
        {
            return repository.Obter(x => x.CodigoUnidadeMedidaIagroID == id);
        }

        public IQueryable<UnidadeMedidaAgrotoxico> ObterTodasAtivas()
        {
            return repository.ObterSomente(x => x.SituacaoValorID == ESituacao.ATIVO  && !x.EhQuantidadeTotal).OrderBy(x => x.Nome);
        }

        public IQueryable<UnidadeMedidaAgrotoxico> ObterUnidadesMedidaProdutoComercial(int codigoProdutoIagroID)
        {
            return repository.ObterSomente(x => x.SituacaoValorID == ESituacao.ATIVO && x.ProdutosComerciais.Any(u=>u.CodigoProdutoIagroID == codigoProdutoIagroID)).OrderBy(x => x.Nome);
        }

        public IQueryable<UnidadeMedidaAgrotoxico> ObterTodasUnidadesQuantidade()
        {
            return repository.ObterSomente(x => x.SituacaoValorID == ESituacao.ATIVO && x.EhQuantidadeTotal).OrderBy(x => x.Nome);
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
