namespace Domain.Logic.Entities.DividaAtiva
{
    using Architecture;
    using Autenticacao;
    using ConstantTypes.DividaAtiva;
    using System;
    using static System.DateTime;

    public class DividaAtivaAtualizacaoPasso : BaseEntity
    {
        public DividaAtivaAtualizacaoPasso() { }

        public DividaAtivaAtualizacaoPasso(int usuarioID, EPassoDividaAtiva passo)
        {
            UsuarioID = usuarioID;
            PassoValorID = passo;
            Data = Now;
        }

        public int DividaAtivaAtualizacaoPassoID { get; set; }
        public int DividaAtivaID { get; set; }
        public EPassoDividaAtiva PassoValorID { get; set; }
        public int UsuarioID { get; set; }
        public DateTime Data { get; set; }

        public virtual DividaAtiva DividaAtiva { get; set; }
        public virtual Usuario Usuario { get; set; }

        public override bool EstadoValido()
        {
            if (UsuarioID <= 0)
                AdicionarQuebraDeRegra("Informe o usuário de cadastro!");

            if (PassoValorID <= 0)
                AdicionarQuebraDeRegra("Informe o passo!");

            if (Data == MinValue)
                AdicionarQuebraDeRegra("Informe a data!");

            return EhValido;
        }
    }
}