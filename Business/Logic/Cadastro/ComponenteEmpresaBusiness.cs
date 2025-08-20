namespace Business.Logic.Cadastro
{
    using Architecture;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Cadastro.PJ;
    using Repository.Logic.Modules.Cadastro;
    using Repository.Logic.Modules.ICadastro;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    public class ComponenteEmpresaBusiness : BaseBusiness<ComponenteEmpresa>
    {
        private IComponenteEmpresaRepository _repository;
        private IComponenteEmpresaRepository repository => _repository ?? (_repository = new ComponenteEmpresaRepository());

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

        public ComponenteEmpresa Obter(int id)
        {
            return repository.Obter(x => x.ComponenteEmpresaID == id);
        }

        public List<ComponenteEmpresa> ObterComponentesAtivos(int pessoaID)
        {
            return repository.ObterSomente(x => x.PessoaID == pessoaID && x.SituacaoValorID == ESituacaoComponenteEmpresa.ATIVO).ToList();
        }

        protected override bool EstadoValido()
        {
            throw new NotImplementedException();
        }
    }
}