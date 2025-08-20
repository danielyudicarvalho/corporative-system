namespace Domain.Logic.Entities.Art
{
    using Autenticacao;
    using Cadastro.PJ;
    using ConstantTypes.Art;

    public partial class Art
    {
        public void InformarDeclaracoesEntidadeClasseLei(Art artDeclaracoesEntidadeClasseLeiTela, PessoaJuridica pessoaJuridicaContratante, UsuarioLogado usuarioLogado)
        {
            VerificaSePodeContinuarEmissao(usuarioLogado.PessoaID);
            if (!EhValido) return;

            EntidadeClasseID = artDeclaracoesEntidadeClasseLeiTela.EntidadeClasseID;
            EntidadeClasse = artDeclaracoesEntidadeClasseLeiTela.EntidadeClasse;
            Observacao = artDeclaracoesEntidadeClasseLeiTela.Observacao;
            Decreto5296 = artDeclaracoesEntidadeClasseLeiTela.Decreto5296;
            Lei9307 = artDeclaracoesEntidadeClasseLeiTela.Lei9307 ?? false;
            ConfigurarCamposEntidadeClasse();

            EstadoValidoInformarDeclaracoesEntidadeClasseLei(pessoaJuridicaContratante);
            if (!EhValido) return;

            switch (TipoArtValorID)
            {
                case ETipoArt.CARGO__FUNÇÃO:
                    ConfigurarPassoCargoFuncao(EPassoArtCargoFuncao.Passo_4________Observação_______Entidade_Classe_______Declaração_Lei_9__________307__96_e_Decreto_5__________296__04);
                    break;
                case ETipoArt.MULTIPLA_MENSAL:
                    ConfigurarPassoMultiplaMensal(EPassoArtMultiplaMensal.Passo_5________Observação_______Entidade_Classe_______Declaração_Lei_9__________307__96_e_Decreto_5__________296__04);
                    break;
                default:
                    ConfigurarPassoObraServico(EPassoArtObraServico.Passo_6________Observação_______Entidade_Classe_______Declaração_Lei_9__________307__96_e_Decreto_5__________296__04);
                    break;
            }

            AtribuirDataAtualizacaoUsuarioAtualizacao(usuarioLogado.UsuarioID);
        }

        private void EstadoValidoInformarDeclaracoesEntidadeClasseLei(PessoaJuridica pessoaJuridicaContratante)
        {
            // se o vinculo for com órgão governamental, é obrigatório concordar com o decreto
            if (!EmpresaContratadaEhOrgaoGovernamental(pessoaJuridicaContratante)) return;

            if (!Decreto5296.HasValue || !Decreto5296.Value)
                AdicionarQuebraDeRegra("ART vinculada a órgão governamental deve, obrigatoriamente, concordar com o Decreto nº 5.296/04!");
        }
        private void ConfigurarCamposEntidadeClasse()
        {
            CnpjEntidadeClasse = EntidadeClasse?.CpfCnpj;
            NomeEntidadeClasse = EntidadeClasse?.Nome;
            RazaoSocialEntidadeClasse = EntidadeClasse?.RazaoSocial;
        }
    }
}