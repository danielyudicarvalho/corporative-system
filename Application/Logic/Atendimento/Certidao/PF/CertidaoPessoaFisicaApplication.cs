namespace Application.Logic.Atendimento.Certidao.PF
{
    using Architecture;
    using Domain.Architecture;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Atendimento;
    using Domain.Logic.Entities.Atendimento.Certidao.PF;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Interfaces.Repository.Modules.Atendimento.Certidao.PF;
    using Domain.Logic.Interfaces.Service.Modules.Atendimento.Certidao.PF;
    using global::AutoMapper;
    using Interfaces.Modules.Atendimento.Certidao.PF;
    using System;
    using ViewModel.Atendimento.Certidao.PF;
    using Commons.Util.PDF;

    public class CertidaoPessoaFisicaApplication : BaseApplication<CertidaoPessoaFisica>, ICertidaoPessoaFisicaApplication
    {
        private readonly ICertidaoPessoaFisicaRepository _repository;
        private readonly ICertidaoPessoaFisicaService _service;
        private string UrlRelatorio => "Atendimento/Certidoes/PessoaFisica/RegistroPessoaFisica";
        private string UrlRelatorioGeorreferenciamento => "Atendimento/Certidoes/PessoaFisica/Georreferenciamento";
        private string UrlRelatorioCatSemRegistro => "Atendimento/Certidoes/PessoaFisica/CAT/CatSemRegistroAtestado";
        private string UrlRelatorioCatComRegistro => "Atendimento/Certidoes/PessoaFisica/CAT/CatComRegistroAtestado";

        public CertidaoPessoaFisicaApplication(ICertidaoPessoaFisicaService service, ICertidaoPessoaFisicaRepository repository)
        {
            _service = service;
            _repository = repository;
        }

        public bool ExisteRelatorio(string numero)
        {
            return _repository.Existe(x => x.Numero == new Guid(numero));
        }

        public EmissorDeRelatorio EmitirRelatorioPorNumeroETipo(string numero, ETipoCertidaoPF tipo, string enderecoAplicacao)
        {
            switch (tipo)
            {
                case ETipoCertidaoPF.Registro_de_Pessoa_Física:
                    return MontarEmissorDeRelatorio(UrlRelatorio, numero, enderecoAplicacao);
                case ETipoCertidaoPF.Acervo_Técnico_sem_registro:
                    return MontarEmissorDeRelatorio(UrlRelatorioCatSemRegistro, numero, enderecoAplicacao);
                case ETipoCertidaoPF.Acervo_Técnico_com_registro:
                    return MontarEmissorDeRelatorio(UrlRelatorioCatComRegistro, numero, enderecoAplicacao);
                case ETipoCertidaoPF.Georreferenciamento:
                    return MontarEmissorDeRelatorio(UrlRelatorioGeorreferenciamento, numero, enderecoAplicacao);
                case ETipoCertidaoPF.Ética:
                    return null;
                default:
                    return null;
            }
        }


        public EmissorDeRelatorio EmitirRelatorio(string numero, string enderecoAplicacao)
        {
            return MontarEmissorDeRelatorio(UrlRelatorio, numero, enderecoAplicacao);
        }

        public EmissorDeRelatorio EmitirRelatorioGeorreferenciamento(string numero, string enderecoAplicacao)
        {
            return MontarEmissorDeRelatorio(UrlRelatorioGeorreferenciamento, numero, enderecoAplicacao);
        }

        public EmissorDeRelatorio EmitirRelatorioAcervoTecnicoSemRegistro(string numero, string enderecoAplicacao)
        {
            return MontarEmissorDeRelatorio(UrlRelatorioCatSemRegistro, numero, enderecoAplicacao);
        }

        public EmissorDeRelatorio EmitirRelatorioAcervoTecnicoComRegistro(string numero, string enderecoAplicacao)
        {
            return MontarEmissorDeRelatorio(UrlRelatorioCatComRegistro, numero, enderecoAplicacao);
        }

        public void ValidarImpressaoCertidaoDeRegistro(string numero, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.ValidarImpressaoCertidaoDeRegistro(numero, usuarioLogado);
        }

        public void ValidarImpressaoCertidaoDeRegistroDesatualizada(string numero, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.ValidarImpressaoCertidaoDeRegistroDesatualizada(numero, usuarioLogado);
        }

        public CertidaoComRegistroAtestadoPFViewModel InformarIntervaloSelos(CertidaoComRegistroAtestadoPFViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            var certidaoPessoaFisica = _service.InformarIntervaloSelos(Mapper.Map<CertidaoPessoaFisica>(viewModel), usuarioLogado);

            viewModel.EhValido = certidaoPessoaFisica.EhValido;
            viewModel.AdicionarMensagens(certidaoPessoaFisica.ObterMensagens());
            return viewModel;
        }

        public InformarDocumentoAtestadoCATViewModel ObterParaInformarDocumentoAtestadoCat(int certidaoPessoaFisicaID, UsuarioLogado usuarioLogado)
        {
            var certidaoPessoaFisica = _service.ObterParaInformarIntervaloSelos(certidaoPessoaFisicaID, usuarioLogado);

            if (certidaoPessoaFisica.EhValido) certidaoPessoaFisica.VerificaSeProcessoAdminstrativoFoiGerado();

            var viewModel = Mapper.Map<InformarDocumentoAtestadoCATViewModel>(certidaoPessoaFisica);
            viewModel.AdicionarMensagens(certidaoPessoaFisica.ObterMensagens());
            return viewModel;
        }

        public InformarDocumentoAtestadoCATViewModel InformarDocumentoAtestadoCat(InformarDocumentoAtestadoCATViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.InformarIntervaloSelosDigital(viewModel.CertidaoPessoaFisicaID, viewModel.DocumentosSelecionados, usuarioLogado);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            viewModel.EhValido = Entidade.EhValido;
            return viewModel;
        }

        public ImprimirCertidaoComRegistroAtestadoViewModel ObterSalvarPdfCatDigital(int certidaoPessoaFisicaID, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.ObterPorID(certidaoPessoaFisicaID);
            Entidade.VerificaSePodeSalvarMergeCatDigital();
            var viewModel = Mapper.Map<ImprimirCertidaoComRegistroAtestadoViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            viewModel.EhValido = Entidade.EhValido;
            return viewModel;
        }


        public ImprimirCertidaoComRegistroAtestadoViewModel SalvarPdfCatDigital(int certidaoPessoaFisicaID, DocumentoPdf certidao, string nomeBanco, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.SalvarPdfCatDigital(certidaoPessoaFisicaID, certidao, nomeBanco, usuarioLogado);
            var viewModel = Mapper.Map<ImprimirCertidaoComRegistroAtestadoViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            viewModel.EhValido = Entidade.EhValido;
            return viewModel;
        }

        public ImprimirCertidaoComRegistroAtestadoViewModel SubstituirCatDigital(int certidaoPessoaFisicaID, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.SubstituirCatDigital(certidaoPessoaFisicaID, usuarioLogado);
            var viewModel = Mapper.Map<ImprimirCertidaoComRegistroAtestadoViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            viewModel.EhValido = Entidade.EhValido;
            return viewModel;
        }

        public ImprimirCertidaoComRegistroAtestadoViewModel EnviarEmailNotificadorCat(int certidaoPessoaFisicaID, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.EnviarEmailNotificadorCat(certidaoPessoaFisicaID, usuarioLogado.UsuarioID);
            var viewModel = Mapper.Map<ImprimirCertidaoComRegistroAtestadoViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            viewModel.EhValido = Entidade.EhValido;
            return viewModel;
        }


        public NovaCertidaoPFViewModel Nova(NovaCertidaoPFViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            var certidaoPessoaFisica = _service.Nova(Mapper.Map<CertidaoPessoaFisica>(viewModel), usuarioLogado);

            viewModel.CertidaoPessoaFisicaID = certidaoPessoaFisica.CertidaoPessoaFisicaID;
            viewModel.Numero = certidaoPessoaFisica.Numero;
            viewModel.EhValido = certidaoPessoaFisica.EhValido;
            viewModel.AdicionarMensagens(certidaoPessoaFisica.ObterMensagens());
            return viewModel;
        }

        public int ObterMaiorIntervaloDeSeloFisico()
        {
            return _repository.ObterMaiorIntervaloDeSeloPorTipo(ETipoSelo.Físico);
        }

        public CertidaoComRegistroAtestadoPFViewModel ObterParaInformarIntervaloSelos(int certidaoPessoaFisicaID, UsuarioLogado usuarioLogado)
        {
            var certidaoPessoaFisica = _service.ObterParaInformarIntervaloSelos(certidaoPessoaFisicaID, usuarioLogado);

            var viewModel = Mapper.Map<CertidaoComRegistroAtestadoPFViewModel>(certidaoPessoaFisica);
            viewModel.AdicionarMensagens(certidaoPessoaFisica.ObterMensagens());
            return viewModel;
        }

        public void GerarPorProcessoAtendimento(int processoAtendimentoID, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.GerarPorProcessoAtendimento(processoAtendimentoID, usuarioLogado);
        }

        private EmissorDeRelatorio MontarEmissorDeRelatorio(string urlRelatorio, string numero, string enderecoAplicacao)
        {
            var relatorio = new EmissorDeRelatorio
            {
                Formato = EFormatoImpressao.PDF,
                Arquivo = urlRelatorio,
                CodigoQrCode = $"{enderecoAplicacao}/ConsultaPublica/Certidao?TipoCertidao={(int)ETipoCertidao.FÍSICA}&CodigoControleCertidao={numero}"
            };
            relatorio.AdicionarParametro("Numero", numero);
            return relatorio;
        }
    }
}