using Domain.Logic.Entities.Cadastro.PJ.Empresa;

namespace Domain.Logic.Interfaces.Factories.Cadastro.Empresa
{
    public interface IEmpresaSistemaFactory
    {

        EmpresaSistema EmpresaInativa { get; }

        EmpresaSistema EmpresaTipoBanco { get; }

        EmpresaSistema EmpresaMatrizSemCapitalSocial { get; }

        EmpresaSistema EmpresaFilialSemMatriz { get; }

        EmpresaSistema EmpresaFilialSemCapitalSocial { get; }

        EmpresaSistema EmpresaFilialMatrizSemCapitalSocial { get; }

        EmpresaSistema EmpresaComRestricaoDeAnuidade { get; }

        EmpresaSistema EmpresaSemEndereco { get; }

        EmpresaSistema EmpresaSemEnderecoCorrespondencia { get; }

        EmpresaSistema EmpresaVistoObraServico { get; }

        EmpresaSistema EmpresaComAnuidadeDoExercicioPaga { get; }

        EmpresaSistema EmpresaComPrimeiraAnuidadeEmAberto { get; }

        EmpresaSistema EmpresaComMaisTresAnuidadeEmAberto { get; }

        EmpresaSistema EmpresaComRenegociacaoEmAberto { get; }

        EmpresaSistema EmpresaComParcelamentoEmDia { get; }

        EmpresaSistema EmpresaComParcelamentoIniciadoEComParcelasEmAberto { get; }

        EmpresaSistema GeraEmpresaComCapitalSocial(decimal capitalSocial);

        EmpresaSistema GeraEmpresaComCapitalSocialEAnuidadeDoExercicioAnteriorEmAberto(decimal capitalSocial, int exercio);

        EmpresaSistema GeraEmpresaComCapitalSocialEAsDuasAnuidadesAnteriroresEmAberto(decimal capitalSocial, int exercio);

        EmpresaSistema GeraEmpresaFilialSemCapitalSocial(decimal capitalSocialMariz);

    }
}
