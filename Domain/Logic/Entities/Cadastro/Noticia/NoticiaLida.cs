using System;
using Domain.Architecture;
using Domain.Logic.Entities.Autenticacao;

namespace Domain.Logic.Entities.Cadastro.Noticia
{
    public class NoticiaLida : BaseEntity
    {
        public NoticiaLida()
        {
            
        }

        public NoticiaLida(int noticiaID, int usuarioLeituraID)
        {
            NoticiaID = noticiaID;
            UsuarioLeituraID = usuarioLeituraID;
            DataLeitura = DateTime.Now;
        }

        public int NoticiaID { get; set; }
        public int UsuarioLeituraID { get; set; }
        public DateTime DataLeitura { get; set; }

        public virtual Usuario UsuarioLeitura { get; set; }
        public virtual Noticia Noticia { get; set; }
        public override bool EstadoValido()
        {
            if (UsuarioLeituraID == 0)
                AdicionarQuebraDeRegra("Informe o Usuário para leitura!");

            if(NoticiaID == 0)
                AdicionarQuebraDeRegra("Informe a Notícia!");

            return EhValido;
        }
    }
}
