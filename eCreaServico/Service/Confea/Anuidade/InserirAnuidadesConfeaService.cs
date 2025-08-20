using System;
using System.Linq;
using Application.Interfaces.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
using Commons.Log;
using Commons.Util;
using Domain.Logic.ConstantTypes;
using Domain.Logic.Entities.Financeiro;
using eCreaServico.ConsultaAnuidadeConfeaService;
using eCreaServico.Service.Confea.Anuidade.Interface;

namespace eCreaServico.Service.Confea.Anuidade
{
    public class InserirAnuidadesConfeaService : IInserirAnuidadesConfeaService
    {
        private readonly ILogger _logger;
        private readonly IConsultaAnuidadeConfea _consultaAnuidadeConfea;
        private readonly IAnuidadeEmpresaProfissionalService _anuidadeProfissionalService;
        private readonly int[] _exercicios = { DateTime.Now.Year - 2, DateTime.Now.Year - 1, DateTime.Now.Year };
        private readonly IProfissionalSistemaApplication _profissionalSistemaApp;

        public InserirAnuidadesConfeaService(ILogger logger, IAnuidadeEmpresaProfissionalService anuidadeProfissionalService, IProfissionalSistemaApplication profissionalSistemaApp)
        {
            _logger = logger;
            _anuidadeProfissionalService = anuidadeProfissionalService;
            _profissionalSistemaApp = profissionalSistemaApp;
            _consultaAnuidadeConfea = new ConsultaAnuidadeConfeaClient();
        }

        public void InserirAnuidadesConfea(string chaveDeAcessoConfea)
        {
            var profissionais = _profissionalSistemaApp.ObterProfissionaisParaBuscarAnuidadesPagasEmOutrosCreas();

            foreach (var profissionalSistema in profissionais)
            {
                try
                {
                    var anuidadesDoConfea = _consultaAnuidadeConfea.ConsultaAnuidadeQuitada(chaveDeAcessoConfea, profissionalSistema.RegistroNacionalProfissional);
                    var anuidades = anuidadesDoConfea.Anuidades.Where(a => _exercicios.Contains(a.Ano)).Select(a => new AnuidadeProfissional
                    {
                        Ano = a.Ano,
                        ProfissionalSistemaID = profissionalSistema.PessoaID,
                        CodigoCreaPagamento = (EConselhoRegional?)a.CodigoCrea.StrToInt32Null(),
                        SituacaoPagamentoValorID = a.SituacaoPagamentoValorID
                    }).ToList();

                    if (!anuidades.Any()) continue;
                    
                    if(anuidades.All(ac=> profissionalSistema.AnuidadesProfissionalValidas.Any(x=>x.Ano == ac.Ano && x.QuitouTodasAsParcelas)))continue;
                    
                    _anuidadeProfissionalService.InserirAnuidadeQuitadaRecebidaDoConfea(anuidades, profissionalSistema);
                }
                catch (Exception ex)
                {
                    _logger.Error($"Não foi possível inserir a(s) anuidade(S) recebida(s) do confea para o profissional {profissionalSistema.Nome}, Erro: {ex.InnerException?.Message ?? ex.Message}!");
                }
            }
        }
    }
}