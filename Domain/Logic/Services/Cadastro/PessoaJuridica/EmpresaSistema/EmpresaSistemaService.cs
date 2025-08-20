namespace Domain.Logic.Services.Cadastro.PessoaJuridica.EmpresaSistema
{
    using Architecture;
    using ConstantTypes.Cadastro;
    using Entities.Cadastro.PJ.Empresa;
    using Interfaces.Repository.Modules.Cadastro.PessoaJuridica.EmpresaSistema;
    using Interfaces.Service.Modules.Anuidade.Empresa;
    using Interfaces.Service.Modules.Cadastro.PessoaJuridica.EmpresaSistema;

    public class EmpresaSistemaService : BaseService<EmpresaSistema>, IEmpresaSistemaService
    {
        private new readonly IEmpresaSistemaRepository _repository;
        private readonly IValidaAnuidadeEmpresaService _validaAnuidadeService;

        public EmpresaSistemaService(IEmpresaSistemaRepository repository, IValidaAnuidadeEmpresaService validaAnuidadeService) : base(repository)
        {
            _repository = repository;
            _validaAnuidadeService = validaAnuidadeService;
        }

        public EmpresaSistema ObterEmpresaValidandoCadastroEAnuidade(int empresaPessoaId)
        {
            return ObterEmpresaValidandoCadastroEAnuidade(empresaPessoaId, null, false);
        }

        public EmpresaSistema ObterEmpresaValidandoCadastroEAnuidadeComQuadroTecnico(int empresaPessoaID)
        {
            return ObterEmpresaValidandoCadastroEAnuidade(empresaPessoaID, null, true);
        }

        public EmpresaSistema ObterEmpresaValidandoCadastroEAnuidade(string cnpj)
        {
            return ObterEmpresaValidandoCadastroEAnuidade(null, cnpj, false);
        }

        public EmpresaSistema ObterEmpresaValidandoCadastroEAnuidadeComQuadroTecnico(string cnpj)
        {
            return ObterEmpresaValidandoCadastroEAnuidade(null, cnpj, true);
        }

        public EmpresaSistema ObterEmpresaValidandoParaEmissaoDeCertidao(int empresaPessoaID)
        {
            return ObterEmpresaValidandoParaEmissaoDeCertidao(empresaPessoaID, null);
        }

        public EmpresaSistema ObterEmpresaValidandoParaEmissaoDeCertidao(string cnpj)
        {
            return ObterEmpresaValidandoParaEmissaoDeCertidao(null, cnpj);
        }

        private EmpresaSistema ObterEmpresaValidandoCadastroEAnuidade(int? empresaPessoaID, string cnpj, bool validarQuadroTecnico)
        {
            var empresaSistema = empresaPessoaID.HasValue ? _repository.ObterPorID(empresaPessoaID) : _repository.ObterPorCnpj(cnpj);
            if (empresaSistema == null)
            {
                empresaSistema = new EmpresaSistema();
                empresaSistema.AdicionarQuebraDeRegra("Empresa do sistema não encontrada!");
                return empresaSistema;
            }

            if (validarQuadroTecnico && empresaSistema.PossuiRestricaoAtiva(ETipoRestricao.Decisão_Judicial________Impede_validar_anuidade_do_quadro_técnico_para_emissão_de_certidão))
                validarQuadroTecnico = false;

            var anuidade = validarQuadroTecnico ? _validaAnuidadeService.ValidarComQuadroTecnico(empresaSistema.PessoaID) : _validaAnuidadeService.Validar(empresaSistema.PessoaID);
            if (!anuidade.EhValido)
            {
                empresaSistema.LimparMensagem();
                empresaSistema.AdicionarQuebrasDeRegra(anuidade.ObterMensagens());
                return empresaSistema;
            }

            empresaSistema.EstadoValido();
            return empresaSistema;
        }
        private EmpresaSistema ObterEmpresaValidandoParaEmissaoDeCertidao(int? empresaPessoaID, string cnpj)
        {
            var empresaSistema = ObterEmpresaValidandoCadastroEAnuidade(empresaPessoaID, cnpj, true);
            if (!empresaSistema.EhValido) return empresaSistema;

            empresaSistema.VerificaSePodeEmitirCertidao();
            return empresaSistema;
        }
    }
}