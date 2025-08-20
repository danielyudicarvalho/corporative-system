using System;
using System.Linq;
using Business.Architecture;
using Domain.Logic.ConstantTypes;
using Domain.Logic.Entities.Receituario;
using Repository.Logic.Modules.IReceiturario;
using Repository.Logic.Modules.Receituario;

namespace Business.Logic.Receiturario
{
    public class ModalidadeAplicacaoBusiness : BaseBusiness<ModalidadeAplicacao>
    {
        private readonly IModalidadeAplicacaoRepository repository;

        public ModalidadeAplicacaoBusiness()
        {
            repository = new ModalidadeAplicacaoRepository();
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

        internal IQueryable<ModalidadeAplicacao> ObterTodasAtivas()
        {
            return repository.ObterSomente(x => x.SituacaoValorID == ESituacao.ATIVO).OrderBy(u => u.Descricao);
        }
    }
}
