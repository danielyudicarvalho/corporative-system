namespace Domain.Logic.Entities.Art
{
    using Autenticacao;
    using ConstantTypes.Art;

    public partial class Art
    {
        public void InformarDeclaracaoSubEmpreitada(Art artDeclaracaoSubEmpreitadaTela, UsuarioLogado usuarioLogado)
        {
            VerificaSePodeContinuarEmissaoTipoParticipacaoTecnicaObraServicoOuDeclaracaoSubEmpreitada(usuarioLogado);
            if (!EhValido) return;

            PossuiContratosSubEmpreitada = artDeclaracaoSubEmpreitadaTela.PossuiContratosSubEmpreitada;

            EstadoValidoInformarDeclaracaoSubEmpreitada();
            if (!EhValido) return;

            ConfigurarPassoObraServico(EPassoArtObraServico.Passo_7________Declaração_de_Existência_ou_não_de_SUBEMPREITADA);
            AtribuirDataAtualizacaoUsuarioAtualizacao(usuarioLogado.UsuarioID);
        }

        private void EstadoValidoInformarDeclaracaoSubEmpreitada()
        {
            if (PossuiContratosSubEmpreitada.HasValue) return;

            AdicionarQuebraDeRegra("Obrigatório informar se possui existência de contratos de subempreitada!");
        }
    }
}