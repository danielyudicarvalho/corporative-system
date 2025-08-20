namespace Domain.Logic.Entities.Poco.DividaAtiva.TermoConfissao
{
    using Architecture;
    using Domain.Logic.Entities.Autenticacao;
    using Cadastro.Arquivo;
    using Entities.GestaoPessoal.Colaborador;

    public class SolicitarAssinaturaDividaAtivaTermoConfissaoPoco : BaseEntity
    {
        public int DividaAtivaTermoConfissaoID { get; set; }
        public int ColaboradorID { get; set; }
        public int UsuarioPrimeiraTestemunhaID { get; set; }
        public int UsuarioSegundaTestemunhaID { get; set; }
        public int? UsuarioRepresentanteLegalID { get; set; }
        public string IdentificacaoRepresentanteLegal { get; set; }
        public bool ProprioDevedorVaiAssinar { get; set; }
        public Anexo Anexo { get; set; }
        public Colaborador Colaborador { get; set; }
        public Usuario PrimeiraTestemunha { get; set; }
        public Usuario SegundaTestemunha { get; set; }
        public Usuario RepresentanteLegal { get; set; }

        public override bool EstadoValido()
        {
            if (Anexo?.Arquivo == null)
                AdicionarQuebraDeRegra("Obrigatório informar o PDF do Termo de Confissão!");

            return EhValido;
        }
    }
}