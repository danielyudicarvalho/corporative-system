namespace Application.Logic.Cadastro.Pessoa.Simplificada
{
    using Application.ViewModel.Cadastro.Pessoa.Simplificada.PF;
    using Domain.Logic.Entities.Autenticacao;
    using global::AutoMapper;
    public partial class PessoaSimplificadaApplication 
    {
        public PessoaFisicaSimplificadaViewModel ValidarCpfParaCadastro(string cpf)
        {
            Entidade = _service.ValidarCpfParaCadastro(cpf);
            var viewModel = new PessoaFisicaSimplificadaViewModel { EhValido = Entidade.EhValido, Cpf = cpf };
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public PessoaFisicaSimplificadaViewModel ObterPFParaEdicao(int pessoaID)
        {
            var pessoaFisica = _service.ObterPFParaEdicao(pessoaID);

            if (pessoaFisica.EhValido) return Mapper.Map<PessoaFisicaSimplificadaViewModel>(pessoaFisica);

            var viewModel = new PessoaFisicaSimplificadaViewModel { EhValido = pessoaFisica.EhValido };
            viewModel.AdicionarMensagens(pessoaFisica.ObterMensagens());

            return viewModel;
        }

        public PessoaFisicaSimplificadaViewModel NovaPF(PessoaFisicaSimplificadaViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            var pessoaFisica = _service.NovaPF(Mapper.Map<Domain.Logic.Entities.Cadastro.PF.PessoaFisica>(viewModel), viewModel.GerarUsuario, usuarioLogado);

            viewModel.EhValido = pessoaFisica.EhValido;
            viewModel.AdicionarMensagens(pessoaFisica.ObterMensagens());

            return viewModel;
        }

        public PessoaFisicaSimplificadaGovBrViewModel NovaPFGovBr(PessoaFisicaSimplificadaGovBrViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            var pessoaFisica = _service.NovaPF(Mapper.Map<Domain.Logic.Entities.Cadastro.PF.PessoaFisica>(viewModel), viewModel.Senha, usuarioLogado);

            viewModel.EhValido = pessoaFisica.EhValido;
            viewModel.AdicionarMensagens(pessoaFisica.ObterMensagens());

            return viewModel;
        }

        public PessoaFisicaSimplificadaViewModel EditarPF(PessoaFisicaSimplificadaViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            var pessoaFisica = _service.EditarPF(Mapper.Map<Domain.Logic.Entities.Cadastro.PF.PessoaFisica>(viewModel), viewModel.GerarUsuario, usuarioLogado);

            viewModel.EhValido = pessoaFisica.EhValido;
            viewModel.AdicionarMensagens(pessoaFisica.ObterMensagens());

            return viewModel;
        }
    }
}