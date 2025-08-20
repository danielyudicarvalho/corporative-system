namespace Domain.Logic.Interfaces.Service.Modules.Atendimento.Certidao.PF
{
    using Architecture;
    using Entities.Atendimento.Certidao.PF;
    using Entities.Autenticacao;
    using Entities.Cadastro.PF.Profissional;
    using System.Collections.Generic;
    using Commons.Util.PDF;
    using System;

    public interface ICertidaoPessoaFisicaService : IBaseService<CertidaoPessoaFisica>
    {
        CertidaoPessoaFisica Nova(CertidaoPessoaFisica certidaoPessoaFisica, UsuarioLogado usuarioLogado);
        CertidaoPessoaFisica ObterParaInformarIntervaloSelos(int certidaoPessoaFisicaID, UsuarioLogado usuarioLogado);
        CertidaoPessoaFisica InformarIntervaloSelos(CertidaoPessoaFisica certidaoPessoaFisica, UsuarioLogado usuarioLogado);
        CertidaoPessoaFisica ValidarImpressaoCertidaoDeRegistro(string numero, UsuarioLogado usuarioLogado);
        CertidaoPessoaFisica ValidarImpressaoCertidaoDeRegistroDesatualizada(string numero, UsuarioLogado usuarioLogado);
        DateTime ObterDataDeValidadeCertidao(ProfissionalSistema profissional);
        CertidaoPessoaFisica GerarPorProcessoAtendimento(int processoAtendimentoID, UsuarioLogado usuarioLogado);
        CertidaoPessoaFisica InformarIntervaloSelosDigital(int certidaoID, List<int> documentosIDs, UsuarioLogado usuarioLogado);
        CertidaoPessoaFisica SalvarPdfCatDigital(int certidaoPessoaFisicaID, DocumentoPdf certidao, string nomeBanco, UsuarioLogado usuarioLogado);
        CertidaoPessoaFisica SubstituirCatDigital(int certidaoPessoaFisicaID, UsuarioLogado usuarioLogado);
        CertidaoPessoaFisica ObterPorID(int certidaoPessoaFisicaID);
        CertidaoPessoaFisica EnviarEmailNotificadorCat(int certidaoPessoaFisicaID,int usuarioID);
    }
}