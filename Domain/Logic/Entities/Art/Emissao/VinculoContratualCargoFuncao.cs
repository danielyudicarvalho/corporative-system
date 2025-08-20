namespace Domain.Logic.Entities.Art
{
    using Autenticacao;
    using ConstantTypes.Art;
    using System.Linq;

    public partial class Art
    {
        public void InformarVinculoContratualCargoFuncao(VinculoContratual vinculoContratualTela, UsuarioLogado usuarioLogado)
        {
            VerificaSePodeContinuarEmissaoVinculoContratualCargoFuncao(usuarioLogado);
            if (!EhValido) return;

            var contratante = Contratantes.First();
            contratante.VinculoContratual = contratante.VinculoContratual ?? new VinculoContratual { ContratanteArt = contratante };
            contratante.VinculoContratual.CopiarDadosVinculoContratualTela(vinculoContratualTela);

            contratante.VinculoContratual.ContratanteArt = Contratantes.First();
            contratante.VinculoContratual.EstadoValido();
            if (!contratante.VinculoContratual.EhValido)
            {
                AdicionarQuebrasDeRegra(contratante.VinculoContratual.ObterMensagens());
                return;
            }

            ConfigurarPassoCargoFuncao(EPassoArtCargoFuncao.Passo_2________Vínculo_Contratual);
            AtribuirDataAtualizacaoUsuarioAtualizacao(usuarioLogado.UsuarioID);
        }

        private void VerificaSePodeContinuarEmissaoVinculoContratualCargoFuncao(UsuarioLogado usuarioLogado)
        {
            VerificaSePodeContinuarEmissao(usuarioLogado.PessoaID);
            if (!EhValido) return;

            VerificaSeEhDoTipo(ETipoArt.CARGO__FUNÇÃO);
            if (!EhValido) return;

            VerificaSePossuiContratanteInformado();
        }
    }
}