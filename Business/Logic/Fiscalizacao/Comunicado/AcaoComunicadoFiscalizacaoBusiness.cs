using Business.Architecture;
using Domain.Logic.Entities.Fiscalizacao.Comunicado;
using Repository.Logic.Modules.Fiscalizacao.Comunicado;
using Repository.Logic.Modules.IFiscalizacao.Comunicado;
using System;
using System.Linq;
using Domain.Logic.ConstantTypes.Fiscalizacao;

namespace Business.Logic.Fiscalizacao.Comunicado
{
    public class AcaoComunicadoFiscalizacaoBusiness : BaseBusiness<AcaoComunicadoFiscalizacao>
    {
        private readonly IAcaoComunicadoFiscalizacaoRepository repository;

        public AcaoComunicadoFiscalizacaoBusiness()
        {
            repository = new AcaoComunicadoFiscalizacaoRepository();
        }

        public IQueryable<AcaoComunicadoFiscalizacao> ObterTodos()
        {
            return repository.ObterTodos();
        }

        public AcaoComunicadoFiscalizacao Obter(EAcaoComunicadoFiscalizacao acao)
        {
            return repository.Obter(x => x.AcaoComunicadoFiscalizacaoID == (int)acao);
        }

        public override void ConsultarPaginacao()
        {
            throw new NotImplementedException();
        }

        protected override void PrepararParametrosDaConsulta()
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
    }
}
