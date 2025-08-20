namespace Application.Interfaces.Modules.Cadastro.PessoaJuridica.EmpresaSistema
{
    using Architecture;
    using Domain.Logic.Entities;
    using Domain.Logic.Entities.Cadastro.PJ.Empresa;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;
    using ViewModel.Atendimento.Certidao.PJ;
    using ViewModel.Cadastro.EmpresaSistema;
    using ViewModel.Cadastro.EmpresaSistema.Visualizar;
    using Application.ViewModel.Cadastro.EmpresaSistema.Visualizar.Home;

    public interface IEmpresaSistemaApplication : IBaseApplication<EmpresaSistema>
    {
        void Obter(int empresaSistemaID);
        VisualizarEmpresaSistemaHomeViewModel ObterParaVisualizarHome(int id);
        VisualizarEmpresaSistemaViewModel ObterParaVisualizar(int id);
        IQueryable<EmpresaSistema> ObterTodasGeracaoAnuidade(int exercicio, int empresaSistemaID, int quantidadeMaximaRegistros);
        List<int> ObterEmpresasParaGerarDividaAutomatica(int exercicio);
        IEnumerable<EmpresaSimplificadaViewModel> ObterEmpresasSincronizacaoMobileComIdMaiorQue(int empresaSistemaID, int quantidadeMaximaRegistros);
        int TotalEmpresasSincronizacaoMobile();
        EmpresaSistemaViewModel ObterConvertendoEmViewModel(int empresaSistemaID);
        IQueryable<EmpresaSistema> ObterPorIds(List<int> ids);
        ConsultaCertidaoPJViewModel ObterEmpresaParaConsultaCertidao(int empresaSistemaID);
        IEnumerable<Select2> ObterPorNomeOuCnpjOuNumeroRegistroOuNumeroVistoSelect2(Select2Query param);
        EmpresaSistemaViewModel ObterPorCNPJ(string cnpj);
        IList<SelectListItem> ObterEmpresasEmQueProfissionalEhQuadroTecnico(int profissionalID);
        IList<SelectListItem> ObterTodasEmpresasQueProfissionalEhOuJaFoiQuadroTecnico(int profissionalID);
        bool ExistePorEmpresaSistemaID(int empresaSistemaID);
    }
}