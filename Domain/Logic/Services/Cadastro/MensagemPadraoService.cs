namespace Domain.Logic.Services.Cadastro
{
    using Architecture;
    using Commons.Log;
    using Commons.Util;
    using ConstantTypes.Cadastro;
    using Entities.Cadastro;
    using Interfaces.Repository.Modules.Cadastro;
    using Interfaces.Service.Modules.Cadastro;
    using System;

    public class MensagemPadraoService : BaseService<MensagemPadrao>, IMensagemPadraoService
    {
        private readonly IMensagemPadraoRepository repository;

        public MensagemPadraoService(IMensagemPadraoRepository repository) : base(repository)
        {
            this.repository = repository;
        }

        public MensagemPadrao ObterMensagemPadraoAtiva(ETipoMensagemPadrao tipoMensagemPadrao, object[] argumentos)
        {
            var mensagemPadrao = repository.ObterMensagemPadraoAtiva(tipoMensagemPadrao);

            if (mensagemPadrao == null)
            {
                mensagemPadrao = new MensagemPadrao();
                mensagemPadrao.AdicionarQuebraDeRegra($"Não foi possível obter a mensagem padrão como tipo {tipoMensagemPadrao.Descricao()}!");
                return mensagemPadrao;
            }

            mensagemPadrao.MensagemFormatada = mensagemPadrao.Mensagem;
            if (argumentos == null) return mensagemPadrao;

            try
            {
                mensagemPadrao.MensagemFormatada = string.Format(mensagemPadrao.Mensagem, argumentos);
            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
                mensagemPadrao.AdicionarQuebraDeRegra($"Não foi possível formatar a mensagem do tipo {tipoMensagemPadrao.Descricao()}, verifique o corpo da mensagem e a quantidade de argumentos necessários!");
            }

            return mensagemPadrao;
        }
    }
}