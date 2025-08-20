namespace Domain.Logic.Entities.DividaAtiva.TermoConfissao
{
    using Architecture;
    using Autenticacao;
    using ConstantTypes;
    using ConstantTypes.DividaAtiva;
    using GestaoPessoal.Colaborador;
    using System;
    using System.Linq;
    using static System.DateTime;
    public class DividaAtivaTermoConfissaoHistorico : BaseEntity
    {
        public DividaAtivaTermoConfissaoHistorico() { }

        internal DividaAtivaTermoConfissaoHistorico(EAcaoDividaAtivaTermoConfissao acaoValorID, int usuarioID)
        {
            AcaoValorID = acaoValorID;
            UsuarioCadastroID = usuarioID;
            DataCadastro = Now;
        }

        public int DividaAtivaTermoConfissaoHistoricoID { get; set; }
        public int DividaAtivaTermoConfissaoID { get; set; }
        public EAcaoDividaAtivaTermoConfissao AcaoValorID { get; set; }
        public DateTime? DataSolicitacaoAssinatura { get; set; }
        public DateTime? DataAssinatura { get; set; }
        public int? ColaboradorID { get; set; }
        public int? UsuarioPrimeiraTestemunhaID { get; set; }
        public int? UsuarioSegundaTestemunhaID { get; set; }
        public int? UsuarioRepresentanteLegalID { get; set; }
        public string IdentificacaoRepresentanteLegal { get; set; }
        public int? UsuarioDevedorID { get; set; }

        public ESituacaoDividaAtivaTermoConfissao? SituacaoValorID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int UsuarioCadastroID { get; set; }

        public virtual DividaAtivaTermoConfissao DividaAtivaTermoConfissao { get; set; }
        public virtual Colaborador Colaborador { get; set; }
        public virtual Usuario PrimeiraTestemunha { get; set; }
        public virtual Usuario SegundaTestemunha { get; set; }
        public virtual Usuario RepresentanteLegal { get; set; }
        public virtual Usuario UsuarioDevedor { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }

        public bool AcaoPodeSerDetalhada => new[] { EAcaoDividaAtivaTermoConfissao.Informar_Assinadores, EAcaoDividaAtivaTermoConfissao.Assinado }.Contains(AcaoValorID);

        public override bool EstadoValido()
        {
            if (DividaAtivaTermoConfissao == null)
                AdicionarQuebraDeRegra("Obrigatório informar o Termo de Confissão!");

            if (AcaoValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a Ação!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a Data de Cadastro!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o Usuário de Cadastro!");

            switch (AcaoValorID)
            {
                case EAcaoDividaAtivaTermoConfissao.Cancelado:
                case EAcaoDividaAtivaTermoConfissao.Novo:
                case EAcaoDividaAtivaTermoConfissao.Rescindido:
                case EAcaoDividaAtivaTermoConfissao.Situação_Atualizada:
                    EstadoValidoHistoricoNovoOuCanceladoOuRescindido();
                    break;
                case EAcaoDividaAtivaTermoConfissao.Informar_Assinadores:
                    EstadoValidoHistoricoAssinaturaSolicitada();
                    break;
                case EAcaoDividaAtivaTermoConfissao.Assinado:
                    EstadoValidoHistoricoAssinado();
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(AcaoValorID), AcaoValorID, null);
            }

            return EhValido;
        }

        internal void CriarHistorico(DividaAtivaTermoConfissao dividaAtivaTermoConfissao)
        {
            DividaAtivaTermoConfissao = dividaAtivaTermoConfissao;

            switch (AcaoValorID)
            {
                case EAcaoDividaAtivaTermoConfissao.Cancelado:
                case EAcaoDividaAtivaTermoConfissao.Novo:
                case EAcaoDividaAtivaTermoConfissao.Rescindido:
                case EAcaoDividaAtivaTermoConfissao.Situação_Atualizada:
                    CriarHistoricoNovoOuCancelado();
                    break;
                case EAcaoDividaAtivaTermoConfissao.Informar_Assinadores:
                    CriarHistoricoAssinaturaSolicitada();
                    break;
                case EAcaoDividaAtivaTermoConfissao.Assinado:
                    CriarHistoricoAssinado();
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(AcaoValorID), AcaoValorID, null);
            }
        }

        private void CriarHistoricoNovoOuCancelado()
        {
            SituacaoValorID = DividaAtivaTermoConfissao.SituacaoValorID;
        }
        private void CriarHistoricoAssinaturaSolicitada()
        {
            Colaborador = DividaAtivaTermoConfissao.Colaborador;
            Colaborador = DividaAtivaTermoConfissao.Colaborador;
            ColaboradorID = DividaAtivaTermoConfissao.ColaboradorID;
            PrimeiraTestemunha = DividaAtivaTermoConfissao.PrimeiraTestemunha;
            UsuarioPrimeiraTestemunhaID = DividaAtivaTermoConfissao.UsuarioPrimeiraTestemunhaID;
            SegundaTestemunha = DividaAtivaTermoConfissao.SegundaTestemunha;
            UsuarioSegundaTestemunhaID = DividaAtivaTermoConfissao.UsuarioSegundaTestemunhaID;
            RepresentanteLegal = DividaAtivaTermoConfissao.RepresentanteLegal;
            UsuarioRepresentanteLegalID = DividaAtivaTermoConfissao.UsuarioRepresentanteLegalID;
            IdentificacaoRepresentanteLegal = DividaAtivaTermoConfissao.IdentificacaoRepresentanteLegal;
            UsuarioDevedor = DividaAtivaTermoConfissao.UsuarioDevedor;
            UsuarioDevedorID = DividaAtivaTermoConfissao.UsuarioDevedorID;
        }
        private void CriarHistoricoAssinado()
        {
            SituacaoValorID = DividaAtivaTermoConfissao.SituacaoValorID;
            DataAssinatura = DividaAtivaTermoConfissao.DataAssinatura;
        }
        private void EstadoValidoHistoricoNovoOuCanceladoOuRescindido()
        {
            if (!SituacaoValorID.HasValue || SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a Situação do Termo!");
        }
        private void EstadoValidoHistoricoAssinaturaSolicitada()
        {
            if (ColaboradorID <= 0 || Colaborador == null)
                AdicionarQuebraDeRegra("Obrigatório informar o Colaborador!");

            if (UsuarioPrimeiraTestemunhaID <= 0 || PrimeiraTestemunha == null)
                AdicionarQuebraDeRegra("Obrigatório informar a Primeira Testemunha!");

            if (UsuarioSegundaTestemunhaID <= 0 || SegundaTestemunha == null)
                AdicionarQuebraDeRegra("Obrigatório informar a Segunda Testemunha!");

            if ((UsuarioDevedorID <= 0 || UsuarioDevedor == null) && (UsuarioRepresentanteLegalID <= 0 || RepresentanteLegal == null))
                AdicionarQuebraDeRegra("Obrigatório informar o Usuário do devedor ou seu representante lega!");
        }
        private void EstadoValidoHistoricoAssinado()
        {
            if (!SituacaoValorID.HasValue || SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a Situação do Termo!");

            if (!DataAssinatura.HasValue || DataAssinatura == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar o Data da Assinatura!");
        }
    }
}