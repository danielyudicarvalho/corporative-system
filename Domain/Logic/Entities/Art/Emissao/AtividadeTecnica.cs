namespace Domain.Logic.Entities.Art
{
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Art;
    using Cub;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    public partial class Art
    {
        public IEnumerable<AtividadeTecnicaArt> ObterAtividadesTecnicasSemDeXParaOuCodigoCONFEA()
        {
            return AtividadesTecnicas.Where(x => !x.AtividadePossuiDeXParaOuCodigoCONFEA());
        }

        internal void VerificaSeFoiInformadoAoMenosUmaAtividadeTecnica()
        {
            if (!AtividadesTecnicas.Any())
                AdicionarQuebraDeRegra("Obrigatório informar ao menos uma Atividade Técnica!");
        }

        public void AdicionarAtividadeTecnica(AtividadeTecnicaArt atividade, int usuarioID)
        {
            VerificaSeAtividadeTecnicaJaFoiInformada(atividade);
            VerificaSeJaExisteAtividadeCargoFuncao(atividade);
            if (!EhValido) return;

            atividade.Art = this;
            if (atividade.EstadoValido())
            {
                AtividadesTecnicas.Add(atividade);
                AtribuirPassoAtividadeTecnica();
                AtribuirDataAtualizacaoUsuarioAtualizacao(usuarioID);
            }
            else
                AdicionarQuebrasDeRegra(atividade.ObterMensagens());
        }

        public void EditarAtividadeTecnica(AtividadeTecnicaArt atividade, int usuarioID)
        {
            VerificaSeEstaComSituacao(ESituacaoART.PENDENTE);
            if (!EhValido) return;

            var atividadeBD = AtividadesTecnicas.FirstOrDefault(x => x.AtividadeTecnicaArtID == atividade.AtividadeTecnicaArtID);
            if (atividadeBD == null)
            {
                AdicionarQuebraDeRegra("Atividade não encontrada!");
                return;
            }

            atividadeBD.Editar(atividade);

            VerificaSeAtividadeTecnicaJaFoiInformada(atividadeBD);
            VerificaSeJaExisteAtividadeCargoFuncao(atividadeBD);
            if (atividadeBD.EstadoValido())
            {
                AtribuirPassoAtividadeTecnica();
                AtribuirDataAtualizacaoUsuarioAtualizacao(usuarioID);
            }
            else
                AdicionarQuebrasDeRegra(atividadeBD.ObterMensagens());
        }

        public void ExcluirAtividadeTecnica(int atividadeTecnicaArtID, int usuarioID)
        {
            var atividade = AtividadesTecnicas.FirstOrDefault(x => x.AtividadeTecnicaArtID == atividadeTecnicaArtID);
            if (atividade == null)
            {
                AdicionarQuebraDeRegra("Atividade não encontrada!");
                return;
            }

            atividade.RemoverAtividade();
            AtribuirPassoAtividadeTecnica();
            AtribuirDataAtualizacaoUsuarioAtualizacao(usuarioID);
        }

        internal void EstadoValidoAtividadeTecnica(ReferenciaCalculoCub ultimaReferenciaAtiva)
        {
            VerificaSeFoiInformadoAoMenosUmaAtividadeTecnica();
            if (!EhValido) return;

            foreach (var atividade in AtividadesTecnicas)
            {
                if (atividade.EstadoValido()) continue;

                AdicionarQuebrasDeRegra(atividade.ObterMensagens());
            }
            if (!EhValido) return;

            ValidarValorDoContratoCub(ultimaReferenciaAtiva);
        }

        private void AtribuirPassoAtividadeTecnica()
        {
            switch (TipoArtValorID)
            {
                case ETipoArt.OBRA_SERVIÇO:
                    ConfigurarPassoObraServico(EPassoArtObraServico.Passo_5________Atividade_Técnica);
                    break;
                case ETipoArt.MULTIPLA_MENSAL:
                    ConfigurarPassoMultiplaMensal(EPassoArtMultiplaMensal.Passo_2________Atividade_Técnica);
                    break;
                case ETipoArt.CARGO__FUNÇÃO:
                    ConfigurarPassoCargoFuncao(EPassoArtCargoFuncao.Passo_3________Atividade_Técnica);
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }
        private void VerificaSeAtividadeTecnicaJaFoiInformada(AtividadeTecnicaArt atividade)
        {
            if (AtividadesTecnicas.Any(x => x.AtividadeTecnicaArtID != atividade.AtividadeTecnicaArtID && x.NivelOperacaoArtID == atividade.NivelOperacaoArtID && x.TipoObraServicoArtID == atividade.TipoObraServicoArtID && x.AtividadeArtID == atividade.AtividadeArtID && x.UnidadeMedidaAtividadeArtID == atividade.UnidadeMedidaAtividadeArtID && x.TipoObraServicoComplementoArtID == atividade.TipoObraServicoComplementoArtID))
                AdicionarQuebraDeRegra("Já existe uma Atividade Técnica com as mesmas características adicionada para esta ART!");
        }
        private void VerificaSeJaExisteAtividadeCargoFuncao(AtividadeTecnicaArt atividade)
        {
            if (TipoArtValorID == ETipoArt.CARGO__FUNÇÃO && AtividadesTecnicas.Any(x => x.AtividadeTecnicaArtID != atividade.AtividadeTecnicaArtID && x.AtividadeArtID == atividade.AtividadeArtID))
                AdicionarQuebraDeRegra($"Para art de {TipoArtValorID.Descricao()} não é permitido duplicar a atividade {atividade?.DescricaoObraServico}!");
        }
    }
}