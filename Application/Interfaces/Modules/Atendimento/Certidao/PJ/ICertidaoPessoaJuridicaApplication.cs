namespace Application.Interfaces.Modules.Atendimento.Certidao.PJ
{
    using Architecture;
    using Domain.Architecture;
    using Domain.Logic.ConstantTypes.Atendimento;
    using Domain.Logic.Entities.Atendimento.Certidao.PJ;
    using Domain.Logic.Entities.Autenticacao;
    using System;
    using ViewModel.Atendimento.Certidao.PJ;

    public interface ICertidaoPessoaJuridicaApplication : IBaseApplication<CertidaoPessoaJuridica>
    {
        void Nova(NovaCertidaoPJViewModel viewModel, UsuarioLogado usuarioLogado);
        bool ExisteRelatorio(Guid numero);

        EmissorDeRelatorio EmitirRelatorioPorNumeroETipo(string numero, ETipoCertidaoPJ tipo, string enderecoAplicacao);

        EmissorDeRelatorio EmitirRelatorioRegistro(Guid numero, string enderecoAplicacao);
        EmissorDeRelatorio EmitirRelatorioRegistroTemporarioExecucaoObraServico(Guid numero, string enderecoAplicacao);
        EmissorDeRelatorio EmitirRelatorioRegistroTemporarioLicitacao(Guid numero, string enderecoAplicacao);
        EmissorDeRelatorio EmitirRelatorioAcervoOperacional(Guid numero, string enderecoAplicacao);

        NovaCertidaoPJViewModel ObterSolicitantePorCnpj(string cnpj);
        NovaCertidaoPJViewModel ObterSolicitantePorID(int pessoaID);
        ImprimirCertidaoPJViewModel ObterParaImprimir(Guid numero, UsuarioLogado usuarioLogado);
        ImprimirCertidaoPJViewModel ObterParaImprimirDesatualizadaOuVencida(Guid numero, UsuarioLogado usuarioLogado);
    }
}