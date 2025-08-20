namespace Domain.Logic.Entities.Art
{
    using Autenticacao;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Art;

    public partial class Art
    {
        public void InformarTipoParticipacaoTecnicaObraServico(Art artTipoParticipacaoTecnica, UsuarioLogado usuarioLogado)
        {
            VerificaSePodeContinuarEmissaoTipoParticipacaoTecnicaObraServicoOuDeclaracaoSubEmpreitada(usuarioLogado);
            if (!EhValido) return;

            TipoParticipacaoTecnicaValorID = artTipoParticipacaoTecnica.TipoParticipacaoTecnicaValorID;
            NumeroArtVinculada = artTipoParticipacaoTecnica.NumeroArtVinculada;
            ArtVinculada = artTipoParticipacaoTecnica.ArtVinculada;
            TipoVinculoParticipacaoTecnicaValorID = artTipoParticipacaoTecnica.TipoVinculoParticipacaoTecnicaValorID;

            EstadoValidoInformarTipoParticipacaoTecnica();
            if (!EhValido) return;

            ConfigurarPassoObraServico(EPassoArtObraServico.Passo_1________Tipo_Participação_Técnica);
            AtribuirDataAtualizacaoUsuarioAtualizacao(usuarioLogado.UsuarioID);
        }

        private void VerificaSePodeContinuarEmissaoTipoParticipacaoTecnicaObraServicoOuDeclaracaoSubEmpreitada(UsuarioLogado usuarioLogado)
        {
            VerificaSePodeContinuarEmissao(usuarioLogado.PessoaID);
            if (!EhValido) return;

            VerificaSeEhDoTipo(ETipoArt.OBRA_SERVIÇO);
        }
        private void EstadoValidoInformarTipoParticipacaoTecnica()
        {
            if (!TipoParticipacaoTecnicaValorID.HasValue)
                AdicionarQuebraDeRegra("Obrigatório informar o tipo da participação técnica!");
            else if (TipoArtValorID == ETipoArt.OBRA_SERVIÇO)
            {
                switch (TipoParticipacaoTecnicaValorID)
                {
                    case ETipoParticipacaoTecnica.INDIVIDUAL:
                        if (!string.IsNullOrWhiteSpace(NumeroArtVinculada) && !TipoVinculoParticipacaoTecnicaValorID.HasValue)
                        {
                            AdicionarQuebraDeRegra("Obrigatório informar o tipo do vínculo!");
                            return;
                        }
                        break;
                    case ETipoParticipacaoTecnica.COAUTORIA_VINCULADA:
                    case ETipoParticipacaoTecnica.CORRESPONSABILIDADE_VINCULADA:
                    case ETipoParticipacaoTecnica.EQUIPE_VINCULADA:
                        if (string.IsNullOrWhiteSpace(NumeroArtVinculada))
                            AdicionarQuebraDeRegra($"Para os tipos {ETipoParticipacaoTecnica.COAUTORIA_VINCULADA.Descricao()}, {ETipoParticipacaoTecnica.CORRESPONSABILIDADE_VINCULADA.Descricao()} ou {ETipoParticipacaoTecnica.EQUIPE_VINCULADA.Descricao()}, o número da ART vinculada dev ser informado!");

                        if (ArtVinculada == null)
                            AdicionarQuebraDeRegra($"A ART {NumeroArtVinculada} não está cadastrada na base do CREA-MS!");
                        else
                        {
                            ArtVinculada.VerificaSePoseSerVinculada(this);
                            if (!ArtVinculada.EhValido) AdicionarQuebrasDeRegra(ArtVinculada.ObterMensagens());
                        }
                        break;
                }
            }
            else if (TipoArtValorID == ETipoArt.MULTIPLA_MENSAL && TipoParticipacaoTecnicaValorID != ETipoParticipacaoTecnica.INDIVIDUAL)
                AdicionarQuebraDeRegra("O tipo da participação técnica deve ser individual quando a ART for de multipla mensal!");

            if (!string.IsNullOrWhiteSpace(NumeroArtVinculada) && Numero == NumeroArtVinculada)
                AdicionarQuebraDeRegra("O número da ART não pode ser o número da própria ART em emissão!");
        }
        private void VerificaSePoseSerVinculada(Art art)
        {
            VerificaSeEstaComSituacao(ESituacaoART.ATIVA);

            if (TipoArtValorID != ETipoArt.OBRA_SERVIÇO)
                AdicionarQuebraDeRegra($"A ART de número {art.NumeroArtVinculada} é do Tipo {TipoArtValorID.Descricao()}, só é permitido vincular a ART do Tipo {ETipoArt.OBRA_SERVIÇO.Descricao()}!");

            if (ArtComplementarID.HasValue)
                AdicionarQuebraDeRegra("Não é permitido vincular a ART a uma outra do tipo complementar!");

            switch (art.TipoParticipacaoTecnicaValorID ?? 0)
            {
                case ETipoParticipacaoTecnica.COAUTORIA_VINCULADA:
                    if (TipoParticipacaoTecnicaValorID != ETipoParticipacaoTecnica.COAUTOR)
                        AdicionarQuebraDeRegra($"A ART de número {art.NumeroArtVinculada} não é do tipo {ETipoParticipacaoTecnica.COAUTOR.Descricao()}!");
                    break;
                case ETipoParticipacaoTecnica.CORRESPONSABILIDADE_VINCULADA:
                    if (TipoParticipacaoTecnicaValorID != ETipoParticipacaoTecnica.CORRESPONSABILIDADE)
                        AdicionarQuebraDeRegra($"A ART de número {art.NumeroArtVinculada} não é do tipo {ETipoParticipacaoTecnica.CORRESPONSABILIDADE.Descricao()}!");
                    break;
                case ETipoParticipacaoTecnica.EQUIPE_VINCULADA:
                    if (TipoParticipacaoTecnicaValorID != ETipoParticipacaoTecnica.EQUIPE)
                        AdicionarQuebraDeRegra($"A ART de número {art.NumeroArtVinculada} não é do tipo {ETipoParticipacaoTecnica.EQUIPE.Descricao()}!");
                    break;
                case ETipoParticipacaoTecnica.INDIVIDUAL:
                    if (TipoParticipacaoTecnicaValorID != ETipoParticipacaoTecnica.INDIVIDUAL)
                        AdicionarQuebraDeRegra($"A ART de número {art.NumeroArtVinculada} não é do tipo {ETipoParticipacaoTecnica.INDIVIDUAL.Descricao()}!");
                    break;
            }
        }
    }
}