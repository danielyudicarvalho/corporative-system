namespace Domain.Logic.Services.Eleicao
{
    using Architecture;
    using System;
    using System.Linq.Expressions;
    using Commons.Util;
    using Domain.Logic.Entities.Cadastro.PF.Profissional;
    using Domain.Logic.Entities.Eleicao;
    using Domain.Logic.Entities.Poco.Eleicao;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using Domain.Logic.Interfaces.Repository.Modules.Eleicao;
    using Domain.Logic.Interfaces.Service.Modules.Eleicao;
    using LinqKit;
    using static System.DateTime;
    public class ConsultaLocalVotacaoService : BaseService<CadernoVotacao>, IConsultaLocalVotacaoService
    {
        private readonly ICadernoVotacaoRepository repository;
        private readonly IProfissionalSistemaRepository profissionalSistemaRepository;

        private Expression<Func<ProfissionalSistema, bool>> predicadoProfissional;


        public ConsultaLocalVotacaoService(ICadernoVotacaoRepository repository, IProfissionalSistemaRepository profissionalSistemaRepository) : base(repository)
        {
            this.repository = repository;
            this.profissionalSistemaRepository = profissionalSistemaRepository;
        }

        public CadernoVotacao ConsultaPulicaLocalVotacao(ConsultaLocalVotacao consultaLocalVotacao)
        {
            CadernoVotacao caderno = new CadernoVotacao();

            consultaLocalVotacao.ValidarConsultaPublica();

            if (!consultaLocalVotacao.EhValido)
            {
                caderno.AdicionarMensagens(consultaLocalVotacao.ObterMensagens());
                return caderno;
            }

            PrepararParametrosDaConsulta(consultaLocalVotacao);

            var profissional = profissionalSistemaRepository.Obter(predicadoProfissional);
            if (profissional == null)
            {
                caderno.AdicionarQuebraDeRegra("Profissional não registrado no CREA-MS!");
                return caderno;
            }

            if (!repository.ExisteCadernoParaOExercicio(Today.Year))
            {
                caderno.AdicionarQuebraDeRegra($"Não foi encontrado nenhum Processo Eleitoral para o exercício {Today.Year}! ");
                return caderno;
            }

            caderno = repository.Obter(x=>x.ProfissionalSistemaID == profissional.PessoaID && x.Ano == Today.Year);

            if (caderno == null)
            {
                caderno = new CadernoVotacao { Nome = profissional.Nome, NumeroRegistro = profissional.NumeroRegistroFormatado(),Rnp = profissional.RegistroNacionalProfissional};

                caderno.AdicionarMensagem($"Profissional não está apto a votar para o processo eleitoral do ano {Today.Year}!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                caderno.EhValido = false;
                return caderno;
            }

            caderno.ProfissionalSistema = profissional;

            return caderno;
        }

        private void PrepararParametrosDaConsulta(ConsultaLocalVotacao consultaLocalVotacao)
        {
            predicadoProfissional = PredicateBuilder.New<ProfissionalSistema>();
            predicadoProfissional = p => true;
            
            if (!string.IsNullOrEmpty(consultaLocalVotacao.Cpf))
                predicadoProfissional = predicadoProfissional.And(e => e.CpfCnpj == consultaLocalVotacao.Cpf);


            if (!string.IsNullOrEmpty(consultaLocalVotacao.NumeroRegistro))
            {
                predicadoProfissional = predicadoProfissional.And(e => e.NumeroRegistro == consultaLocalVotacao.NumeroRegistro);
                predicadoProfissional = predicadoProfissional.And(e => e.UFRegistroID == consultaLocalVotacao.UfRegistro);
            }

            if (!string.IsNullOrEmpty(consultaLocalVotacao.Rnp))
                predicadoProfissional = predicadoProfissional.And(x => x.RegistroNacionalProfissional == consultaLocalVotacao.Rnp);

        }

    }
}
