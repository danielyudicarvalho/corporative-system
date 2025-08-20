using Domain.Logic.ConstantTypes.Cadastro;
using Domain.Logic.Entities.Receituario.Externa;

namespace Test.Logic.Builders.Receituario.Externa
{
    internal class ReceitaAgroExternaSituacaoMensagemBuilder
    {
        private int receitaAgroExternaSituacaoMensagemID;
        private int receitaAgroExternaSituacaoID;
        private int mensagemValidacaoID;
        private int? receitaAgroExternaRecomendacaoTecnicaID;

        internal static ReceitaAgroExternaSituacaoMensagemBuilder CriarUmaNovaReceitaAgroExternaSituacaoMensagemBuilder()
        {
            return new ReceitaAgroExternaSituacaoMensagemBuilder();
        }

        internal ReceitaAgroExternaSituacaoMensagemBuilder ComReceitaAgroExternaSituacaoMensagemID(int receitaAgroExternaSituacaoMensagemID)
        {
            this.receitaAgroExternaSituacaoMensagemID = receitaAgroExternaSituacaoMensagemID;
            return this;
        }

        internal ReceitaAgroExternaSituacaoMensagemBuilder ComMensagemValidacaoID(EMensagemValidacao mensagemValidacao)
        {
            mensagemValidacaoID = (int) mensagemValidacao;
            return this;
        }

        internal ReceitaAgroExternaSituacaoMensagemBuilder ComReceitaAgroExternaSituacaoID(int receitaAgroExternaSituacaoID)
        {
            this.receitaAgroExternaSituacaoID = receitaAgroExternaSituacaoID;
            return this;
        }

        internal ReceitaAgroExternaSituacaoMensagemBuilder ComReceitaAgroExternaRecomendacaoTecnicaID(int receitaAgroExternaRecomendacaoTecnicaID)
        {
            this.receitaAgroExternaRecomendacaoTecnicaID = receitaAgroExternaRecomendacaoTecnicaID;
            return this;
        }

        internal ReceitaAgroExternaSituacaoMensagem Criar()
        {
            return new ReceitaAgroExternaSituacaoMensagem
            {
                ReceitaAgroExternaRecomendacaoTecnicaID = receitaAgroExternaRecomendacaoTecnicaID,
                ReceitaAgroExternaSituacaoID = receitaAgroExternaSituacaoID,
                MensagemValidacaoID =  mensagemValidacaoID,
                ReceitaAgroExternaSituacaoMensagemID =  receitaAgroExternaSituacaoMensagemID

            };
        }
    }
}
