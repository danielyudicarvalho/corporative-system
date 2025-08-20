namespace Domain.Logic.Services.Cadastro.PessoaFisica.ProfissionalSistema
{
    using Architecture;
    using ConstantTypes;
    using Entities.Cadastro.PF.Profissional.SincronizacaoMobile;
    using Interfaces.Repository.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using Interfaces.Service.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using System.Collections.Generic;
    using System.Linq;

    public class ProfissionalSistemaJsonSincronizacaoMobileService : BaseService<ProfissionalSistemaJsonSincronizacaoMobile>, IProfissionalSistemaJsonSincronizacaoMobileService
    {
        private new readonly IProfissionalSistemaJsonSincronizacaoMobileRepository _repository;

        public ProfissionalSistemaJsonSincronizacaoMobileService(IProfissionalSistemaJsonSincronizacaoMobileRepository repository) : base(repository)
        {
            _repository = repository;
        }

        public void CancelarJsonDeProfisisonaisNaoAtivos()
        {
            var profissionais = _repository.ObterProfissionaisParaCancelarJson();
            if (!profissionais.Any()) return;

            profissionais.ForEach(a => a.Cancelar());

            _repository.AtualizarTodos(profissionais);
        }

        public void InserirAtualizarProfissionais(List<ProfissionalSistemaJsonSincronizacaoMobile> profissionais)
        {
            if (profissionais.All(p => !_repository.Existe(x => x.ProfissionalSistemaID == p.ProfissionalSistemaID)))
            {
                _repository.Inserir(profissionais);
                return;
            }

            profissionais.ForEach(profissionalSistema =>
            {
                var profissionalSistemaJson = _repository.ObterUltimo(x => x.ProfissionalSistemaID == profissionalSistema.ProfissionalSistemaID && x.SituacaoValorID == ESituacaoProfissionalSistemaJsonSincronizacaoMobile.ATIVO);
                if (profissionalSistemaJson != null)
                {
                    if (profissionalSistemaJson.Json == profissionalSistema.Json)
                    {
                        profissionalSistemaJson.DataAtualizacao = profissionalSistema.DataAtualizacao;
                        _repository.Atualizar(profissionalSistemaJson);
                        return;
                    }

                    profissionalSistemaJson.Cancelar();
                    _repository.Atualizar(profissionalSistemaJson);

                    _repository.Inserir(profissionalSistema);
                    return;
                }

                _repository.Inserir(profissionalSistema);
            });
        }
    }
}