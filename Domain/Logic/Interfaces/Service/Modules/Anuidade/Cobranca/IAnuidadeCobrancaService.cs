namespace Domain.Logic.Interfaces.Service.Modules.Anuidade.Cobranca
{
    using Architecture;
    using ConstantTypes.Cadastro;
    using Entities.Anuidade.Cobranca;
    using Entities.Anuidade.Poco.Cobranca;
    using Entities.Autenticacao;
    using Entities.Cadastro.PF.Profissional;
    using Entities.Cadastro.PJ.Empresa;
    using System;
    using System.Collections.Generic;

    public interface IAnuidadeCobrancaService : IBaseService<AnuidadeCobranca>
    {
        AnuidadeCobranca ObterPorIDVerificandoSePodeAcessarInformacao(int anuidadeCobrancaID, UsuarioLogado usuarioLogado);
        AnuidadeCobranca GerarCobrancas(ETipoPessoa tipoPessoa, List<int> pessoaIDs, UsuarioLogado usuarioLogado);
        AnuidadeCobranca GerarCobrancas(ETipoPessoa tipoPessoa, List<string> cpfCnpjs, UsuarioLogado usuarioLogado);
        GerarDocumentoAnuidadeCobrancaPoco ObterParaGerarNotificacaoLancamento(int anuidadeCobrancaID, UsuarioLogado usuarioLogado);
        GerarDocumentoAnuidadeCobrancaPoco ObterParaGerarDespachoCancelamento(int anuidadeCobrancaID, UsuarioLogado usuarioLogado);
        AnuidadeCobranca GerarNotificacaoLancamento(GerarDocumentoAnuidadeCobrancaPoco gerarDocumentoAnuidadeCobrancaPoco, UsuarioLogado usuarioLogado);
        AnuidadeCobranca GerarDespachoCancelamento(GerarDocumentoAnuidadeCobrancaPoco gerarDocumentoAnuidadeCobrancaPoco, UsuarioLogado usuarioLogado);
        AnuidadeCobranca Arquivar(AnuidadeCobranca anuidadeCobrancaArquivar, UsuarioLogado usuarioLogado);
        AnuidadeCobranca EncaminharParaDivida(int anuidadeCobrancaID, UsuarioLogado usuarioLogado);
        void AtualizarAndamento(Action<AnuidadeCobranca, int, int> atualizacaoAndamento, Action<string> fimAtualizacaoAndamento, UsuarioLogado usuarioLogado);
        void AtualizarCobrancasComSituacaoEncaminharParaDividaQueHouvePagamento(Action<int, int> atualizacaoAndamento, Action<string> fimAtualizacaoAndamento, UsuarioLogado usuarioLogado);
        ProfissionalSistema GerarCobrancaIndividualProfissional(string cpf, UsuarioLogado usuarioLogado);
        EmpresaSistema GerarCobrancaIndividualEmpresa(string cnpj, UsuarioLogado usuarioLogado);
    }
}