namespace Test.Logic.Builders.Autenticacao
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Autenticacao;
    using Domain.Logic.Entities.Autenticacao;
    using System.Collections.Generic;

    internal class MetodoBuilder
    {
        private int _metodoID;
        private int? _metodoPaiID;
        private string _nomeApresentacao;
        private string _acao;
        private string _controle;
        private string _urlAcesso;
        private EOperacao _operacaoID;
        private ESituacao _situacaoID;
        private int _ordem;
        private bool _visivel;
        private string _alias;
        private int _moduloID;
        private Metodo _metodoPai;
        private Modulo _modulo;
        private readonly List<Metodo> _metodosFilhos = new List<Metodo>();
        private readonly List<PerfilMetodo> _perfils = new List<PerfilMetodo>();

        internal static MetodoBuilder CriarUmNovoMetodo()
        {
            return new MetodoBuilder();
        }

        internal MetodoBuilder ComMetodoID(int metodoID)
        {
            _metodoID = metodoID;
            return this;
        }

        internal MetodoBuilder ComMetodoPaiID(int metodoPaiID)
        {
            _metodoPaiID = metodoPaiID;
            return this;
        }

        internal MetodoBuilder ComMetodoPai(Metodo metodoPai)
        {
            _metodoPaiID = metodoPai.MetodoID;
            _metodoPai = metodoPai;
            return this;
        }

        internal MetodoBuilder ComNomeApresentacao(string nomeApresentacao)
        {
            _nomeApresentacao = nomeApresentacao;
            return this;
        }

        internal MetodoBuilder ComAcao(string acao)
        {
            _acao = acao;
            return this;
        }

        internal MetodoBuilder ComControle(string controle)
        {
            _controle = controle;
            return this;
        }

        internal MetodoBuilder ComUrlAcesso(string urlAcesso)
        {
            _urlAcesso = urlAcesso;
            return this;
        }

        internal MetodoBuilder ComOperacao(EOperacao operacaoID)
        {
            _operacaoID = operacaoID;
            return this;
        }

        internal MetodoBuilder ComSituacao(ESituacao situacaoID)
        {
            _situacaoID = situacaoID;
            return this;
        }

        internal MetodoBuilder ComOrdem(int ordem)
        {
            _ordem = ordem;
            return this;
        }

        internal MetodoBuilder SendoVisivel()
        {
            _visivel = true;
            return this;
        }

        internal MetodoBuilder ComAlias(string alias)
        {
            _alias = alias;
            return this;
        }

        internal MetodoBuilder ComModuloID(int moduloID)
        {
            _moduloID = moduloID;
            return this;
        }

        internal MetodoBuilder ComModulo(Modulo modulo)
        {
            _modulo = modulo;
            _moduloID = modulo.ModuloID;
            return this;
        }

        internal MetodoBuilder AdicionarMetodoFilho(Metodo metodo)
        {
            _metodosFilhos.Add(metodo);
            return this;
        }

        internal MetodoBuilder AdicionarPerfilMetodo(PerfilMetodo perfilMetodo)
        {
            _perfils.Add(perfilMetodo);
            return this;
        }

        internal Metodo Criar()
        {
            return new Metodo
            {
                Acao = _acao,
                Alias = _alias,
                Controle = _controle,
                MetodoID = _metodoID,
                MetodoPai = _metodoPai,
                MetodoPaiID = _metodoPaiID,
                MetodosFilhos = _metodosFilhos,
                Modulo = _modulo,
                ModuloID = _moduloID,
                NomeApresentacao = _nomeApresentacao,
                OperacaoID = _operacaoID,
                Ordem = _ordem,
                Perfils = _perfils,
                SituacaoID = _situacaoID,
                UrlAcesso = _urlAcesso,
                Visivel = _visivel
            };
        }
    }
}