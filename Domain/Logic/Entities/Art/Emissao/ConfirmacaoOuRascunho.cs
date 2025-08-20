namespace Domain.Logic.Entities.Art
{
    using Autenticacao;
    using Cadastro.PJ;
    using ConstantTypes.Art;
    using Cub;
    using System.Linq;
    using static System.DateTime;

    public partial class Art
    {
        public void SalvarRascunho(UsuarioLogado usuarioLogado)
        {
            VerificaSePodeContinuarEmissao(usuarioLogado.PessoaID);
            if (!EhValido) return;

            ConfirmarEmissaoOuSalvarRascunho(usuarioLogado.UsuarioID);
        }

        public void VerificaSePodeConfirmarEmissao(ReferenciaCalculoCub ultimaReferenciaAtiva, PessoaJuridica pessoaJuridicaContratante, UsuarioLogado usuarioLogado)
        {
            VerificaSePodeContinuarEmissao(usuarioLogado.PessoaID);
            if (!EhValido) return;

            EstadoValidoEmitir();
            if (!EhValido) return;

            VerificaSePossuiContratanteInformado();
            if (!EhValido) return;

            foreach (var contratante in Contratantes)
            {
                contratante.EstadoValido();
                if (contratante.EhValido) continue;

                AdicionarQuebrasDeRegra(contratante.ObterMensagens());
            }
            if (!EhValido) return;

            EstadoValidoAtividadeTecnica(ultimaReferenciaAtiva);
            if (!EhValido) return;

            if (ArtSubstituida != null)
            {
                ArtSubstituida.VerificaSePodeSerSubstituidaNaConclusao(ArtID);
                if (!ArtSubstituida.EhValido)
                {
                    AdicionarQuebrasDeRegra(ArtSubstituida.ObterMensagens());
                    return;
                }
            }

            if (new[] { ETipoArt.OBRA_SERVIÇO, ETipoArt.MULTIPLA_MENSAL }.Contains(TipoArtValorID))
            {
                EstadoValidoInformarTipoParticipacaoTecnica();
                if (!EhValido) return;

                EstadoValidoInformarEmpresaContratada();
                if (!EhValido) return;

                if (TipoArtValorID == ETipoArt.OBRA_SERVIÇO)
                {
                    EstadoValidoInformarDeclaracaoSubEmpreitada();
                    if (!EhValido) return;
                }

                if (TipoArtValorID == ETipoArt.MULTIPLA_MENSAL)
                {
                    VerificaSeContratantePossuiQuantidadeInformadaParaAsAtividadesTecnicas();
                    if (!EhValido) return;
                }
            }

            EstadoValidoInformarDeclaracoesEntidadeClasseLei(pessoaJuridicaContratante);
            if (!EhValido) return;

            if (string.IsNullOrWhiteSpace(Numero))
                AdicionarQuebraDeRegra("Obrigatório informar o número!");

            if (!DataConclusao.HasValue || DataConclusao == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a data de conclusão!");

            if (string.IsNullOrWhiteSpace(CpfProfissional))
                AdicionarQuebraDeRegra("Obrigatório informar o cpf do profissional!");

            if (string.IsNullOrWhiteSpace(NomeProfissional))
                AdicionarQuebraDeRegra("Obrigatório informar o nome do profissional!");

            if (string.IsNullOrWhiteSpace(RnpProfissional))
                AdicionarQuebraDeRegra("Obrigatório informar o rnp do profissional!");

            if (EntidadeClasse != null)
            {
                if (string.IsNullOrWhiteSpace(CnpjEntidadeClasse))
                    AdicionarQuebraDeRegra("Obrigatório informar o cnpj da entidade classe!");

                if (string.IsNullOrWhiteSpace(RazaoSocialEntidadeClasse))
                    AdicionarQuebraDeRegra("Obrigatório informar a razão social da entidade classe!");
            }

            if (EmpresaContratada == null) return;

            if (string.IsNullOrWhiteSpace(CnpjEmpresaContratada))
                AdicionarQuebraDeRegra("Obrigatório informar o cnpj da empresa contratada!");

            if (string.IsNullOrWhiteSpace(RazaoSocialEmpresaContratada))
                AdicionarQuebraDeRegra("Obrigatório informar a razão social da empresa contratada!");
        }

        private void ConfirmarEmissaoOuSalvarRascunho(int usuarioID)
        {
            switch (TipoArtValorID)
            {
                case ETipoArt.CARGO__FUNÇÃO:
                    ConfigurarPassoCargoFuncao(EPassoArtCargoFuncao.Passo_5________Confirmação_Emissão);
                    break;
                case ETipoArt.MULTIPLA_MENSAL:
                    ConfigurarPassoMultiplaMensal(EPassoArtMultiplaMensal.Passo_6________Confirmação_Emissão);
                    break;
                default:
                    ConfigurarPassoObraServico(EPassoArtObraServico.Passo_8________Confirmação_Emissão);
                    break;
            }

            AtribuirDataAtualizacaoUsuarioAtualizacao(usuarioID);
        }
    }
}