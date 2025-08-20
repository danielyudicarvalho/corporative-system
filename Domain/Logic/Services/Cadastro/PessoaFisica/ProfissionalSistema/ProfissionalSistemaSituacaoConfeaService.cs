namespace Domain.Logic.Services.Cadastro.PessoaFisica.ProfissionalSistema
{
    using Architecture;
    using Commons.Util;
    using Entities.Autenticacao;
    using Entities.Cadastro.PF.Profissional;
    using Interfaces.Repository.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using Interfaces.Service.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using System.Collections.Generic;
    using System.Linq;

    public class ProfissionalSistemaSituacaoConfeaService : BaseService<ProfissionalSistema>, IProfissionalSistemaSituacaoConfeaService
    {
        private readonly IProfissionalSistemaRepository repository;

        public ProfissionalSistemaSituacaoConfeaService(IProfissionalSistemaRepository repository) : base(repository)
        {
            this.repository = repository;
        }

        public ProfissionalSistema Inserir(int profissionalPessoaID, List<ProfissionalSistemaSituacaoConfea> situacoesConfea, UsuarioLogado usuarioLogado)
        {
            var profissional = ObterParaAtualizar(profissionalPessoaID);
            if (!profissional.EhValido) return profissional;

            if (situacoesConfea == null || !situacoesConfea.Any())
            {
                profissional.AdicionarQuebraDeRegra($"Informe as situações para o Profissional {profissional.Nome}!");
                return profissional;
            }

            foreach (var situacaoConfea in situacoesConfea)
                profissional.AdicionarSituacaoConfea(situacaoConfea, usuarioLogado.UsuarioID);

            if (profissional.EhValido && repository.Atualizar(profissional))
                profissional.AdicionarMensagem("Situação CONFEA cadastrada com sucesso!", ETipoMensagem.SUCESSO);
            else
                profissional.AdicionarQuebraDeRegra("Não foi possível cadastrar a situação do CONFEA!");

            return profissional;
        }

        public ProfissionalSistema InserirLogTransmissao(ProfissionalSistemaSituacaoConfeaLogTransmissao logTransmissao, UsuarioLogado usuarioLogado)
        {
            var profissional = ObterParaAtualizar(logTransmissao.ProfissionalPessoaID);
            if (!profissional.EhValido) return profissional;

            profissional.AdicionarLogTransmissaoConfea(logTransmissao.SituacaoProfissionalConfeaID ?? 0, logTransmissao.MensagemRetorno, logTransmissao.Data, usuarioLogado.UsuarioID);
            if (!profissional.EhValido) return profissional;

            if (repository.Atualizar(profissional))
                profissional.AdicionarMensagem("Log de transmissão Situação CONFEA cadastrada com sucesso!", ETipoMensagem.SUCESSO);
            else
                profissional.AdicionarQuebraDeRegra("Não foi possível cadastrar o Log de transmissão situação do CONFEA!");

            return profissional;
        }

        private ProfissionalSistema ObterParaAtualizar(int profissionalPessoaID)
        {
            var profissional = repository.ObterPorID(profissionalPessoaID);
            if (profissional != null) return profissional;

            profissional = new ProfissionalSistema();
            profissional.AdicionarQuebraDeRegra("Profissional não encontrado!");
            return profissional;
        }
    }
}