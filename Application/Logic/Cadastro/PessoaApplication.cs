namespace Application.Logic.Cadastro
{
    using Architecture;
    using Commons.Util;
    using Domain.Logic.Entities;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Financeiro;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro;
    using Domain.Logic.Interfaces.Service.Modules.Cadastro;
    using global::AutoMapper;
    using Interfaces.Modules.Cadastro;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;
    using ViewModel.Cadastro;
    using ViewModel.Cadastro.Pessoa;
    using ViewModel.Financeiro.ContaBancaria;
    using ViewModel.Financeiro.Pix;

    public class PessoaApplication : BaseApplication<Domain.Logic.Entities.Cadastro.Pessoa>, IPessoaApplication
    {
        private readonly IPessoaRepository _repository;
        private readonly IPessoaService _service;

        public PessoaApplication(IPessoaRepository repository, IPessoaService service)
        {
            _repository = repository;
            _service = service;
        }

        public PessoaViewModel ObterPorID(int pessoaID)
        {
            return Mapper.Map<PessoaViewModel>(_repository.ObterPorID(pessoaID));
        }

        public void GerarLogEmail(Domain.Logic.Entities.Cadastro.Pessoa pessoa, string novoEmail, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.GerarLogEmail(pessoa, novoEmail, usuarioLogado);
        }

        public IEnumerable<Select2> ObterPessoasPorNomeCpfCnpjSelect2(Select2Query parametros)
        {
            var pessoas = Enumerable.Empty<Select2>();

            if (string.IsNullOrWhiteSpace(parametros?.q.RemoveMascara())) return pessoas;

            pessoas = _repository.ObterPessoasPorNomeCpfCnpj(parametros.q.RemoveMascara()).ToList().Select(x => new Select2(x.PessoaID,  $"{x.CpfCnpj.FormatarIeCpfCnpj()} - {x.Nome}"));
            return pessoas;
        }

        public PessoaLogEmailViewModel ConfirmarTrocaEmail(string chave, UsuarioLogado usuarioLogado)
        {
            var pessoaLogEmail = _service.ConfirmarTrocaEmail(chave);
            var viewModel = Mapper.Map<PessoaLogEmailViewModel>(pessoaLogEmail);
            viewModel.AdicionarMensagens(pessoaLogEmail.ObterMensagens());
            return viewModel;
        }

        public IEnumerable<PessoaViewModel> ObterPessoasPorNome(string nome)
        {
            return Mapper.Map<IEnumerable<PessoaViewModel>>(_repository.ObterPessoasPorNome(nome));
        }

        public IEnumerable<PessoaViewModel> ObterPessoasPorEmail(string email)
        {
            return Mapper.Map<IEnumerable<PessoaViewModel>>(_repository.ObterPessoasPorEmail(email));
        }

        public PessoaViewModel ObterPorCpfCnpj(string cpfCnpj)
        {
            return Mapper.Map<PessoaViewModel>(_repository.ObterPorCpfCnpj(cpfCnpj));
        }

        public IEnumerable<SelectListItem> ObterPessoaPorIDSelectList(int pessoaID)
        {
            var lista = Enumerable.Empty<SelectListItem>();

            Entidade = _repository.ObterPorID(pessoaID);

            if (Entidade != null)
                lista = new List<SelectListItem> { new SelectListItem { Text = Entidade.Nome.ToUpper(), Value = Entidade.PessoaID.ToString() } };

            return lista;
        }

        public ConsultaContaBancariaViewModel ObterContasBancariasPorPessoa(int pessoaID)
        {
            var pessoa = _service.ObterPorID(pessoaID);

            var viewModel = Mapper.Map<ConsultaContaBancariaViewModel>(pessoa);
            viewModel.AdicionarMensagens(pessoa.ObterMensagens());
            return viewModel;
        }

        public ConsultaContaBancariaViewModel CancelarContaBancaria(int pessoaID, int contaBancariaID, UsuarioLogado usuarioLogado)
        {
            var pessoa = _service.CancelarContaBancaria(pessoaID, contaBancariaID, usuarioLogado);

            var viewModel = Mapper.Map<ConsultaContaBancariaViewModel>(pessoa);
            viewModel.AdicionarMensagens(pessoa.ObterMensagens());
            return viewModel;
        }

        public ConsultaContaBancariaViewModel AdicionarContaBancaria(NovaContaBancariaViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            var pessoa = _service.AdicionarContaBancaria(Mapper.Map<ContaBancaria>(viewModel), usuarioLogado);

            var viewModelRetorno = Mapper.Map<ConsultaContaBancariaViewModel>(pessoa);
            viewModelRetorno.AdicionarMensagens(pessoa.ObterMensagens());
            return viewModelRetorno;
        }

        public ConsultaContaBancariaViewModel CancelarChavePix(int pessoaID, string chavePix, UsuarioLogado usuarioLogado)
        {
            var pessoa = _service.CancelarChavePix(pessoaID, chavePix, usuarioLogado);

            var viewModel = Mapper.Map<ConsultaContaBancariaViewModel>(pessoa);
            viewModel.AdicionarMensagens(pessoa.ObterMensagens());
            return viewModel;
        }

        public ConsultaContaBancariaViewModel AdicionarChavePix(NovaChavePixViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            var pessoa = _service.AdicionarChavePix(Mapper.Map<ChavePix>(viewModel), usuarioLogado);

            var viewModelRetorno = Mapper.Map<ConsultaContaBancariaViewModel>(pessoa);
            viewModelRetorno.AdicionarMensagens(pessoa.ObterMensagens());
            return viewModelRetorno;
        }
    }
}