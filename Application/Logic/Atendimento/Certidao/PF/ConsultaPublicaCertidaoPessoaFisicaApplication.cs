namespace Application.Logic.Atendimento.Certidao.PF
{
    using System;
    using Application.Interfaces.Modules.Atendimento.Certidao.PF;
    using Application.ViewModel.Atendimento.Certidao;
    using global::AutoMapper;
    using Domain.Logic.ConstantTypes.Atendimento;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Interfaces.Repository.Modules.Atendimento.Certidao.PF;
    using Domain.Logic.Interfaces.Service.Modules.Atendimento.Certidao.PF;
    using Application.ViewModel.Atendimento.Certidao.PF;
    public class ConsultaPublicaCertidaoPessoaFisicaApplication : IConsultaPublicaCertidaoPessoaFisicaApplication
    {

        private ICertidaoPessoaFisicaService service;
        private ICertidaoPessoaFisicaRepository repository;

        public ConsultaPublicaCertidaoPessoaFisicaApplication(ICertidaoPessoaFisicaService service, ICertidaoPessoaFisicaRepository repository)
        {
            this.service = service;
            this.repository = repository;
        }
        public ConsultaPublicaCertidaoViewModel ConsultarCertidao(ConsultaPublicaCertidaoViewModel viewModel)
        {
            var certidao = repository.ObterPorNumero(new Guid(viewModel.CodigoControleCertidao));

            if (certidao != null && certidao.TipoCertidaoPFValorID == ETipoCertidaoPF.Registro_de_Pessoa_Física)
                certidao = service.ValidarImpressaoCertidaoDeRegistro(certidao.Numero.ToString(),new UsuarioLogado {UsuarioID = (int)EPessoaRestritaECREA.SISTEMA});

            viewModel.CertidaoPessoaFisica = Mapper.Map<CertidaoPessoaFisicaViewModel>(certidao);

            return viewModel;
        }
    }
}
