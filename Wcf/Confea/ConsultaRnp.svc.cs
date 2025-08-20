namespace Wcf.Confea
{
    using System;
    using Commons.Log;
    using Commons.Util;
    using Architecture;
    using Interface;

    public class ConsultaRnp : ServicoBase, IConsultaRnp
    {
        private const string tagServico = "Confea";

        public DataContract.ConfeaService.ConsultaRnp ConsultaRNP(string sysKey, string cpf)
        {
            var retorno = new DataContract.ConfeaService.ConsultaRnp();

            if (!ValidarSysKey(tagServico, sysKey))
            {
                retorno.EhValido = false;
                retorno.Mensagem = Mensagem;
                return retorno;
            }

            if (string.IsNullOrEmpty(cpf))
            {
                retorno.EhValido = false;
                retorno.Mensagem = "Informe o CPF!";
                return retorno;
            }

            try
            {
                var ws = new ConfeaRnpService.Service();
                var ret = ws.retRNPByCPF(cpf.RemoveMascara());

                if (ret.RNP == null)
                {
                    retorno.Mensagem = "RNP não encontrado!";
                    retorno.EhValido = false;
                }
                else
                {
                    retorno.Rnp = ret.RNP;
                    retorno.Nome = ret.NOME;
                }
            }

            catch (Exception ex)
            {

                retorno.EhValido = false;

                retorno.Mensagem = "Erro ao consultar RNP no serviço do CONFEA!";
                new NLogLogger().Error(ex);

            }

            return retorno;
        }

    }
}
