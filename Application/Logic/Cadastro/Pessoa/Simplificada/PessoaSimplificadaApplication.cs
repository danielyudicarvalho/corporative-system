namespace Application.Logic.Cadastro.Pessoa.Simplificada
{
    using Architecture;
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.Interfaces.Service.Modules.Cadastro;
    using Interfaces.Modules.Cadastro.Pessoa.Simplificada;
    using Domain.Logic.Entities.Autenticacao;
    using global::AutoMapper;
    using Commons.Util;
    using PessoaSimplificadaViewModel = ViewModel.Cadastro.Componentes.PessoaSimplificadaViewModel;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro;

    public partial class PessoaSimplificadaApplication : BaseApplication<Pessoa>, IPessoaSimplificadaApplication
    {
        private readonly IPessoaSimplificadaService _service;
        private readonly IPessoaRepository repository;

        public PessoaSimplificadaApplication(IPessoaSimplificadaService service, IPessoaRepository repository)
        {
            _service = service;
            this.repository = repository;
        }
        public PessoaSimplificadaViewModel Inserir(PessoaSimplificadaViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            if (viewModel.CpfCnpj.ValidarCPF())
            {
                var pessoaFisica = _service.NovaPF(Mapper.Map<Domain.Logic.Entities.Cadastro.PF.PessoaFisica>(viewModel),
                    false, usuarioLogado);

                viewModel.AdicionarMensagens(pessoaFisica.ObterMensagens());
                viewModel.EhValido = pessoaFisica.EhValido;
            }
            else
            {
                var pessoaJuridica =  _service.NovaPJ(Mapper.Map<Domain.Logic.Entities.Cadastro.PJ.PessoaJuridica>(viewModel),usuarioLogado);

                viewModel.AdicionarMensagens(pessoaJuridica.ObterMensagens());
                viewModel.EhValido = pessoaJuridica.EhValido;
            }

            return viewModel;

        }

        public ETipoPessoa ObterTipoPessoa(int pessoaID)
        {
            Entidade = repository.ObterPorID(pessoaID);

            return Entidade != null ? Entidade.ObterTipoPessoa() : 0;

        }

        public PessoaSimplificadaViewModel ValidarCadastro(string cpfCnpj)
        {
            var viewModel = new PessoaSimplificadaViewModel {CpfCnpj =  cpfCnpj};

            if (cpfCnpj.ValidarCPF())
            {
                var pessoaFisica = _service.ValidarCpfParaCadastro(cpfCnpj);
                viewModel.AdicionarMensagens(pessoaFisica.ObterMensagens());
                viewModel.EhValido = pessoaFisica.EhValido;
            }
            else
            {
                var pessoaJuridica = _service.VerificaSeCnpjEstaValidoOuSeExistePessoaComCnpj(cpfCnpj);
                viewModel.AdicionarMensagens(pessoaJuridica.ObterMensagens());
                viewModel.EhValido = pessoaJuridica.EhValido;
            }

            return viewModel;
        }
    }
}