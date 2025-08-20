namespace Domain.Logic.Entities.Art.Tos
{
    using Architecture;
    using Autenticacao;
    using ConstantTypes;
    using ConstantTypes.Art;
    using System;
    using System.Linq;
    using static System.DateTime;

    public class TipoObraServicoArtHistorico : BaseEntity
    {
        public TipoObraServicoArtHistorico() { }

        public TipoObraServicoArtHistorico(TipoObraServicoArt tipoObraServico, EAcaoTOS acao, int usuarioID)
        {
            ConfigurarAcao(tipoObraServico, acao);
            AtribuirUsuarioEDataCadastro(usuarioID);
        }

        public int TipoObraServicoArtIHistoricoID { get; set; }
        public int TipoObraServicoArtID { get; set; }
        public int? NovoTipoObraServicoArtID { get; set; }
        public ESituacaoTipoObraServicoArt? SituacaoValorID { get; set; }
        public EAcaoTOS AcaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }

        public virtual TipoObraServicoArt TipoObraServicoArt { get; set; }
        public virtual TipoObraServicoArt NovoTipoObraServicoArt { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }

        internal bool PossuiAcao(EAcaoTOS[] acoes)
        {
            return acoes.Contains(AcaoValorID);
        }

        public override bool EstadoValido()
        {
            if (AcaoValorID == 0)
                AdicionarQuebraDeRegra("Informe a Ação!");

            if (AcaoValorID == EAcaoTOS.Novo_De_x_Para && !NovoTipoObraServicoArtID.HasValue)
                AdicionarQuebraDeRegra("Informe o De x Para!");

            if (PossuiAcao(new[] { EAcaoTOS.Ativado, EAcaoTOS.Novo, EAcaoTOS.Cancelado }) && !SituacaoValorID.HasValue)
                AdicionarQuebraDeRegra("Informe a Situação!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Informe o Usuário de Cadastro!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Informe a Data do Cadastro!");

            return EhValido;
        }

        private void ConfigurarAcao(TipoObraServicoArt tipoObraServico, EAcaoTOS acao)
        {
            AcaoValorID = acao;
            switch (acao)
            {
                case EAcaoTOS.Novo:
                case EAcaoTOS.Cancelado:
                case EAcaoTOS.Ativado:
                    SituacaoValorID = tipoObraServico.SituacaoValorID;
                    break;
                case EAcaoTOS.Novo_De_x_Para:
                case EAcaoTOS.Cancelamento_De_x_Para:
                    NovoTipoObraServicoArtID = tipoObraServico.NovoTipoObraServicoArtID;
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(AcaoValorID), AcaoValorID, null);
            }
        }
        private void AtribuirUsuarioEDataCadastro(int usuarioID)
        {
            UsuarioCadastroID = usuarioID;
            DataCadastro = Now;
        }
    }
}