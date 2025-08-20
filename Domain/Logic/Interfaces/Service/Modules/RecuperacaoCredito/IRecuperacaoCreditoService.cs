namespace Domain.Logic.Interfaces.Service.Modules.RecuperacaoCredito
{
    using Architecture;
    using ConstantTypes;
    using Entities.Autenticacao;
    using Entities.Cadastro.Arquivo;
    using Entities.RecuperacaoCredito;
    using System;

    public interface IRecuperacaoCreditoService : IBaseService<RecuperacaoCredito>
    {
        int ObterQuantidadeMaximaParcelamento();
        RecuperacaoCredito VerificaSePossuiCalendarioVigente();
        RecuperacaoCredito ObterEValidarDevedor(int pessoaID);
        RecuperacaoCredito SalvarPasso1(int pessoaID, ETipoDividaRecuperacaoCredito tipoRecuperacaoCredito, int? anuidadeID, UsuarioLogado usuarioLogado);
        RecuperacaoCredito SalvarPasso4(RecuperacaoCredito recuperacaoCreditoTela, UsuarioLogado usuarioLogado);
        RecuperacaoCredito SalvarPasso5(int recuperacaoCreditoID, Anexo anexo, string nomeBanco, UsuarioLogado usuarioLogado);
        RecuperacaoCredito ObterPorIDValidandoPasso(int recuperacaoCreditoID, EPassoRecuperacaoCredito passo);
        void AtualizarSituacao(Action<int, int> atualizacao, Action<string> fimAtualizacao, UsuarioLogado usuarioLogado);
        void AtualizarPagamentoPorRetornoBancario(Action<int, int> atualizacao,Action<string> fimAtualizacao, UsuarioLogado usuarioLogado);
        void InserirAnuidadeProfissionalEmpresaAposQuitacao(Action<int, int> atualizacao, Action<string> fimAtualizacao, UsuarioLogado usuarioLogado);
        RecuperacaoCredito ObterParaVisualizarVerificandoSePodeAcessarInformacao(int recuperacaoCreditoID, UsuarioLogado usuarioLogado);
        RecuperacaoCredito BaixarParcelaManual(int recuperacaoCreditoID, int numeroParcela, UsuarioLogado usuarioLogado);
        RecuperacaoCredito EncaminharParaDividaAtiva(int recuperacaoCreditoID, UsuarioLogado usuarioLogado);
        RecuperacaoCredito AtivarAposEncaminharParaDividaAtiva(int recuperacaoCreditoID, UsuarioLogado usuarioLogado);
    }
}