namespace Test.Logic.Builders.DividaAtiva
{
    using Domain.Logic.Entities.Cadastro.Arquivo;
    using Domain.Logic.Entities.GestaoPessoal.Colaborador;
    using Domain.Logic.Entities.Poco.DividaAtiva.TermoConfissao;

    internal class SolicitarAssinaturaDividaAtivaTermoConfissaoBuilder
    {
        private int _dividaAtivaTermoConfissaoID;
        private int _colaboradorID;
        private int _usuarioPrimeiraTestemunhaID;
        private int _usuarioSegundaTestemunhaID;
        private int? _usuarioProcuradorEmpresaID;
        private Anexo _anexo;
        private Colaborador _colaborador;

        internal static SolicitarAssinaturaDividaAtivaTermoConfissaoBuilder CriarUmaNovaSolicitarAssinaturaDividaAtivaTermoConfissao()
        {
            return new SolicitarAssinaturaDividaAtivaTermoConfissaoBuilder();
        }

        internal SolicitarAssinaturaDividaAtivaTermoConfissaoBuilder ComDividaAtivaTermoConfissaoID(int dividaAtivaTermoConfissaoID)
        {
            _dividaAtivaTermoConfissaoID = dividaAtivaTermoConfissaoID;
            return this;
        }

        internal SolicitarAssinaturaDividaAtivaTermoConfissaoBuilder ComColaboradorID(int colaboradorID)
        {
            _colaboradorID = colaboradorID;
            return this;
        }

        internal SolicitarAssinaturaDividaAtivaTermoConfissaoBuilder ComColaborador(Colaborador colaborador)
        {
            _colaborador = colaborador;
            _colaboradorID = colaborador.ColaboradorID;
            return this;
        }

        internal SolicitarAssinaturaDividaAtivaTermoConfissaoBuilder ComUsuarioPrimeiraTestemunhaID(int usuarioPrimeiraTestemunhaID)
        {
            _usuarioPrimeiraTestemunhaID = usuarioPrimeiraTestemunhaID;
            return this;
        }

        internal SolicitarAssinaturaDividaAtivaTermoConfissaoBuilder ComUsuarioSegundaTestemunhaID(int usuarioSegundaTestemunhaID)
        {
            _usuarioSegundaTestemunhaID = usuarioSegundaTestemunhaID;
            return this;
        }

        internal SolicitarAssinaturaDividaAtivaTermoConfissaoBuilder ComUsuarioProcuradorEmpresaID(int usuarioProcuradorEmpresaID)
        {
            _usuarioProcuradorEmpresaID = usuarioProcuradorEmpresaID;
            return this;
        }

        internal SolicitarAssinaturaDividaAtivaTermoConfissaoBuilder ComAnexo(Anexo anexo)
        {
            _anexo = anexo;
            return this;
        }

        internal SolicitarAssinaturaDividaAtivaTermoConfissaoPoco Criar()
        {
            return new SolicitarAssinaturaDividaAtivaTermoConfissaoPoco
            {
                DividaAtivaTermoConfissaoID = _dividaAtivaTermoConfissaoID,
                ColaboradorID = _colaboradorID,
                Colaborador = _colaborador,
                UsuarioPrimeiraTestemunhaID = _usuarioPrimeiraTestemunhaID,
                UsuarioSegundaTestemunhaID = _usuarioSegundaTestemunhaID,
                UsuarioRepresentanteLegalID = _usuarioProcuradorEmpresaID,
                Anexo = _anexo
            };
        }
    }
}