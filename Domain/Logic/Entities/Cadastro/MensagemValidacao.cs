using System;
using Domain.Architecture;
using Domain.Logic.ConstantTypes;

namespace Domain.Logic.Entities.Cadastro
{
    public class MensagemValidacao : BaseEntity
    {
        public int MensagemValidacaoID { get; set; }

        public string Mensagem { get; set; }
        public EGrupoMensagemValidacao GrupoMensagemValorID { get; set; }

        public int UsuarioCadastroID { get; set; }

        public ESituacao SituacaoValorID { get; set; } 

        public DateTime DataCadastro  { get; set; }

        public int? UsuarioAtualizacaoID { get; set; }

        public DateTime? DataAtualizacao { get; set; }

        public override bool EstadoValido()
        {
            if(string.IsNullOrEmpty(Mensagem))
                AdicionarQuebraDeRegra("Informe a mensagem!");

            if(GrupoMensagemValorID == 0)
                AdicionarQuebraDeRegra("Informe o grupo mensagem!");

            if (SituacaoValorID == 0)
                AdicionarQuebraDeRegra("Informe a situação!");

            if (DataCadastro == DateTime.MinValue)
                AdicionarQuebraDeRegra("Informe a data de cadastro!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Informe o usuário de cadastro!");

            return EhValido;
        }
    }
}
