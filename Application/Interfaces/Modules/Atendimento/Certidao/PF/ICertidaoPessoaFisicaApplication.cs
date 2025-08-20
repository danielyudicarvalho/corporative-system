namespace Application.Interfaces.Modules.Atendimento.Certidao.PF
{
    using Architecture;
    using Commons.Util.PDF;
    using Domain.Architecture;
    using Domain.Logic.ConstantTypes.Atendimento;
    using Domain.Logic.Entities.Atendimento.Certidao.PF;
    using Domain.Logic.Entities.Autenticacao;
    using ViewModel.Atendimento.Certidao.PF;
    public interface ICertidaoPessoaFisicaApplication : IBaseApplication<CertidaoPessoaFisica>
    {
        NovaCertidaoPFViewModel Nova(NovaCertidaoPFViewModel viewModel, UsuarioLogado usuarioLogado);
        CertidaoComRegistroAtestadoPFViewModel ObterParaInformarIntervaloSelos(int certidaoPessoaFisicaID, UsuarioLogado usuarioLogado);
        CertidaoComRegistroAtestadoPFViewModel InformarIntervaloSelos(CertidaoComRegistroAtestadoPFViewModel viewModel, UsuarioLogado usuarioLogado);
        InformarDocumentoAtestadoCATViewModel ObterParaInformarDocumentoAtestadoCat(int certidaoPessoaFisicaID, UsuarioLogado usuarioLogado);
        InformarDocumentoAtestadoCATViewModel InformarDocumentoAtestadoCat(InformarDocumentoAtestadoCATViewModel viewModel, UsuarioLogado usuarioLogado);
        ImprimirCertidaoComRegistroAtestadoViewModel ObterSalvarPdfCatDigital(int certidaoPessoaFisicaID, UsuarioLogado usuarioLogado);
        ImprimirCertidaoComRegistroAtestadoViewModel SalvarPdfCatDigital(int certidaoPessoaFisicaID, DocumentoPdf certidao, string nomeBanco, UsuarioLogado usuarioLogado);
        ImprimirCertidaoComRegistroAtestadoViewModel SubstituirCatDigital(int certidaoPessoaFisicaID, UsuarioLogado usuarioLogado);
        ImprimirCertidaoComRegistroAtestadoViewModel EnviarEmailNotificadorCat(int certidaoPessoaFisicaID, UsuarioLogado usuarioLogado);

        int ObterMaiorIntervaloDeSeloFisico();
        bool ExisteRelatorio(string numero);

        EmissorDeRelatorio EmitirRelatorioPorNumeroETipo(string numero, ETipoCertidaoPF tipo, string enderecoAplicacao);

        EmissorDeRelatorio EmitirRelatorio(string numero, string enderecoAplicacao);
        EmissorDeRelatorio EmitirRelatorioGeorreferenciamento(string numero, string enderecoAplicacao);
        EmissorDeRelatorio EmitirRelatorioAcervoTecnicoSemRegistro(string numero, string enderecoAplicacao);
        EmissorDeRelatorio EmitirRelatorioAcervoTecnicoComRegistro(string numero, string enderecoAplicacao);
        void ValidarImpressaoCertidaoDeRegistro(string numero, UsuarioLogado usuarioLogado);
        void ValidarImpressaoCertidaoDeRegistroDesatualizada(string numero, UsuarioLogado usuarioLogado);
        void GerarPorProcessoAtendimento(int processoAtendimentoID, UsuarioLogado usuarioLogado);
    }
}