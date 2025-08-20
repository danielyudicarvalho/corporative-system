namespace Domain.Logic.Services.Cadastro.RenovacaoTerco
{
    using Architecture;
    using Commons.Util;
    using ConstantTypes;
    using Entities.Cadastro.RenovacaoTerco;
    using Interfaces.Repository.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using Interfaces.Repository.Modules.Cadastro.RenovacaoTitulo;
    using Interfaces.Service.Modules.Cadastro.RenovacaoTerco;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    public class ProfissionalTituloRenovacaoTercoService : BaseService<ProfissionalTituloRenovacaoTerco>, IProfissionalTituloRenovacaoTercoService
    {
        private new readonly IProfissionalTituloRenovacaoTercoRepository _repository;
        private readonly IProfissionalSistemaRepository _profissionalSistemaRepository;

        public ProfissionalTituloRenovacaoTercoService(IProfissionalTituloRenovacaoTercoRepository repository, IProfissionalSistemaRepository profissionalSistemaRepository) : base(repository)
        {
            _repository = repository;
            _profissionalSistemaRepository = profissionalSistemaRepository;
        }

        public ProfissionalTituloRenovacaoTerco Inserir(int exercicio, DateTime dataLimitePagamento)
        {
            var profissionalTituloRenovacaoTerco = new ProfissionalTituloRenovacaoTerco();

            if (_repository.ExisteCargaDeProfissionaisParaOExercicio(exercicio))
            {
                profissionalTituloRenovacaoTerco.AdicionarQuebraDeRegra($"A carga de Profissionais já foi realizada para o exercício de {exercicio}!");
                return profissionalTituloRenovacaoTerco;
            }

            var profissionais = _profissionalSistemaRepository.ObterProfissionaisParaRenovacaoDoTerco(exercicio, dataLimitePagamento);
            var titulosRenovacao = new List<ProfissionalTituloRenovacaoTerco>();

            foreach (var profissional in profissionais)
            {
                var titulos = profissional.Titulos.Where(x => x.ExercicioCadastro <= exercicio && x.SituacaoValorID == ESituacaoProfissionalTitulo.ATIVO && x.TituloProfissional.NivelFormacaoID != ENivelFormacao.TÉCNICO_DE_NÍVEL_MÉDIO).Select(x => x.TituloProfissional).Distinct();
                var dataPagamento = profissional.AnuidadesProfissionalValidas.LastOrDefault(x => x.Ano == exercicio && x.QuitouTodasAsParcelas)?.DataPagamento;
                if (dataPagamento == null) continue;

                foreach (var titulo in titulos)
                {
                    var tituloRenovacao = new ProfissionalTituloRenovacaoTerco(profissional.PessoaID, titulo.TituloProfissionalID, exercicio, dataPagamento.Value);

                    tituloRenovacao.EstadoValido();

                    if (tituloRenovacao.EhValido) titulosRenovacao.Add(tituloRenovacao);
                }
            }

            if (titulosRenovacao.Any())
            {
                if (_repository.InserirLista(titulosRenovacao))
                    profissionalTituloRenovacaoTerco.AdicionarMensagem($"Carga efetuada com sucesso para o exercício de {exercicio}!", ETipoMensagem.SUCESSO);
                else
                    profissionalTituloRenovacaoTerco.AdicionarQuebraDeRegra($"Não foi possível realizar a carga para o exercício de {exercicio}");
            }
            else
                profissionalTituloRenovacaoTerco.AdicionarQuebraDeRegra($"Não foi encontrado Profissionais com pagamento da anuidade até {dataLimitePagamento} para o exercício de {exercicio}");


            return profissionalTituloRenovacaoTerco;
        }
    }
}