namespace Application.Logic.Cadastro.PessoaFisica.ProfissionalSistema
{
    using Architecture;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro.PF.Profissional;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using Domain.Logic.Interfaces.Service.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using global::AutoMapper;
    using Interfaces.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using System.Collections.Generic;
    using ViewModel.Cadastro.ProfissionalSistema.Confea;

    public class ProfissionalSistemaSituacaoConfeaApplication : BaseApplication<ProfissionalSistema>, IProfissionalSistemaSituacaoConfeaApplication
    {
        private readonly IProfissionalSistemaRepository repository;
        private readonly IProfissionalSistemaSituacaoConfeaService service;

        public ProfissionalSistemaSituacaoConfeaApplication(IProfissionalSistemaRepository repository, IProfissionalSistemaSituacaoConfeaService service)
        {
            this.repository = repository;
            this.service = service;
        }

        public List<ProfissionalTransmissaoConfeaViewModel> ObterParaTransmissaoPorSituacaoEMotivo(ESituacaoProfissionalSistema situacao, EMotivoSituacaoProfissionalSistema? motivoSituacaoProfissional)
        {
            return Mapper.Map<List<ProfissionalTransmissaoConfeaViewModel>>(repository.ObterParaTransmissaoConfeaPorSituacaoEMotivo(situacao, motivoSituacaoProfissional));
        }

        public void Inserir(int profissionalPessoaID, List<ProfissionalSistemaSituacaoConfeaViewModel> situacoesConfea, UsuarioLogado usuarioLogado)
        {
            service.Inserir(profissionalPessoaID, Mapper.Map<List<ProfissionalSistemaSituacaoConfea>>(situacoesConfea), usuarioLogado);
        }

        public void InserirLogTransmissao(SituacaoConfeaLogTransmissaoViewModel logTransmissao, UsuarioLogado usuarioLogado)
        {
            service.InserirLogTransmissao(Mapper.Map<ProfissionalSistemaSituacaoConfeaLogTransmissao>(logTransmissao), usuarioLogado);
        }

        public ProfissionalTransmissaoConfeaViewModel ObterPorID(int profissionalSistemaID)
        {
            return Mapper.Map<ProfissionalTransmissaoConfeaViewModel>(repository.ObterPorID(profissionalSistemaID));
        }
    }
}