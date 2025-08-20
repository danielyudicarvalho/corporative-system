namespace Domain.Logic.Entities.Art
{
    using Autenticacao;
    using Commons.Util;
    using ConstantTypes.Art;
    using System.Collections.Generic;
    using System.Linq;

    public partial class Art
    {
        public void VerificaSeContratantePertenceArt(IList<int> contratantes)
        {
            if (contratantes == null) return;

            if (contratantes.Any(x => Contratantes.All(t => t.ContratanteArtID != x)))
                AdicionarQuebraDeRegra("Contratantes não pertencem a art!");
        }

        public void AdicionarOuEditarContratanteMultiplaMensal(ContratanteArt contratanteTela, UsuarioLogado usuarioLogado)
        {
            VerificaSePodeContinuarEmissaoContratanteMultiplaMensal(usuarioLogado);
            if (!EhValido) return;

            if (contratanteTela.ContratanteArtID != 0)
            {
                var contratante = Contratantes.FirstOrDefault(c => c.ContratanteArtID == contratanteTela.ContratanteArtID);
                if (contratante == null)
                {
                    AdicionarQuebraDeRegra("Não foi possível obter o contratante para a atualização!");
                    return;
                }

                contratante.CopiarDadosContratanteMultiplaMensalTela(contratanteTela);
                contratante.EstadoValidoContratanteMultiplaMensal();
                if (contratante.EhValido)
                {
                    AtribuirDataAtualizacaoUsuarioAtualizacao(usuarioLogado.UsuarioID);
                    return;
                }

                AdicionarQuebrasDeRegra(contratante.ObterMensagens());
                return;
            }

            contratanteTela.Art = this;
            contratanteTela.EstadoValidoContratanteMultiplaMensal();
            if (contratanteTela.EhValido)
            {
                Contratantes.Add(contratanteTela);
                AtribuirDataAtualizacaoUsuarioAtualizacao(usuarioLogado.UsuarioID);
                return;
            }

            AdicionarQuebrasDeRegra(contratanteTela.ObterMensagens());
        }

        public void RemoverContratanteMultiplaMensal(int contratanteArtID, UsuarioLogado usuarioLogado)
        {
            VerificaSePodeContinuarEmissaoContratanteMultiplaMensal(usuarioLogado);
            if (!EhValido) return;

            var contratante = ObterContratantePorID(contratanteArtID);
            if (contratante == null)
            {
                AdicionarQuebraDeRegra("Não foi possível obter o contratante!");
                return;
            }

            contratante.MarcarParaExcluir();
        }

        public void InformarContratanteMultiplaMensal(UsuarioLogado usuarioLogado)
        {
            VerificaSePodeContinuarEmissaoContratanteMultiplaMensal(usuarioLogado);
            if (!EhValido) return;

            VerificaSePossuiContratanteInformado();
            if (!EhValido) return;

            ConfigurarPassoMultiplaMensal(EPassoArtMultiplaMensal.Passo_3________Contratantes);
            AtribuirDataAtualizacaoUsuarioAtualizacao(usuarioLogado.UsuarioID);
        }

        public void AdicionarQuantidadeAtividadeContratanteMultiplaMensal(ContratanteArt contratanteTela, UsuarioLogado usuarioLogado)
        {
            VerificaSePodeContinuarEmissaoContratanteMultiplaMensal(usuarioLogado);
            if (!EhValido) return;

            var contratante = ObterContratantePorID(contratanteTela.ContratanteArtID);
            if (contratante == null)
            {
                AdicionarQuebraDeRegra("Não foi possível obter o contratante!");
                return;
            }

            contratante.AdicionarQuantidadeAtividade(contratanteTela);
            if (!contratante.EhValido) AdicionarQuebrasDeRegra(contratante.ObterMensagens());
        }

        public void InformarQuantidadeAtividadeMultiplaMensal(UsuarioLogado usuarioLogado)
        {
            VerificaSePodeInformarQuantidadeAtividadeMultiplaMensal(usuarioLogado);
            if (!EhValido) return;

            ConfigurarPassoMultiplaMensal(EPassoArtMultiplaMensal.Passo_4________Quantidades_para_as_Atividades);
            AtribuirDataAtualizacaoUsuarioAtualizacao(usuarioLogado.UsuarioID);
        }

        private void VerificaSePodeContinuarEmissaoContratanteMultiplaMensal(UsuarioLogado usuarioLogado)
        {
            VerificaSePodeContinuarEmissao(usuarioLogado.PessoaID);
            if (!EhValido) return;

            VerificaSeEhDoTipo(ETipoArt.MULTIPLA_MENSAL);
        }
        private void VerificaSePodeInformarQuantidadeAtividadeMultiplaMensal(UsuarioLogado usuarioLogado)
        {
            VerificaSePodeContinuarEmissaoContratanteMultiplaMensal(usuarioLogado);
            if (!EhValido) return;

            VerificaSePossuiContratanteInformado();
            if (!EhValido) return;

            VerificaSeFoiInformadoAoMenosUmaAtividadeTecnica();
            if (!EhValido) return;

            VerificaSeContratantePossuiQuantidadeInformadaParaAsAtividadesTecnicas();
        }

        private void VerificaSeContratantePossuiQuantidadeInformadaParaAsAtividadesTecnicas()
        {
            var contratantesSemQuantidadeInformada = Contratantes.Where(item => !item.QuantidadeAtividades.Any() || item.QuantidadeAtividades.Count != item.Art.AtividadesTecnicas.Count).Aggregate(string.Empty, (current, item) => current + $"{item.CpfCnpjContratante.FormatarIeCpfCnpj()} - {item.NomeContratante};");
            if (string.IsNullOrEmpty(contratantesSemQuantidadeInformada)) return;

            AdicionarQuebraDeRegra($"É obrigatório informar a quantidade de todas as atividades para cada contratante! Contratantes com quantidades divergentes: {contratantesSemQuantidadeInformada}");
        }
    }
}