namespace Wcf.Confea
{
    using System;
    using System.Linq;
    using AutoMapper;
    using Commons.Log;
    using Architecture;
    using Interface;
    using DataContract.ConfeaService;
    using Domain.Logic.ConstantTypes;
    using static System.DateTime;
    using Commons.Util;
    using ConfeaAnuidadeService;

    public class ConsultaAnuidadeConfea : ServicoBase, IConsultaAnuidadeConfea
    {
        private const string tagServico = "Confea";
        private readonly int[] exercicios = { Now.Year - 2, Now.Year - 1, Now.Year };
        private readonly ESituacaoPagamento[] anuidadesQuites = { ESituacaoPagamento.Quite, ESituacaoPagamento.Isento, ESituacaoPagamento.Remido };
        private readonly Service confeaAnuidadeService;

        public ConsultaAnuidadeConfea()
        {
            confeaAnuidadeService = new Service();
        }

        public ConsultaAnuidade ConsultaAnuidade(string sysKey, string rnp)
        {
            var retorno = new ConsultaAnuidade();

            ValidaSysKey(ref retorno, sysKey);
            if (!retorno.EhValido) return retorno;

            ValidarCamposConsulta(retorno, rnp);
            if (!retorno.EhValido) return retorno;

            try
            {
                var ret = confeaAnuidadeService.retAnuidade(rnp);

                if (ret == null)
                {
                    retorno.Mensagem = "RNP não encontrado!";
                    retorno.EhValido = false;
                }
                else
                    retorno = Mapper.Map<ConsultaAnuidade>(ret);
            }
            catch (Exception ex)
            {
                retorno.EhValido = false;
                retorno.Mensagem = "Erro ao consultar Anuidade no serviço do CONFEA!";
                new NLogLogger().Error(ex);
            }

            return retorno;
        }

        public ConsultaAnuidade ConsultaAnuidadePorAno(string sysKey, string rnp, string ano)
        {
            var retorno = new ConsultaAnuidade();

            ValidaSysKey(ref retorno, sysKey);
            if (!retorno.EhValido) return retorno;

            ValidarCamposConsulta(retorno, rnp, true, ano.StrToInt32Null());
            if (!retorno.EhValido) return retorno;

            try
            {
                var ret = confeaAnuidadeService.retAnuidadePorAno(rnp, ano);

                if (ret == null)
                {
                    retorno.Mensagem = "RNP não encontrado!";
                    retorno.EhValido = false;
                }
                else
                    retorno = Mapper.Map<ConsultaAnuidade>(ret);
            }
            catch (Exception ex)
            {
                retorno.EhValido = false;
                retorno.Mensagem = "Erro ao consultar Anuidade no serviço do CONFEA!";
                new NLogLogger().Error(ex);
            }

            return retorno;
        }

        public ConsultaAnuidade ConsultaAnuidadeQuitadasNoMaximoTresExercicios(string sysKey, string rnp)
        {
            var retorno = new ConsultaAnuidade();

            ValidaSysKey(ref retorno, sysKey);
            if (!retorno.EhValido) return retorno;

            ValidarCamposConsulta(retorno, rnp);
            if (!retorno.EhValido) return retorno;

            try
            {
                var ret = confeaAnuidadeService.retAnuidade(rnp);

                if (ret == null)
                {

                    retorno.EhValido = false;
                    retorno.Mensagem = $"Profissional com o RNP <strong>{rnp}</strong> não possui anuidade no confea!";
                }
                else
                {
                    retorno = Mapper.Map<ConsultaAnuidade>(ret);
                    retorno.Anuidades = retorno.Anuidades.Where(a => exercicios.Contains(a.Ano)).ToList();
                    FiltrarAnuidadesQuites(retorno);

                    if (!retorno.Anuidades.Any() && retorno.EhValido)
                    {
                        retorno.EhValido = false;
                        retorno.Mensagem = $"Profissional com o RNP <strong>{rnp}</strong> não possui anuidade quitada no confea para os anos <strong>{string.Join(",", exercicios)}</strong>!";
                    }
                }
            }
            catch (Exception ex)
            {
                retorno.EhValido = false;
                retorno.Mensagem = "Erro ao consultar Anuidade no serviço do CONFEA!";
                new NLogLogger().Error(ex);
            }

            return retorno;
        }

        public ConsultaAnuidade ConsultaAnuidadeQuitadaPorAno(string sysKey, string rnp, string ano)
        {
            var retorno = new ConsultaAnuidade();

            ValidaSysKey(ref retorno, sysKey);
            if (!retorno.EhValido) return retorno;

            ValidarCamposConsulta(retorno, rnp, true, ano.StrToInt32Null());
            if (!retorno.EhValido) return retorno;

            retorno = ConsultaAnuidadePorAno(sysKey, rnp, ano);

            if (retorno == null)
            {
                retorno = new ConsultaAnuidade
                {
                    EhValido = false,
                    Mensagem = $"Profissional com o RNP <strong>{rnp}</strong> não possui anuidade do ano <strong>{ano}</strong> no confea!"
                };
            }
            else
            {
                FiltrarAnuidadesQuites(retorno);
                if (!retorno.Anuidades.Any() && retorno.EhValido)
                {
                    retorno.EhValido = false;
                    retorno.Mensagem = $"Profissional com o RNP <strong>{rnp}</strong> não possui anuidade do ano <strong>{ano}</strong> quitada no confea!";
                }
            }

            return retorno;
        }

        public ConsultaAnuidade ConsultaAnuidadeQuitada(string sysKey, string rnp)
        {
            var retorno = new ConsultaAnuidade();

            ValidaSysKey(ref retorno, sysKey);
            if (!retorno.EhValido) return retorno;

            ValidarCamposConsulta(retorno, rnp);
            if (!retorno.EhValido) return retorno;

            retorno = ConsultaAnuidade(sysKey, rnp);

            if (retorno == null)
            {
                retorno = new ConsultaAnuidade
                {
                    EhValido = false,
                    Mensagem = $"Profissional com o RNP <strong>{rnp}</strong> não possui anuidade no confea!"
                };
            }
            else
            {
                FiltrarAnuidadesQuites(retorno);
                if (!retorno.Anuidades.Any() && retorno.EhValido)
                {
                    retorno.EhValido = false;
                    retorno.Mensagem = $"Profissional com o RNP <strong>{rnp}</strong> não possui anuidade quitada no confea!";
                }
            }

            return retorno;
        }

        private void FiltrarAnuidadesQuites(ConsultaAnuidade retorno)
        {
            retorno.Anuidades = retorno.Anuidades.Where(a => a.SituacaoPagamentoValorID.HasValue && anuidadesQuites.Any(x => x == a.SituacaoPagamentoValorID.Value)).ToList();
        }
        private void ValidaSysKey(ref ConsultaAnuidade retorno, string sysKey)
        {
            if (!ValidarSysKey(tagServico, sysKey))
            {
                retorno.EhValido = false;
                retorno.Mensagem = Mensagem;
            }
        }
        private void ValidarCamposConsulta(ConsultaAnuidade retorno, string rnp, bool ehPorAno = false, int? ano = null)
        {
            if (string.IsNullOrEmpty(rnp))
            {
                retorno.EhValido = false;
                retorno.Mensagem = "Informe o RNP!";
            }

            if (ehPorAno && (!ano.HasValue || ano.Value.ToString().Length != Now.Year.ToString().Length))
            {
                retorno.EhValido = false;
                retorno.Mensagem = "Informe o ano!";
            }
        }
    }
}
