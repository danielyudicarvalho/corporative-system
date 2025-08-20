namespace Domain.Logic.Interfaces.Service.Modules.Atendimento.Certidao.PJ
{
    using Architecture;
    using ConstantTypes.Atendimento;
    using Entities.Atendimento.Certidao.PJ;
    using Entities.Autenticacao;
    using Entities.Cadastro.PJ.Empresa;
    using System;

    public interface ICertidaoPessoaJuridicaService : IBaseService<CertidaoPessoaJuridica>
    {
        CertidaoPessoaJuridica Nova(int empresaSistemaID, ETipoCertidaoPJ tipoCertidao, UsuarioLogado usuarioLogado);
        EmpresaSistema ObterSolicitantePorCnpj(string cnpj);
        EmpresaSistema ObterSolicitantePorID(int empresaSistemaID);
        CertidaoPessoaJuridica ObterParaImprimir(Guid numero, UsuarioLogado usuarioLogado);
        CertidaoPessoaJuridica ObterParaImprimirDesatualizadaOuVencida(Guid numero, UsuarioLogado usuarioLogado);
    }
}