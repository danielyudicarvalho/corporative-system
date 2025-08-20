namespace Domain.Logic.Services.Anuidade.Empresa
{
    using Architecture;
    using ConstantTypes.Cadastro;
    using Entities.Anuidade;
    using Entities.Cadastro.PJ.Empresa;
    using Interfaces.Repository.Modules.Anuidade.Empresa;
    using Interfaces.Repository.Modules.Cadastro.PessoaJuridica.EmpresaSistema;
    using Interfaces.Service.Modules.Anuidade.Empresa;
    using Interfaces.Service.Modules.Anuidade.Profissional;
    using System.Linq;

    public class ValidaAnuidadeEmpresaService : BaseService<AnuidadeEmpresa>, IValidaAnuidadeEmpresaService
    {
        private readonly IValidaAnuidadeProfissionalService _validaAnuidadeProfissionalService;
        private readonly IEmpresaSistemaRepository _empresaSistemaRepository;

        public ValidaAnuidadeEmpresaService(IAnuidadeEmpresaRepository repository, IEmpresaSistemaRepository empresaSistemaRepository,
            IValidaAnuidadeProfissionalService validaAnuidadeProfissionalService) : base(repository)
        {
            _empresaSistemaRepository = empresaSistemaRepository;
            _validaAnuidadeProfissionalService = validaAnuidadeProfissionalService;
        }

        public AnuidadeEmpresa Validar(int empresaSistemaID)
        {
            return Validar(empresaSistemaID, false);
        }

        public AnuidadeEmpresa ValidarComQuadroTecnico(int empresaSistemaID)
        {
            return Validar(empresaSistemaID, true);
        }

        private AnuidadeEmpresa Validar(int empresaSistemaID, bool quadroTecnico)
        {
            var anuidadeEmpresa = new AnuidadeEmpresa();
            var empresaSistema = _empresaSistemaRepository.ObterPorID(empresaSistemaID);

            ValidarAnuidade(ref anuidadeEmpresa, empresaSistema, quadroTecnico);
            if (empresaSistema.TipoEmpresaValorID != ETipoEmpresa.Consórcio) return anuidadeEmpresa;

            foreach (var componente in empresaSistema.ComponentesAtivos)
            {
                if (componente.EmpresaSistemaID.HasValue)
                    ValidarAnuidade(ref anuidadeEmpresa, componente.EmpresaSistema, quadroTecnico);
                else
                {
                    var empresa = _empresaSistemaRepository.ObterAtivaPorCnpj(componente.CpfCnpjComponente);

                    if (empresa == null) continue;

                    ValidarAnuidade(ref anuidadeEmpresa, empresa, quadroTecnico);
                }
            }

            return anuidadeEmpresa;
        }

        private void ValidarAnuidade(ref AnuidadeEmpresa anuidadeEmpresa, EmpresaSistema empresaSistema, bool quadroTecnico)
        {
            if (empresaSistema == null)
            {
                anuidadeEmpresa.AdicionarQuebraDeRegra("Empresa não informada para validar Anuidade!");
                return;
            }

            empresaSistema.EstaEmDiaComAnuidade();
            if (!empresaSistema.EhValido) anuidadeEmpresa.AdicionarQuebrasDeRegra(empresaSistema.ObterMensagens());

            if (!quadroTecnico || !empresaSistema.ProfissionaisQuadroTecnicoValidos.Any()) return;

            foreach (var quadro in empresaSistema.ProfissionaisQuadroTecnicoValidos)
            {
                var anuidade = _validaAnuidadeProfissionalService.Validar(quadro.ProfissionalPessoaID);
                if (anuidade.EhValido) continue;

                anuidadeEmpresa.AdicionarQuebrasDeRegra(anuidade.ObterMensagens());
            }
        }
    }
}