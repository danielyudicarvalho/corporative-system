namespace MVC.Controllers.Atendimento.Solicitacao
{
    using Application.Interfaces.Modules.Administracao.Notificacao;
    using Application.Interfaces.Modules.Cadastro;
    using Architecture;
    using Business.Logic.Administracao;
    using Business.Logic.Atendimento;
    using Business.Logic.Cadastro;
    using Domain.Logic.Entities.Atendimento;
    using Domain.Logic.Interfaces.Infra.Architecture;
    using System.IO;

    public abstract class SolicitacaoBaseController : ConsultaRnpController
    {
        protected readonly IEnviarEmail _enviarEmail;
        protected readonly IMensagemPadraoApplication _mensagemPadraoApp;
        protected readonly INotificacaoApplication _notificacaoApp;

        private SolicitacaoBusiness _solicitacaoBusiness;
        protected SolicitacaoBusiness solicitacaoBusiness => _solicitacaoBusiness ?? (_solicitacaoBusiness = new SolicitacaoBusiness());

        private ServicoBusiness _servicoBusiness;
        protected ServicoBusiness servicoBusiness => _servicoBusiness ?? (_servicoBusiness = new ServicoBusiness());

        private AnexoBusiness _anexoBusiness;
        protected AnexoBusiness anexoBusiness => _anexoBusiness ?? (_anexoBusiness = new AnexoBusiness());

        private PessoaJuridicaBusiness _pessoaJuridicaBusiness;
        protected PessoaJuridicaBusiness pessoaJuridicaBusiness => _pessoaJuridicaBusiness ?? (_pessoaJuridicaBusiness = new PessoaJuridicaBusiness());

        protected SolicitacaoBaseController(IEnviarEmail enviarEmail, IMensagemPadraoApplication mensagemPadraoApp, INotificacaoApplication notificacaoApp)
        {
            _enviarEmail = enviarEmail;
            _mensagemPadraoApp = mensagemPadraoApp;
            _notificacaoApp = notificacaoApp;
        }

        protected void CarregarAnexos(Solicitacao solicitacao)
        {
            var pathToTheFile = Server.MapPath("~/Content/images/thumb_img-inexistente.png");
            var fileStream = new FileStream(pathToTheFile, FileMode.Open, FileAccess.Read);

            anexoBusiness.CarregarAnexosSolicitacao(solicitacao, new byte[fileStream.Length]);
        }

        protected void CarregarSumarioAnexos(Solicitacao solicitacao)
        {
            anexoBusiness.CarregarSumarioAnexosSolicitacao(solicitacao);
        }
    }
}