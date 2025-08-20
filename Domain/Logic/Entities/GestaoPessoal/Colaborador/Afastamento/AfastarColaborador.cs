namespace Domain.Logic.Entities.GestaoPessoal.Colaborador
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.GestaoPessoal.Colaborador.Afastamento;
    using System;
    using System.Linq;
    partial class Colaborador
    {
        private void VerificaSePossuiAfastamentoAtivoParaData(DateTime data) 
        { 
            if(Afastamentos.Any(x=>x.SituacaoValorID == ESituacaoAfastamentoColaborador.ATIVO && x.DataTermino == null && x.DataInicio == data))            
                AdicionarQuebraDeRegra($"Já existe um afastamento ativo para esta data {data.ToShortDateString()}!");
        }

        internal void AdicionarAfastamento(ColaboradorAfastamento afastamento, int usuarioID)
        {
            VerificaSeEstaComSituacao(ESituacaoColaborador.ATIVO);
            VerificaSePossuiAfastamentoAtivoParaData(afastamento.DataInicio);

            if (!EhValido) return;

            if (afastamento.EstadoValido())
            {
                Afastamentos.Add(afastamento);
                InformarUsuarioDataAtualizacao(usuarioID);
                return;
            }

            AdicionarQuebrasDeRegra(afastamento.ObterMensagens());

        }

        internal void FinalizarAfastamento(int colaboradorAfastamentoID, int usuarioID)
        {
            VerificaSeEstaComSituacao(ESituacaoColaborador.ATIVO);            

            if (!EhValido) return;

            var afastamento = Afastamentos.FirstOrDefault(x=>x.ColaboradorAfastamentoID == colaboradorAfastamentoID);
            if (afastamento == null)
            {
                AdicionarQuebraDeRegra("Afastamento não encontrado!");
                return;
            }

            afastamento.Finalizar(usuarioID);
            
            if(afastamento.EhValido) return;

            AdicionarQuebrasDeRegra(afastamento.ObterMensagens());

        }

        internal void CancelarAfastamento(int colaboradorAfastamentoID, int usuarioID)
        {
            VerificaSeEstaComSituacao(ESituacaoColaborador.ATIVO);

            if (!EhValido) return;

            var afastamento = Afastamentos.FirstOrDefault(x => x.ColaboradorAfastamentoID == colaboradorAfastamentoID);
            if (afastamento == null)
            {
                AdicionarQuebraDeRegra("Afastamento não encontrado!");
                return;
            }

            afastamento.Cancelar(usuarioID);

            if (afastamento.EhValido) return;

            AdicionarQuebrasDeRegra(afastamento.ObterMensagens());

        }

    }
}
