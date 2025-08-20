namespace Application.Interfaces.Modules.Cadastro.PessoaJuridica
{
    using System.Collections.Generic;
    using Architecture;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Application.ViewModel.Cadastro.Pessoa;
    using Domain.Logic.Entities.Cadastro.PJ;
    using System.Web.Mvc;
    public interface IPessoaJuridicaApplication : IBaseApplication<PessoaJuridica>
    {
        IList<SelectListItem> ObterAtivasPorTipos(ETipoEmpresa[] tipos);
        List<SelectListItem> ObterInstituicaoDeEnsinoParaCadastroConselheiro();
        IList<PessoaFiscalizacaoViewModel> ObterPessoaPorRazaoSocial(string razaoSocial, int qtdRegistros);
    }
}
