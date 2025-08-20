namespace Domain.Logic.Entities.GestaoPessoal.Colaborador
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.GestaoPessoal.Colaborador.Acesso;
    using System;
    using System.Linq;
    public partial class Colaborador
    {

        public void VerificaSeNaoPossuiPermissaoDeAcessoNoPeriodo(DateTime dataInicio, DateTime dataFinal) 
        {
            if (AcessosForaExpediente.Any(a => a.SituacaoValorID == ESituacaoColaboradorAcesso.ATIVO && a.DataInicio == dataInicio && a.DataFinal == dataFinal))
                AdicionarQuebraDeRegra($"O {PessoaFisica?.Nome} já possui permissão de acesso neste período {dataInicio} a {dataFinal}!");
        }



        public void ConcederAcesso(DateTime dataInicio, DateTime dataFinal, int usuarioID)
        {

            VerificaSeEstaComSituacao(ESituacaoColaborador.ATIVO);
            VerificaSeNaoPossuiPermissaoDeAcessoNoPeriodo(dataInicio,dataFinal);

            if (!EhValido) return;

            var acesso = new ColaboradorAcessoForaExpediente(dataInicio, dataFinal, usuarioID);

            if (acesso.EstadoValido())
                AcessosForaExpediente.Add(acesso);
            else
                AdicionarQuebrasDeRegra(acesso.ObterMensagens());
        }

        public void CancelarAcesso(int colaboradorAcessoForaExpedienteID, int usuarioID) 
        {

            VerificaSeEstaComSituacao(ESituacaoColaborador.ATIVO);
            if (!EhValido) return;

            var acesso = AcessosForaExpediente.FirstOrDefault(a => a.ColaboradorAcessoForaExpedienteID == colaboradorAcessoForaExpedienteID);

            if(acesso == null)
            {
                AdicionarQuebraDeRegra("Acesso não encontrado!");
                return;
            }

            acesso.Cancelar(usuarioID);

            if(acesso.EhValido) return;

            AdicionarQuebrasDeRegra(acesso.ObterMensagens());

        }        

    }
}
