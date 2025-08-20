namespace Application.Logic.Cadastro.Pessoa.Simplificada
{
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro.PJ;
    using global::AutoMapper;
    using ViewModel.Cadastro.Pessoa.Simplificada;

    public partial class PessoaSimplificadaApplication
    {
        public PessoaSimplificadaPJViewModel VerificaSeCnpjEstaValidoOuSeExistePessoaComCnpj(string cnpj)
        {
            var retorno = _service.VerificaSeCnpjEstaValidoOuSeExistePessoaComCnpj(cnpj);

            var viewModel = new PessoaSimplificadaPJViewModel { EhValido = retorno.EhValido };
            viewModel.AdicionarMensagens(retorno.ObterMensagens());
            return viewModel;
        }

        public PessoaSimplificadaPJViewModel NovaPJ(PessoaSimplificadaPJViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            var retorno = _service.NovaPJ(Mapper.Map<PessoaJuridica>(viewModel), usuarioLogado);

            viewModel.EhValido = retorno.EhValido;
            viewModel.AdicionarMensagens(retorno.ObterMensagens());
            return viewModel;
        }

        public PessoaSimplificadaPJViewModel ObterPJParaEditar(int pessoaID)
        {
            var pessoaJuridica = _service.ObterPJParaEditar(pessoaID);

            var viewModel = Mapper.Map<PessoaSimplificadaPJViewModel>(pessoaJuridica);
            viewModel.AdicionarMensagens(pessoaJuridica.ObterMensagens());
            return viewModel;
        }

        public PessoaSimplificadaPJViewModel EditarPJ(PessoaSimplificadaPJViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            var retorno = _service.EditarPJ(Mapper.Map<PessoaJuridica>(viewModel), usuarioLogado);

            viewModel.EhValido = retorno.EhValido;
            viewModel.AdicionarMensagens(retorno.ObterMensagens());
            return viewModel;
        }
    }
}