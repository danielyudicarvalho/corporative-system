namespace Domain.Logic.Entities.DividaAtiva
{
    using Cadastro.PF.Profissional;
    using Cadastro.PJ.Empresa;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.DividaAtiva;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    public partial class DividaAtiva
    {
        public void EstadoValidoInformacaoProcesso(DividaAtiva dividaAtiva, ProfissionalSistema profissionalSistema, EmpresaSistema empresaSistema)
        {
            if (dividaAtiva.TipoProcessoValorID == ETipoProcessoDividaAtiva.Anuidade)
                EstadoValidoInformacaoProcessoAnuidade(profissionalSistema, empresaSistema);
            else
                EstadoValidoInformacaoProcessoAutoInfracao(dividaAtiva.DataRecebimento);
        }

        public void AtualizaInformacoesDadosProcessoAutoInfracao(DividaAtivaAI dividaAtivaAI, int usuarioID)
        {
            if (DividaAtivaAI == null)
            {
                dividaAtivaAI.DividaAtiva = this;
                dividaAtivaAI.ConfigurarCamposInsercao(usuarioID);
                DividaAtivaAI = dividaAtivaAI;
                return;
            }

            DividaAtivaAI.AtualizarInformacoes(dividaAtivaAI, usuarioID);
        }

        public void AtualizaInformacoesDadosProcessoAnuidade(IEnumerable<DividaAtivaAnuidade> anuidades, int usuarioID)
        {
            foreach (var anuidade in anuidades)
            {
                anuidade.ConfigurarCamposInsercao(usuarioID);
                anuidade.DividaAtiva = this;
                anuidade.EstadoValido();
                if (!anuidade.EhValido)
                {
                    AdicionarQuebrasDeRegra(anuidade.ObterMensagens());
                    continue;
                }

                if (AnuidadesAtivas.Any(a => a.Exercicio == anuidade.Exercicio))
                {
                    AnuidadesAtivas.First(a => a.Exercicio == anuidade.Exercicio).ValorOriginal = anuidade.ValorOriginal;
                    AnuidadesAtivas.First(a => a.Exercicio == anuidade.Exercicio).ValorDevido = anuidade.ValorDevido;
                    AnuidadesAtivas.First(a => a.Exercicio == anuidade.Exercicio).DataAtualizacao = Now;
                    AnuidadesAtivas.First(a => a.Exercicio == anuidade.Exercicio).UsuarioAtualizacaoID = usuarioID;
                }
                else
                    Anuidades.Add(anuidade);
            }

            foreach (var anuidade in AnuidadesAtivas.Where(a => !anuidades.Any(x => x.Exercicio == a.Exercicio)))
                anuidade.Cancelar(usuarioID);
        }

        public void VerificaSePreencheuDadosInformacaoProcessoESeProcessoEstaComoPreCadastro()
        {
            VerificaSeEstaComSituacao(ESituacaoDividaAtiva.PRÉ_CADASTRO);
            if (!EhValido) return;

            if (!PreencheuDividaAtivaAI() && !AnuidadesAtivas.Any())
                AdicionarQuebraDeRegra($"Obrigatório informar o {EPassoDividaAtiva.Passo_2________Informações_sobre_o_Processo.Descricao()}!");
        }

        private bool PreencheuDividaAtivaAI()
        {
            return DividaAtivaAI != null && DividaAtivaAI.SituacaoValorID == ESituacaoDividaAtivaAI.ATIVA;
        }
        private void EstadoValidoInformacaoProcessoAnuidade(ProfissionalSistema profissionalSistema, EmpresaSistema empresaSistema)
        {
            if (!Anuidades.Any())
            {
                AdicionarQuebraDeRegra("Obrigatório informar a(s) anuidade(s)!");
                return;
            }

            //if (Anuidades.Count > 2)
            //{
            //    AdicionarQuebraDeRegra("Não é permitido informar mais do que duas anuidades!");
            //    return;
            //}

            //if (Anuidades.Count > 1 && Anuidades.Max(a => a.Exercicio) - Anuidades.Min(a => a.Exercicio) != 1)
            //{
            //    AdicionarQuebraDeRegra("Só é permitido informar anuidades de exercícios consecutivos!");
            //    return;
            //}

            if (Anuidades.Any(a => a.Exercicio == Today.Year))
            {
                AdicionarQuebraDeRegra($"Não é permitido informar anuidade do exercício {Today.Year}!");
                return;
            }

            if (Anuidades.Any(a => a.Exercicio >= DataRecebimento.Year))
            {
                AdicionarQuebraDeRegra("Não é permitido informar anuidade maior ou igual ao ano do recebimento do processo!");
                return;
            }

            foreach (var anuidade in Anuidades)
            {
                if (profissionalSistema != null && profissionalSistema.QuitouAnuidade(anuidade.Exercicio))
                    AdicionarQuebraDeRegra($"A anuidade de {anuidade.Exercicio} já foi quitada!");

                if (empresaSistema != null && empresaSistema.QuitouAnuidade(anuidade.Exercicio))
                    AdicionarQuebraDeRegra($"A anuidade de {anuidade.Exercicio} já foi quitada!");
            }
        }
        private void EstadoValidoInformacaoProcessoAutoInfracao(DateTime dataRecebimento)
        {
            if (DividaAtivaAI == null)
            {
                AdicionarQuebraDeRegra("Obrigatório informar os dados do Auto de Infração!");
                return;
            }

            DividaAtivaAI.EstadoValidoFisica(dataRecebimento);
            if (DividaAtivaAI.EhValido) return;

            AdicionarQuebrasDeRegra(DividaAtivaAI.ObterMensagens());
        }
    }
}