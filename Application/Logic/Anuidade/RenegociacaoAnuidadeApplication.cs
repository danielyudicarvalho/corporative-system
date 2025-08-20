namespace Application.Logic.Anuidade
{
    using Architecture;
    using Domain.Logic.Entities.Anuidade.Poco;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Financeiro;
    using Domain.Logic.Interfaces.Service.Modules.Anuidade;
    using global::AutoMapper;
    using Interfaces.Modules.Anuidade;
    using ViewModel.Anuidade;

    public class RenegociacaoAnuidadeApplication : BaseApplication<Titulo>, IRenegociacaoAnuidadeApplication
    {
        private readonly IRenegociacaoAnuidadeService _service;

        public RenegociacaoAnuidadeApplication(IRenegociacaoAnuidadeService service)
        {
            _service = service;
        }

        public void GerarRenegociacao(RenegociarAnuidadeViewModel renegociarAnuidadeViewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.GerarRenegociacao(Mapper.Map<RenegociarAnuidadePoco>(renegociarAnuidadeViewModel), usuarioLogado);
        }

        public RenegociarAnuidadeViewModel MontarRenegociacao(int pessoaID, int exercicio, UsuarioLogado usuarioLogado)
        {
            var renegociarAnuidade = _service.MontarRenegociacao(pessoaID, exercicio, usuarioLogado);

            var viewModel = Mapper.Map<RenegociarAnuidadeViewModel>(renegociarAnuidade);
            viewModel.AdicionarMensagens(renegociarAnuidade.ObterMensagens());
            return viewModel;
        }

        public void CancelarRenegociacao(int tituloID, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.CancelarRenegociacao(tituloID, usuarioLogado);
        }
    }
}