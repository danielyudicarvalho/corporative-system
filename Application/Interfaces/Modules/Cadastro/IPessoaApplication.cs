namespace Application.Interfaces.Modules.Cadastro
{
    using Architecture;
    using Domain.Logic.Entities;
    using Domain.Logic.Entities.Autenticacao;
    using System.Collections.Generic;
    using System.Web.Mvc;
    using ViewModel.Cadastro;
    using ViewModel.Cadastro.Pessoa;
    using ViewModel.Financeiro.ContaBancaria;
    using ViewModel.Financeiro.Pix;

    public interface IPessoaApplication : IBaseApplication<Domain.Logic.Entities.Cadastro.Pessoa>
    {
        PessoaViewModel ObterPorID(int pessoaID);
        void GerarLogEmail(Domain.Logic.Entities.Cadastro.Pessoa pessoa, string novoEmail, UsuarioLogado usuarioLogado);
        IEnumerable<Select2> ObterPessoasPorNomeCpfCnpjSelect2(Select2Query parametros);
        PessoaLogEmailViewModel ConfirmarTrocaEmail(string chave, UsuarioLogado usuarioLogado);
        IEnumerable<PessoaViewModel> ObterPessoasPorNome(string nome);
        IEnumerable<PessoaViewModel> ObterPessoasPorEmail(string email);
        PessoaViewModel ObterPorCpfCnpj(string cpfCnpj);
        IEnumerable<SelectListItem> ObterPessoaPorIDSelectList(int pessoaID);
        ConsultaContaBancariaViewModel ObterContasBancariasPorPessoa(int pessoaID);
        ConsultaContaBancariaViewModel CancelarContaBancaria(int pessoaID, int contaBancariaID, UsuarioLogado usuarioLogado);
        ConsultaContaBancariaViewModel AdicionarContaBancaria(NovaContaBancariaViewModel viewModel, UsuarioLogado usuarioLogado);
        ConsultaContaBancariaViewModel AdicionarChavePix(NovaChavePixViewModel viewModel, UsuarioLogado usuarioLogado);
        ConsultaContaBancariaViewModel CancelarChavePix(int pessoaID, string chave, UsuarioLogado usuarioLogado);
    }
}