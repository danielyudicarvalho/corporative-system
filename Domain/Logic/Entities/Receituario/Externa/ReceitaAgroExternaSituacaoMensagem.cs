using Domain.Architecture;
using Domain.Logic.ConstantTypes.Cadastro;
using Domain.Logic.Entities.Cadastro;

namespace Domain.Logic.Entities.Receituario.Externa
{
    public class ReceitaAgroExternaSituacaoMensagem : BaseEntity
    {

        public ReceitaAgroExternaSituacaoMensagem()
        {
            
        }

        public ReceitaAgroExternaSituacaoMensagem(EMensagemValidacao mensagemValidacao, int? recomendacaoTecnicaID)
        {
            MensagemValidacaoID = (int) mensagemValidacao;
            ReceitaAgroExternaRecomendacaoTecnicaID = recomendacaoTecnicaID;
        }

        public int ReceitaAgroExternaSituacaoMensagemID  { get; set; }
        public int ReceitaAgroExternaSituacaoID  { get; set; }
        public int MensagemValidacaoID { get; set; }
        public int? ReceitaAgroExternaRecomendacaoTecnicaID { get; set; }

        public virtual MensagemValidacao MensagemValidacao { get; set; }
        public virtual ReceitaAgroExternaSituacao SituacaoReceita { get; set; }
        public virtual ReceitaAgroExternaRecomendacaoTecnica RecomendacaoTecnica { get; set; }


        public override bool EstadoValido()
        {
            if(MensagemValidacaoID <=0)
                AdicionarQuebraDeRegra("Informe a mensagem de validação!");

            if(ReceitaAgroExternaRecomendacaoTecnicaID.HasValue && ReceitaAgroExternaRecomendacaoTecnicaID <=0)
                AdicionarQuebraDeRegra("Informe  a recomendação técnica!");

            return EhValido;
        }
    }
}
