namespace Application.Logic.Cadastro.PessoaJuridica.EmpresaSistema
{
    using Architecture;
    using Commons.Util;
    using Domain.Logic.Entities;
    using Domain.Logic.Entities.Cadastro.PJ.Empresa;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro.PessoaJuridica.EmpresaSistema;
    using global::AutoMapper;
    using Interfaces.Modules.Cadastro.PessoaJuridica.EmpresaSistema;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;
    using ViewModel.Atendimento.Certidao.PJ;
    using ViewModel.Cadastro.EmpresaSistema;
    using ViewModel.Cadastro.EmpresaSistema.Visualizar;
    using Application.ViewModel.Cadastro.EmpresaSistema.Visualizar.Home;

    public class EmpresaSistemaApplication : BaseApplication<EmpresaSistema>, IEmpresaSistemaApplication
    {
        private readonly IEmpresaSistemaRepository _repository;

        public EmpresaSistemaApplication(IEmpresaSistemaRepository repository)
        {
            _repository = repository;
        }

        public void Obter(int empresaSistemaId)
        {
            Entidade = _repository.ObterEmpresaPorID(empresaSistemaId);
        }

        public VisualizarEmpresaSistemaHomeViewModel ObterParaVisualizarHome(int id)
        {
            return Mapper.Map<VisualizarEmpresaSistemaHomeViewModel>(_repository.ObterEmpresaPorID(id));
        }

        public VisualizarEmpresaSistemaViewModel ObterParaVisualizar(int id)
        {
            return Mapper.Map<VisualizarEmpresaSistemaViewModel>(_repository.ObterEmpresaPorID(id));
        }

        public IQueryable<EmpresaSistema> ObterTodasGeracaoAnuidade(int exercicio, int empresaSistemaId, int quantidadeMaximaRegistros)
        {
            return _repository.ObterTodasGeracaoAnuidade(exercicio, empresaSistemaId, quantidadeMaximaRegistros);
        }

        public List<int> ObterEmpresasParaGerarDividaAutomatica(int exercicio)
        {
            return _repository.ObterEmpresasParaGerarDividaAutomatica(exercicio).ToList().Select(x => x.PessoaID).ToList();
        }

        public IEnumerable<EmpresaSimplificadaViewModel> ObterEmpresasSincronizacaoMobileComIdMaiorQue(int empresaId, int quantidadeMaximaRegistros)
        {
            return Mapper.Map<IEnumerable<EmpresaSimplificadaViewModel>>(_repository.ObterEmpresasSincronizacaoMobileComIdMaiorQue(empresaId, quantidadeMaximaRegistros));
        }

        public int TotalEmpresasSincronizacaoMobile()
        {
            return _repository.TotalEmpresasSincronizacaoMobile();
        }

        public EmpresaSistemaViewModel ObterConvertendoEmViewModel(int empresaSistemaId)
        {
            return Mapper.Map<EmpresaSistemaViewModel>(_repository.ObterPorID(empresaSistemaId));
        }

        public IQueryable<EmpresaSistema> ObterPorIds(List<int> ids)
        {
            return _repository.ObterPorIds(ids);
        }

        public ConsultaCertidaoPJViewModel ObterEmpresaParaConsultaCertidao(int empresaSistemaID)
        {
            Entidade = _repository.ObterEmpresaPorID(empresaSistemaID);

            return Entidade != null ? Mapper.Map<ConsultaCertidaoPJViewModel>(Entidade) : null;
        }

        public IEnumerable<Select2> ObterPorNomeOuCnpjOuNumeroRegistroOuNumeroVistoSelect2(Select2Query param)
        {
            if (string.IsNullOrWhiteSpace(param?.q)) return Enumerable.Empty<Select2>();

            return _repository.ObterTodosPorNomeOuCnpjOuNumeroRegistroOuNumeroVisto(param.q).ToList().Select(x => new Select2
            {
                id = x.PessoaID,
                text = $"{x.CpfCnpj.FormatarIeCpfCnpj()} - {x.Nome}"
            });
        }

        public EmpresaSistemaViewModel ObterPorCNPJ(string cnpj)
        {
            return Mapper.Map<EmpresaSistemaViewModel>(_repository.ObterPorCnpj(cnpj));
        }

        public IList<SelectListItem> ObterEmpresasEmQueProfissionalEhQuadroTecnico(int profissionalID)
        {
            return _repository.ObterEmpresasEmQueProfissionalEhQuadroTecnico(profissionalID).ToList().Distinct().Select(x => new SelectListItem
            {
                Value = x.PessoaID.ToString(),
                Text = $"{x.CpfCnpj.FormatarIeCpfCnpj()} - {x.Nome}"
            }).ToList();
        }

        public IList<SelectListItem> ObterTodasEmpresasQueProfissionalEhOuJaFoiQuadroTecnico(int profissionalID)
        {
            return _repository.ObterTodasEmpresasQueProfissionalEhOuJaFoiQuadroTecnico(profissionalID).ToList().Distinct().Select(x => new SelectListItem
            {
                Value = x.PessoaID.ToString(),
                Text = $"{x.CpfCnpj.FormatarIeCpfCnpj()} - {x.Nome}"
            }).ToList();
        }

        public bool ExistePorEmpresaSistemaID(int empresaSistemaID)
        {
            return _repository.ExistePorEmpresaSistemaID(empresaSistemaID);
        }
    }
}