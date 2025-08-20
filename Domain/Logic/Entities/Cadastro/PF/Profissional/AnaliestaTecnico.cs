namespace Domain.Logic.Entities.Cadastro.PF.Profissional
{
    using System;
    using ConstantTypes;
    using System.Linq;
    using Commons.Util;
    using Domain.Logic.ConstantTypes.Cadastro;
    public partial class ProfissionalSistema
    {
        internal void VerificaSeAnalistaTecnicoNaoPoissuiAutorizacaoPorTipo(ETipoAutorizacaoAnalistaTecnico autorizacao)
        {
            if (!AutorizacoesAnalistaTecnicos.Any(x=>x.TipoAutorizacaoValorID ==autorizacao && x.DataFinal == null)) return;

            AdicionarQuebraDeRegra($"{Nome} já possui autorização do tipo {autorizacao.Descricao()}!");
        }

        internal void VerificaSeAnalistaTecnicoPoissuiAutorizacaoPorTipo(ETipoAutorizacaoAnalistaTecnico autorizacao)
        {
            if (AutorizacoesAnalistaTecnicos.Any(x => x.TipoAutorizacaoValorID == autorizacao && x.DataFinal == null)) return;

            AdicionarQuebraDeRegra($"{Nome} não possui autorização do tipo {autorizacao.Descricao()}!");
        }

        internal void AdicionarAutorizacao(ETipoAutorizacaoAnalistaTecnico autorizacao, int usuarioID)
        {
            VerificaSeAnalistaTecnicoNaoPoissuiAutorizacaoPorTipo(autorizacao);
            VerificaSeEstaComSituacao(ESituacaoProfissionalSistema.ATIVO);

            if(!EhValido) return;

            var analistaAutorizacao = new ProfissionalSistemaAnalistaTecnico(autorizacao,usuarioID);

            if(analistaAutorizacao.EstadoValido())
                AutorizacoesAnalistaTecnicos.Add(analistaAutorizacao);
            else
                AdicionarQuebrasDeRegra(analistaAutorizacao.ObterMensagens());
        }

        internal void FinalizarAutorizacao(int profissionalSistemaAnalistaTecnicoID, int usuarioID)
        {
            var autorizacao = AutorizacoesAnalistaTecnicos.FirstOrDefault(x =>
                x.ProfissionalSistemaAnalistaTecnicoID == profissionalSistemaAnalistaTecnicoID);

            if (autorizacao == null)
            {
                AdicionarQuebraDeRegra("Autorização não encontrada!");
                return;
            }

            autorizacao.Finalizar(DateTime.Today, usuarioID);

            if(autorizacao.EhValido) return;

            AdicionarQuebrasDeRegra(autorizacao.ObterMensagens());
        }
    }
}
