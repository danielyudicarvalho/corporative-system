namespace Test.Logic.Builders.DividaAtiva
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.DividaAtiva;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.DividaAtiva.TermoConfissao;
    using Domain.Logic.Entities.GestaoPessoal.Colaborador;
    using System;

    internal class DividaAtivaTermoConfissaoHistoricoBuilder
    {
        private int _dividaAtivaTermoConfissaoHistoricoID;
        private int _dividaAtivaTermoConfissaoID;
        private EAcaoDividaAtivaTermoConfissao _acaoValorID;
        private DateTime? _dataSolicitacaoAssinatura;
        private DateTime? _dataAssinatura;
        private int? _colaboradorID;
        private int? _usuarioPrimeiraTestemunhaID;
        private int? _usuarioSegundaTestemunhaID;
        private int? _usuarioProcuradorEmpresaID;
        private ESituacaoDividaAtivaTermoConfissao? _situacaoValorID;
        private DividaAtivaTermoConfissao _dividaAtivaTermoConfissao;
        private Colaborador _colaborador;
        private Usuario _primeiraTestemunha;
        private Usuario _segundaTestemunha;
        private Usuario _procuradorEmpresa;

        internal static DividaAtivaTermoConfissaoHistoricoBuilder CriarUmaNovaDividaAtivaTermoConfissaoHistorico()
        {
            return new DividaAtivaTermoConfissaoHistoricoBuilder();
        }

        internal DividaAtivaTermoConfissaoHistoricoBuilder ComDividaAtivaTermoConfissaoHistoricoID(int dividaAtivaTermoConfissaoHistoricoID)
        {
            _dividaAtivaTermoConfissaoHistoricoID = dividaAtivaTermoConfissaoHistoricoID;
            return this;
        }

        internal DividaAtivaTermoConfissaoHistoricoBuilder ComDividaAtivaTermoConfissaoID(int dividaAtivaTermoConfissaoID)
        {
            _dividaAtivaTermoConfissaoID = dividaAtivaTermoConfissaoID;
            return this;
        }

        internal DividaAtivaTermoConfissaoHistoricoBuilder ComDividaAtivaTermoConfissao(DividaAtivaTermoConfissao dividaAtivaTermoConfissao)
        {
            _dividaAtivaTermoConfissao = dividaAtivaTermoConfissao;
            _dividaAtivaTermoConfissaoID = dividaAtivaTermoConfissao.DividaAtivaTermoConfissaoID;
            return this;
        }

        internal DividaAtivaTermoConfissaoHistoricoBuilder ComAcao(EAcaoDividaAtivaTermoConfissao acaoValorID)
        {
            _acaoValorID = acaoValorID;
            return this;
        }

        internal DividaAtivaTermoConfissaoHistoricoBuilder ComDataSolicitacaoAssinatura(DateTime dataSolicitacaoAssinatura)
        {
            _dataSolicitacaoAssinatura = dataSolicitacaoAssinatura;
            return this;
        }

        internal DividaAtivaTermoConfissaoHistoricoBuilder ComDataAssinatura(DateTime dataAssinatura)
        {
            _dataAssinatura = dataAssinatura;
            return this;
        }

        internal DividaAtivaTermoConfissaoHistoricoBuilder ComSituacao(ESituacaoDividaAtivaTermoConfissao situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal DividaAtivaTermoConfissaoHistoricoBuilder ComColaboradorID(int colaboradorID)
        {
            _colaboradorID = colaboradorID;
            return this;
        }

        internal DividaAtivaTermoConfissaoHistoricoBuilder ComColaborador(Colaborador colaborador)
        {
            _colaborador = colaborador;
            _colaboradorID = colaborador.ColaboradorID;
            return this;
        }

        internal DividaAtivaTermoConfissaoHistoricoBuilder ComUsuarioPrimeiraTestemunhaID(int usuarioPrimeiraTestemunhaID)
        {
            _usuarioPrimeiraTestemunhaID = usuarioPrimeiraTestemunhaID;
            return this;
        }

        internal DividaAtivaTermoConfissaoHistoricoBuilder ComPrimeiraTestemunha(Usuario primeiraTestemunha)
        {
            _primeiraTestemunha = primeiraTestemunha;
            _usuarioPrimeiraTestemunhaID = primeiraTestemunha.UsuarioID;
            return this;
        }

        internal DividaAtivaTermoConfissaoHistoricoBuilder ComUsuarioSegundaTestemunhaID(int usuarioSegundaTestemunhaID)
        {
            _usuarioSegundaTestemunhaID = usuarioSegundaTestemunhaID;
            return this;
        }

        internal DividaAtivaTermoConfissaoHistoricoBuilder ComSegundaTestemunha(Usuario segundaTestemunha)
        {
            _segundaTestemunha = segundaTestemunha;
            _usuarioSegundaTestemunhaID = segundaTestemunha.UsuarioID;
            return this;
        }

        internal DividaAtivaTermoConfissaoHistoricoBuilder ComUsuarioProcuradorEmpresaID(int usuarioProcuradorEmpresaID)
        {
            _usuarioProcuradorEmpresaID = usuarioProcuradorEmpresaID;
            return this;
        }

        internal DividaAtivaTermoConfissaoHistoricoBuilder ComProcuradorEmpresa(Usuario procuradorEmpresa)
        {
            _procuradorEmpresa = procuradorEmpresa;
            _usuarioProcuradorEmpresaID = procuradorEmpresa.UsuarioID;
            return this;
        }

        internal DividaAtivaTermoConfissaoHistorico Criar()
        {
            return new DividaAtivaTermoConfissaoHistorico
            {
                SituacaoValorID = _situacaoValorID,
                DividaAtivaTermoConfissao = _dividaAtivaTermoConfissao,
                AcaoValorID = _acaoValorID,
                DataAssinatura = _dataAssinatura,
                DataSolicitacaoAssinatura = _dataSolicitacaoAssinatura,
                DividaAtivaTermoConfissaoHistoricoID = _dividaAtivaTermoConfissaoHistoricoID,
                DividaAtivaTermoConfissaoID = _dividaAtivaTermoConfissaoID,
                Colaborador = _colaborador,
                PrimeiraTestemunha = _primeiraTestemunha,
                ColaboradorID = _colaboradorID,
                RepresentanteLegal = _procuradorEmpresa,
                SegundaTestemunha = _segundaTestemunha,
                UsuarioPrimeiraTestemunhaID = _usuarioPrimeiraTestemunhaID,
                UsuarioRepresentanteLegalID = _usuarioProcuradorEmpresaID,
                UsuarioSegundaTestemunhaID = _usuarioSegundaTestemunhaID
            };
        }
    }
}