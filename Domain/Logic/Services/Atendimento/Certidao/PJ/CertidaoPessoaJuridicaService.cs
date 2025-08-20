namespace Domain.Logic.Services.Atendimento.Certidao.PJ
{
    using Architecture;
    using Commons.Util;
    using ConstantTypes.Atendimento;
    using Entities.Atendimento.Certidao.PJ;
    using Entities.Autenticacao;
    using Entities.Cadastro.PJ.Empresa;
    using Interfaces.Repository.Modules.Atendimento.Certidao.PJ;
    using Interfaces.Repository.Modules.Processo.AutoInfracao;
    using Interfaces.Service.Modules.Atendimento.Certidao.PF;
    using Interfaces.Service.Modules.Atendimento.Certidao.PJ;
    using Interfaces.Service.Modules.Cadastro.PessoaJuridica.EmpresaSistema;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;
    using Domain.Logic.ConstantTypes.Cadastro;

    public partial class CertidaoPessoaJuridicaService : BaseService<CertidaoPessoaJuridica>, ICertidaoPessoaJuridicaService
    {
        private new readonly ICertidaoPessoaJuridicaRepository _repository;
        private readonly IEmpresaSistemaService _empresaSistemaService;
        private readonly ICertidaoPessoaFisicaService _certidaoPFService;
        private readonly IProcessoAutoInfracaoRepository _processoAIRepository;

        public CertidaoPessoaJuridicaService(ICertidaoPessoaJuridicaRepository repository, IEmpresaSistemaService empresaSistemaService, ICertidaoPessoaFisicaService certidaoPfService,
            IProcessoAutoInfracaoRepository processoAiRepository) : base(repository)
        {
            _repository = repository;
            _empresaSistemaService = empresaSistemaService;
            _certidaoPFService = certidaoPfService;
            _processoAIRepository = processoAiRepository;
        }

        public CertidaoPessoaJuridica Nova(int empresaSistemaID, ETipoCertidaoPJ tipoCertidao, UsuarioLogado usuarioLogado)
        {
            var certidao = ConfigurarParaInserir(empresaSistemaID, tipoCertidao, usuarioLogado);
            if (!certidao.EhValido) return certidao;

            certidao.EhValido = _repository.Inserir(certidao);
            certidao.AdicionarMensagem(certidao.EhValido ? $"Certidão de {tipoCertidao.Descricao()} gerada com sucesso!" : $"Não foi possível gerar a certidão de {tipoCertidao.Descricao()}!", certidao.EhValido ? ETipoMensagem.SUCESSO : ETipoMensagem.ERRO);
            return certidao;
        }

        public EmpresaSistema ObterSolicitantePorCnpj(string cnpj)
        {
            return _empresaSistemaService.ObterEmpresaValidandoParaEmissaoDeCertidao(cnpj);
        }

        public EmpresaSistema ObterSolicitantePorID(int empresaSistemaID)
        {
            return _empresaSistemaService.ObterEmpresaValidandoParaEmissaoDeCertidao(empresaSistemaID);
        }

        private CertidaoPessoaJuridica ConfigurarParaInserir(int empresaSistemaID, ETipoCertidaoPJ tipoCertidao, UsuarioLogado usuarioLogado)
        {
            var certidao = new CertidaoPessoaJuridica { TipoCertidaoPJValorID = tipoCertidao, EmpresaPessoaID = empresaSistemaID };
            if (!usuarioLogado.EhFuncionarioDoCrea) empresaSistemaID = usuarioLogado.PessoaJuridicaID ?? 0;

            var empresa = _empresaSistemaService.ObterEmpresaValidandoParaEmissaoDeCertidao(empresaSistemaID);
            if (!empresa.EhValido)
            {
                certidao.AdicionarMensagens(empresa.ObterMensagens());
                certidao.EhValido = false;
                return certidao;
            }

            certidao.ConfigurarParaInserir(empresa, usuarioLogado.UsuarioID);
            ConfigurarDataDeValidade(certidao);
            certidao.EstadoValido();
            return certidao;
        }
        private void ConfigurarDataDeValidade(CertidaoPessoaJuridica certidao)
        {

            if (certidao.TipoCertidaoPJValorID == ETipoCertidaoPJ.Acervo_Operacional) return;

            if (new[] { ETipoCertidaoPJ.Registro_Temporário_para_Participação_em_Licitações, ETipoCertidaoPJ.Registro_Temporário_para_Execução_de_Obra__Serviço }.Contains(certidao.TipoCertidaoPJValorID))
            {
                certidao.DataValidade = certidao.EmpresaSistema.DataValidadeVisto ?? certidao.DataValidade;
                return;
            }           

            var dataValidadeEmpresa = certidao.EmpresaSistema.ObterDataValidadeParaCertidao() ?? MinValue;
            var datas = new List<DateTime> { dataValidadeEmpresa };

            if (!certidao.EmpresaSistema.PossuiRestricaoAtiva(ETipoRestricao.Decisão_Judicial________Impede_validar_anuidade_do_quadro_técnico_para_emissão_de_certidão))
            {
                foreach (var quadroTecnico in certidao.EmpresaSistema.ProfissionaisQuadroTecnicoValidos)
                {
                    var dataProfissional = _certidaoPFService.ObterDataDeValidadeCertidao(quadroTecnico.ProfissionalSistema);
                    datas.Add(dataProfissional);

                    if (dataProfissional < Today)
                        certidao.AdicionarQuebraDeRegra($"Profissional {quadroTecnico.ProfissionalSistema.CpfCnpj.FormatarCPF()} - {quadroTecnico.ProfissionalSistema.Nome} está com Débito de Anuidade!");
                }
            }

            if (certidao.EmpresaSistema.RecuperacoesCreditoAtivasEmAberto.Any())
            {
                var dataRecuperacaoCredito = certidao.EmpresaSistema.ObterMenorDataDeValidadeDaParcelaSemPagamentoDasRecuperacoesDeCreditosAtivas();
                datas.Add(dataRecuperacaoCredito);
            }

            if (certidao.EmpresaSistema.PossuiTermoDeConfissaoEmPagamento())
            {
                datas.Add(certidao.EmpresaSistema.ObterMenorDataDeValidadeDaParcelaSemPagamentoTermoDeconfissaoAtivos());
            }

            var processosAutoInfracao = _processoAIRepository.ObterProcessosComConfissaoDividaEmPagamentoPorInteressado(certidao.EmpresaSistema.CpfCnpj);
            if (processosAutoInfracao.Any())
            {
                var dataProcesso = processosAutoInfracao.ToList().Select(x => x.ObterMenorDataDeValidadeDaParcelaSemPagamentoDaConfissaoDeDivida() ?? dataValidadeEmpresa).Min();
                datas.Add(dataProcesso);
            }

            certidao.DataValidade = datas.Min();
        }
        private CertidaoPessoaJuridica ObterPorChave(Guid numero)
        {
            var certidaoPessoaJuridica = _repository.ObterPorChave(numero.ToString());
            if (certidaoPessoaJuridica != null) return certidaoPessoaJuridica;

            certidaoPessoaJuridica = new CertidaoPessoaJuridica();
            certidaoPessoaJuridica.AdicionarQuebraDeRegra($"A certidão com o número {numero} não foi encontrada!");
            return certidaoPessoaJuridica;
        }
    }
}