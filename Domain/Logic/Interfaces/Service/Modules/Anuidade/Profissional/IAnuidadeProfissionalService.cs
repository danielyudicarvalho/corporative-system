namespace Domain.Logic.Interfaces.Service.Modules.Anuidade.Profissional
{
    using Architecture;
    using ConstantTypes;
    using ConstantTypes.Financeiro;
    using Entities.Anuidade;
    using Entities.Anuidade.BaixaAnuidadeOutroCrea;
    using Entities.Autenticacao;
    using Entities.Cadastro.PF.Profissional;
    using Entities.Financeiro;
    using Entities.Galera.Financeiro;
    using System;
    using System.Collections.Generic;
    public interface IAnuidadeProfissionalService : IBaseService<AnuidadeProfissional>
    {
        AnuidadeProfissional ObterPorID(int anuidadeProfissionalID);
        void InserirPorTitulo(Titulo titulo, ETipoAnuidade tipoAnuidade, UsuarioLogado usuarioLogado);
        void AtualizarAnuidadeEParcelas(Titulo anuidadeExercicio, ETipoAnuidade tipoAnuidade, UsuarioLogado usuarioLogado);
        AnuidadeProfissional BaixarManual(int tituloID, int numeroParcela, DateTime dataPagamento, decimal valorPago, UsuarioLogado usuarioLogado);
        AnuidadeProfissional Cancelar(int anuidadeProfissionalID, UsuarioLogado usuarioLogado);
        AnuidadeProfissional Prescrever(int anuidadeProfissionalID, UsuarioLogado usuarioLogado);
        void InserirAnuidadeEmAbertoSistemaLegado(Titulo titulo, int ano, List<BoletoGaleraPoco> boletos, UsuarioLogado usuarioLogado);
        Titulo MontarDivida(ProfissionalSistema profissionalSistema, int ano, UsuarioLogado usuarioLogado);
        Titulo MontarDivida(Titulo titulo, int ano, UsuarioLogado usuarioLogado);
        Titulo MontarDividaProporcional(ProfissionalSistema profissionalSistema, ETipoAnuidade tipoAnuidade, int ano, EMes eMesRegistro, UsuarioLogado usuarioLogado);
        Titulo MontarDividaProporcional(Titulo titulo, ETipoAnuidade tipoAnuidade, int ano, EMes eMesRegistro, UsuarioLogado usuarioLogado);
        List<AnuidadeProfissional> MontarAnuidades(Titulo titulo, ETipoAnuidade tipoAnuidade, UsuarioLogado usuarioLogado);
        DateTime? ObterDataDePagamentoParaRenovacaoDoTerco(ProfissionalSistema profissionalSistema, int exercicio);
        AnuidadeProfissional AtualizarAnuidadeEnviadaAoConfea(int anuidadeProfissionalID, ESituacaoPagamento situacaoAnuidade, string mensagem, UsuarioLogado usuarioLogado);
        bool InserirAnuidadeQuitadaRecebidaDoConfea(List<AnuidadeProfissional> anuidadesDoConfea, ProfissionalSistema profissionalSistema, UsuarioLogado usuarioLogado);
        List<AnuidadeProfissional> MontarAnuidadesSolicitacaoBaixaAnuidade(SolicitacaoBaixaAnuidade solicitacaoBaixaAnuidade, UsuarioLogado usuarioLogado);
        void AtualizarParaNovoBoleto(AnuidadeProfissionalParcela anuidadeProfissionalParcela, UsuarioLogado usuarioLogado);
        void InserirParcelasDeAnuidade(Titulo titulo, UsuarioLogado usuarioLogado);
        void AtualizarAnuidadeParcelaBaixadaAutomatica(AnuidadeProfissionalParcela anuidadeProfissionalParcela, UsuarioLogado usuarioLogado);
        AnuidadeProfissionalParcela AtualizarParcelaEnviadaAoConfea(int anuidadeProfissionalParcelaID, string mensagem, UsuarioLogado usuarioLogado);
        AnuidadeProfissional AtualizarAnuidadeParcelaBaixadaAutomatica(int profissionalSistemaID, UsuarioLogado usuarioLogado);
        void AtualizarAnuidadeParcelaBaixadaAutomatica(Action<int, bool, string> processamentoAnuidadeParcelaProfissional, UsuarioLogado usuarioLogado);
        AnuidadeProfissional InserirLogTransmissaoAnuidadeNaoEnviadaAoConfea(int anuidadeProfissionalID, string mensagem, UsuarioLogado usuarioLogado);
        AnuidadeProfissionalParcela InserirLogTransmissaoAnuidadeParcelaNaoEnviadaAoConfea(int anuidadeProfissionalParcelaID, string mensagem, UsuarioLogado usuarioLogado);
    }
}