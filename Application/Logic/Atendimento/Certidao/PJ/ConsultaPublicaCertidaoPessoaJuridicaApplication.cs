namespace Application.Logic.Atendimento.Certidao.PJ
{
    using Commons.Util;
    using Domain.Logic.ConstantTypes.Autenticacao;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Interfaces.Service.Modules.Atendimento.Certidao.PJ;
    using global::AutoMapper;
    using Interfaces.Modules.Atendimento.Certidao.PJ;
    using System;
    using ViewModel.Atendimento.Certidao;
    using ViewModel.Atendimento.Certidao.PJ;

    public class ConsultaPublicaCertidaoPessoaJuridicaApplication : IConsultaPublicaCertidaoPessoaJuridicaApplication
    {
        private readonly ICertidaoPessoaJuridicaService _service;

        public ConsultaPublicaCertidaoPessoaJuridicaApplication(ICertidaoPessoaJuridicaService service)
        {
            _service = service;
        }

        public ConsultaPublicaCertidaoViewModel ConsultarCertidao(ConsultaPublicaCertidaoViewModel viewModel)
        {
            if (viewModel == null) return viewModel;

            var usuarioLogado = new UsuarioLogado { UsuarioID = (int)EPessoaRestritaECREA.SISTEMA, Nome = EPessoaRestritaECREA.SISTEMA.Descricao(), GrupoAcessoID = (int)EGrupoAcesso.CREA };
            var certidaoPessoaJuridica = _service.ObterParaImprimir(new Guid(viewModel.CodigoControleCertidao), usuarioLogado);

            viewModel.AdicionarMensagens(certidaoPessoaJuridica.ObterMensagens());
            viewModel.CertidaoPessoaJuridica = Mapper.Map<ResultadoConsultaPublicaCertidaoPJViewModel>(certidaoPessoaJuridica);
            return viewModel;
        }
    }
}