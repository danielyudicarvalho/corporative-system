namespace Application.Logic.Cadastro.PessoaJuridica
{
    using global::AutoMapper;
    using Architecture;
    using Commons.Util;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.Entities.Cadastro.PJ;
    using Application.Interfaces.Modules.Cadastro.PessoaJuridica;
    using Application.ViewModel.Cadastro.Pessoa;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro.PessoaJuridica;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;

    public class PessoaJuridicaApplication : BaseApplication<PessoaJuridica>, IPessoaJuridicaApplication
    {
        private readonly IPessoaJuridicaRepository repository;

        public PessoaJuridicaApplication(IPessoaJuridicaRepository repository)
        {
            this.repository = repository;
        }

        public IList<SelectListItem> ObterAtivasPorTipos(ETipoEmpresa[] tipos)
        {
            return repository.ObterAtivasPorTipos(tipos).ToList().Select(x => new SelectListItem
            { Text = x.ToString(), Value = x.PessoaID.ToString() }).ToList();
        }

        public List<SelectListItem> ObterInstituicaoDeEnsinoParaCadastroConselheiro()
        
        {
            return repository.ObterInstituicaoDeEnsinoParaCadastroConselheiro().ToList().Select(x => new SelectListItem
            {
                Text = $"{x.CpfCnpj.FormatarCNPJ()} - Nome Fantasia: {x.Nome}/Razão Social: {x.RazaoSocial}",
                Value = x.PessoaID.ToString()
            }).ToList();
        }

        public IList<PessoaFiscalizacaoViewModel> ObterPessoaPorRazaoSocial(string razaoSocial, int qtdRegistros)
        {
            return Mapper.Map<List<PessoaFiscalizacaoViewModel>>(
                repository.ObterPessoaPorRazaoSocial(razaoSocial, qtdRegistros));
        }

    }

        
    
}
