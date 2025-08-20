using System;
using System.Linq;
using Business.Architecture;
using Domain.Logic.Entities.Administracao;
using Domain.Logic.ConstantTypes;
using Repository.Logic.Modules.Administracao;
using Repository.Logic.Modules.IAdministracao;

namespace Business.Logic.Administracao
{
    public class CargoBusiness : BaseBusiness<Cargo>
    {

        private readonly ICargoRepository repository;

        public CargoBusiness()
        {
            repository = new CargoRepository();
        }

        public IQueryable<Cargo> ObterCargosQuePessoaNaoEstaVinculada(int pessoaID)
        {
            return
                repository.ObterSomente(x => x.SituacaoValorID == ESituacaoCargo.ATIVO && !x.PessoasAreas.Any(y => y.Pessoa.PessoaID == pessoaID && y.DataFinal == null));
        }

        public IQueryable<Cargo> ObterTodosAtivos()
        {
            return repository.ObterSomente(x => x.SituacaoValorID == ESituacaoCargo.ATIVO );
        }

        public IQueryable<Cargo> ObterTodosAtivosPorArea(int areaID)
        {
            return repository.ObterSomente(x => x.SituacaoValorID == ESituacaoCargo.ATIVO && x.Areas.Any(_=>_.AreaID == areaID));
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
