namespace Application.Logic.Atendimento.Certidao.PJ
{
    using Architecture;
    using Domain.Architecture;
    using Domain.Logic.ConstantTypes.Atendimento;
    using Domain.Logic.Entities.Atendimento.Certidao.PJ;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro.PJ.Empresa;
    using Domain.Logic.Interfaces.Repository.Modules.Atendimento.Certidao.PJ;
    using Domain.Logic.Interfaces.Service.Modules.Atendimento.Certidao.PJ;
    using global::AutoMapper;
    using Interfaces.Modules.Atendimento.Certidao.PJ;
    using System;
    using ViewModel.Atendimento.Certidao.PJ;

    public class CertidaoPessoaJuridicaApplication : BaseApplication<CertidaoPessoaJuridica>, ICertidaoPessoaJuridicaApplication
    {
        private readonly ICertidaoPessoaJuridicaRepository _repository;
        private readonly ICertidaoPessoaJuridicaService _service;
        private const string UrlRelatorio = "Atendimento/Certidoes/PessoaJuridica/Registro";
        private const string UrlRelatorioRegistroTemporarioLicitacao = "Atendimento/Certidoes/PessoaJuridica/RegistroTemporarioLicitacao";
        private const string UrlRelatorioRegistroTemporarioExecucaoObraServico = "Atendimento/Certidoes/PessoaJuridica/RegistroTemporarioExecucaoObraServico";
        private const string UrlRelatorioAcervoOperacional = "Atendimento/Certidoes/PessoaJuridica/CAO/CAO";

        public CertidaoPessoaJuridicaApplication(ICertidaoPessoaJuridicaService service, ICertidaoPessoaJuridicaRepository repository)
        {
            _service = service;
            _repository = repository;
        }

        public void Nova(NovaCertidaoPJViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.Nova(viewModel.PessoaID ?? 0, (ETipoCertidaoPJ)viewModel.TipoCertidaoPJValorID.Value, usuarioLogado);
        }

        public bool ExisteRelatorio(Guid numero)
        {
            return _repository.Existe(x => x.Numero == numero);
        }

        public EmissorDeRelatorio EmitirRelatorioPorNumeroETipo(string numero, ETipoCertidaoPJ tipo, string enderecoAplicacao)
        {
            switch (tipo)
            {
                case ETipoCertidaoPJ.Registro_de_Pessoa_Jurídica:
                    return ConfigurarRetornoRelatorio(numero, UrlRelatorio, enderecoAplicacao);
                case ETipoCertidaoPJ.Registro_Temporário_para_Participação_em_Licitações:
                    return ConfigurarRetornoRelatorio(numero, UrlRelatorioRegistroTemporarioLicitacao, enderecoAplicacao);
                case ETipoCertidaoPJ.Registro_Temporário_para_Execução_de_Obra__Serviço:
                    return ConfigurarRetornoRelatorio(numero, UrlRelatorioRegistroTemporarioExecucaoObraServico, enderecoAplicacao);
                case ETipoCertidaoPJ.Acervo_Operacional:
                    return ConfigurarRetornoRelatorio(numero, UrlRelatorioAcervoOperacional, enderecoAplicacao);
                default:
                    return null;
            }
        }


        public EmissorDeRelatorio EmitirRelatorioRegistro(Guid numero, string enderecoAplicacao)
        {
            return ConfigurarRetornoRelatorio(numero.ToString(), UrlRelatorio, enderecoAplicacao);
        }

        public EmissorDeRelatorio EmitirRelatorioRegistroTemporarioExecucaoObraServico(Guid numero, string enderecoAplicacao)
        {
            return ConfigurarRetornoRelatorio(numero.ToString(), UrlRelatorioRegistroTemporarioExecucaoObraServico, enderecoAplicacao);
        }

        public EmissorDeRelatorio EmitirRelatorioRegistroTemporarioLicitacao(Guid numero, string enderecoAplicacao)
        {
            return ConfigurarRetornoRelatorio(numero.ToString(), UrlRelatorioRegistroTemporarioLicitacao, enderecoAplicacao);
        }

        public EmissorDeRelatorio EmitirRelatorioAcervoOperacional(Guid numero, string enderecoAplicacao)
        {
            return ConfigurarRetornoRelatorio(numero.ToString(), UrlRelatorioAcervoOperacional, enderecoAplicacao);
        }

        public NovaCertidaoPJViewModel ObterSolicitantePorCnpj(string cnpj)
        {
            return ConfigurarRetornoSolicitante(_service.ObterSolicitantePorCnpj(cnpj));
        }

        public NovaCertidaoPJViewModel ObterSolicitantePorID(int pessoaID)
        {
            return ConfigurarRetornoSolicitante(_service.ObterSolicitantePorID(pessoaID));
        }

        public ImprimirCertidaoPJViewModel ObterParaImprimir(Guid numero, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.ObterParaImprimir(numero, usuarioLogado);

            var viewModel = Mapper.Map<ImprimirCertidaoPJViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public ImprimirCertidaoPJViewModel ObterParaImprimirDesatualizadaOuVencida(Guid numero, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.ObterParaImprimirDesatualizadaOuVencida(numero, usuarioLogado);

            var viewModel = Mapper.Map<ImprimirCertidaoPJViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        private NovaCertidaoPJViewModel ConfigurarRetornoSolicitante(EmpresaSistema empresa)
        {
            if (empresa.EhValido) return Mapper.Map<NovaCertidaoPJViewModel>(empresa);

            var viewModel = new NovaCertidaoPJViewModel { EhValido = false };
            viewModel.AdicionarMensagens(empresa.ObterMensagens());
            return viewModel;
        }
        private EmissorDeRelatorio ConfigurarRetornoRelatorio(string numero, string urlRelatorio, string enderecoAplicacao)
        {
            var relatorio = new EmissorDeRelatorio
            {
                CodigoQrCode = $"{enderecoAplicacao}/ConsultaPublica/Certidao?TipoCertidao={(int)ETipoCertidao.JURÍDICA}&CodigoControleCertidao={numero}",
                Arquivo = urlRelatorio
            };

            relatorio.AdicionarParametro("numero", numero);
            return relatorio;
        }       
    }
}