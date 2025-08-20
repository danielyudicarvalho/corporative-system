namespace Test.Logic.Builders.Cadastro
{
    using Domain.Logic.Entities.Administracao;
    using Domain.Logic.Entities.Cadastro;

    internal class CnaeBuilder
    {
        private int _cnaeID;
        private int _versaoID;
        private string _classe;
        private string _denominacao;
        private Versao _versao;

        internal static CnaeBuilder CriarUmNovoCnae()
        {
            return new CnaeBuilder();
        }

        internal CnaeBuilder ComCnaeID(int cnaeID)
        {
            _cnaeID = cnaeID;
            return this;
        }

        internal CnaeBuilder ComVersaoID(int versaoID)
        {
            _versaoID = versaoID;
            return this;
        }

        internal CnaeBuilder ComVersao(Versao versao)
        {
            _versao = versao;
            _versaoID = versao.VersaoID;
            return this;
        }

        internal CnaeBuilder ComClasse(string classe)
        {
            _classe = classe;
            return this;
        }

        internal CnaeBuilder ComDenominacao(string denominacao)
        {
            _denominacao = denominacao;
            return this;
        }

        internal Cnae Criar()
        {
            return new Cnae
            {
                CnaeID = _cnaeID,
                VersaoID = _versaoID,
                Classe = _classe,
                Denominacao = _denominacao,
                Versao = _versao
            };
        }
    }
}