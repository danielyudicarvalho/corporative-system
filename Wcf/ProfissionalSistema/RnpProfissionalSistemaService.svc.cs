namespace Wcf.ProfissionalSistema
{
    using System;
    using System.Linq;
    using System.Threading.Tasks;
    using Application.Interfaces.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using Application.Interfaces.Modules.Autenticacao;
    using Application.ViewModel.Cadastro.ProfissionalSistema;
    using Commons.Log;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.Entities.Autenticacao;
    public class RnpProfissionalSistemaService : IRnpProfissionalSistemaService
    {
        private string mensagem;
        private readonly ILogger logger;
        private readonly IUsuarioWbsApplication usuarioWbsApp;
        private readonly IProfissionalSistemaApplication profissionalSistemaApp;

        public RnpProfissionalSistemaService(ILogger logger, IUsuarioWbsApplication usuarioWbsApp, IProfissionalSistemaApplication profissionalSistemaApp)
        {
            this.logger = logger;
            this.usuarioWbsApp = usuarioWbsApp;
            this.profissionalSistemaApp = profissionalSistemaApp;
        }

        public Task<string> AtualizarRNP(string chaveAcesso)
        {
            new NLogLogger().Info($"Chamada do AtualizarRNP - chave de acesso {chaveAcesso} as {DateTime.Now}");

            var retorno = usuarioWbsApp.ValidarChaveAcessoEUrl(chaveAcesso, "AtualizarRNP");
            if (!retorno.EhValido)
            {
                logger.Error(retorno.ObterMensagensPorExtenso());
                return Task.Run(() => retorno.ObterMensagensPorExtenso());
            }

            var profissionais = profissionalSistemaApp.ObterProfissionaisAtivosSemRNP();

            if (profissionais == null) Task.Run(() => "Não foi possível obter os profissionais!"); 

            foreach (var profissional in profissionais)
            {
                AtualizarRNPProfissional(profissional);
            }

            mensagem += $"Fim do processameto de {profissionais.Count} profissionais!";
            return Task.Run(() => mensagem);
        }

        public Task<string> AtualizarRNPAtivosPorUfDeRegistro(EUF uf, string chaveAcesso)
        {
            new NLogLogger().Info($"Chamada do AtualizarRNP - chave de acesso {chaveAcesso} as {DateTime.Now}");

            var retorno = usuarioWbsApp.ValidarChaveAcessoEUrl(chaveAcesso, "AtualizarRNP");
            if (!retorno.EhValido)
            {
                logger.Error(retorno.ObterMensagensPorExtenso());
                return Task.Run(() => retorno.ObterMensagensPorExtenso());
            }

            var profissionais = profissionalSistemaApp.ObterProfissionaisAtivosComRNPPorUfDeRegistro(uf);

            if (profissionais == null) Task.Run(() => "Não foi possível obter os profissionais!");

            foreach (var profissional in profissionais)
            {
                AtualizarRNPProfissional(profissional);
            }

            mensagem += $"Fim do processameto de {profissionais.Count} profissionais!";
            return Task.Run(() => mensagem);
        }

        public Task<string> AtualizarRNPAtivosPorProfissionalID(int profissionalID, string chaveAcesso)
        {
            new NLogLogger().Info($"Chamada do AtualizarRNP - chave de acesso {chaveAcesso} as {DateTime.Now}");

            var retorno = usuarioWbsApp.ValidarChaveAcessoEUrl(chaveAcesso, "AtualizarRNP");
            if (!retorno.EhValido)
            {
                logger.Error(retorno.ObterMensagensPorExtenso());
                return Task.Run(() => retorno.ObterMensagensPorExtenso());
            }

            var profissionais = profissionalSistemaApp.ObterProfissionaisComIdMaiorQue(profissionalID - 1, 1).ToList();

            if (!profissionais.Any()) Task.Run(() => "Não foi possível obter os profissionais!");

            foreach (var profissional in profissionais)
            {
                AtualizarRNPProfissional(profissional);
            }

            mensagem += $"Fim do processameto de {profissionais.Count} profissionais!";
            return Task.Run(() => mensagem);
        }

        private void AtualizarRNPProfissional(ProfissionalSimplificadoViewModel profissional)
        {
            try
            {
                var ws = new ConfeaRnpService.Service();
                var ret = ws.retRNPByCPF(profissional.Cpf);

                if (ret.RNP == null) return;

                profissionalSistemaApp.InformarRNP(profissional.PessoaID, ret.RNP, new UsuarioLogado{UsuarioID = 1});

                mensagem += $" O {ret.RNP} foi informado para o profissional {ret.NOME}!";

            }
            catch (Exception e)
            {
                new NLogLogger().Error($"{e.InnerException} - {e.Message} - {e.Source}");
            }
        }
    }
}
