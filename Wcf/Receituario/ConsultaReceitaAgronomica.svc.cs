namespace Wcf.Receituario
{
    using Architecture;
    using AutoMapper;
    using Commons.Log;
    using DataContract.ReceituarioService;
    using System;
    using Application.Interfaces.Modules.Receiturario;
    using Application.Interfaces.Modules.Autenticacao;
    using Application.ViewModel.Autenticacao.Wbs;
    public class ConsultaReceitaAgronomica : ServicoBase, IConsultaReceitaAgronomica
    {
        private const string tagServico = "Receita";

        private IReceitaAgronomicaApplication receitaApp;
        private IWbsLogAcessoApplication logAcessoApp;

        public ConsultaReceitaAgronomica(IReceitaAgronomicaApplication receitaApp, IWbsLogAcessoApplication logAcessoApp)
        {
            this.receitaApp = receitaApp;
            this.logAcessoApp = logAcessoApp;
        }

        public ConsultaReceita ConsultarReceita(string sysKey, string numeroReceita)
        {
            var retorno = new ConsultaReceita();

            try
            {
                logAcessoApp.Inserir(new WbsLogAcessoViewModel(sysKey, ObterUrl(), ObterIP(), numeroReceita));

                ValidaSysKey(ref retorno, sysKey);

                if (!retorno.EhValido) return retorno;

                if (string.IsNullOrEmpty(numeroReceita))
                {
                    retorno.AdicionarQuebraDeRegra("Informe o número da receita!");
                    return retorno;
                }

                if (numeroReceita.Length != 14)
                {
                    retorno.AdicionarQuebraDeRegra("Número da receita está incorreto!");
                    return retorno;
                }

                var viewModel = receitaApp.ObterPorNumeroValidandoSeEstaAtiva(numeroReceita);
                if (!viewModel.EhValido)
                {
                    retorno.AdicionarQuebraDeRegra(viewModel.ObterMensagensPorExtenso());
                    return retorno;
                }

                retorno = Mapper.Map<ConsultaReceita>(viewModel);
            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
                retorno = retorno ?? new ConsultaReceita();
                retorno.AdicionarQuebraDeRegra("Erro ao consultar receita agronomica!");
            }

            return retorno;
        }

        private void ValidaSysKey(ref ConsultaReceita retorno, string sysKey)
        {
            if (ValidarSysKey(tagServico, sysKey)) return;

            retorno.AdicionarQuebraDeRegra(Mensagem);
        }
    }
}