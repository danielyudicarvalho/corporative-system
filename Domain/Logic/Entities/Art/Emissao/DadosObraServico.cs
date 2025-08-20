namespace Domain.Logic.Entities.Art
{
    using Autenticacao;
    using ConstantTypes.Art;
    using System.Linq;

    public partial class Art
    {
        public void InformarDadosObraServico(ObraServicoArt dadosObraServicoTela, UsuarioLogado usuarioLogado)
        {
            VerificaSePodeContinuarEmissaoDadosObraServico(usuarioLogado);
            if (!EhValido) return;

            var contratante = Contratantes.First();
            contratante.ObraServicoArt = Contratantes.First().ObraServicoArt ?? new ObraServicoArt { ContratanteArt = contratante };
            contratante.ObraServicoArt.CopiarDadosObraServicoTela(dadosObraServicoTela);

            contratante.ObraServicoArt.ContratanteArt = Contratantes.First();
            contratante.ObraServicoArt.EstadoValido();
            if (!contratante.ObraServicoArt.EhValido)
            {
                AdicionarQuebrasDeRegra(contratante.ObraServicoArt.ObterMensagens());
                return;
            }

            ConfigurarPassoObraServico(EPassoArtObraServico.Passo_4________Dados_da_Obra__Serviço);
            AtribuirDataAtualizacaoUsuarioAtualizacao(usuarioLogado.UsuarioID);
        }

        private void VerificaSePodeContinuarEmissaoDadosObraServico(UsuarioLogado usuarioLogado)
        {
            VerificaSePodeContinuarEmissao(usuarioLogado.PessoaID);
            if (!EhValido) return;

            VerificaSeEhDoTipo(ETipoArt.OBRA_SERVIÇO);
            if (!EhValido) return;

            VerificaSePossuiContratanteInformado();
        }
    }
}