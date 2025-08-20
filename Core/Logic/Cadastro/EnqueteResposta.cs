using System;
using Core.Logic.Autenticacao;

namespace Core.Logic.Cadastro
{
    public class EnqueteResposta
    {
        public int EnqueteRespostaID { get; set; }
        public int EnqueteID { get; set; }
        public int? RespostaID { get; set; }
        public string RespostaDiscursiva { get; set; }
        public int UsuarioID { get; set; }
        public DateTime Data { get; set; }

        public virtual Enquete Enquete { get; set; }
        public virtual Resposta Resposta { get; set; }
        public virtual Usuario Usuario { get; set; }

    }
}
