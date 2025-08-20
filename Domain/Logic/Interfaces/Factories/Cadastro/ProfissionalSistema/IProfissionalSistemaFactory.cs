namespace Domain.Logic.Interfaces.Factories.Cadastro.ProfissionalSistema
{
    using Entities.Cadastro.PF.Profissional;
    public interface IProfissionalSistemaFactory
    {
        ProfissionalSistema Profissional { get; }
        ProfissionalSistema ProfissionalInativo { get; }
        ProfissionalSistema ProfissionalSemEnderecoCorrespondencia { get; }
        ProfissionalSistema ProfissionalVistoSemEndercoMS { get; }
        ProfissionalSistema ProfissionalComDesconto90PorCento { get; }
        ProfissionalSistema ProfissionalSemDesconto90PorCento { get; }
        ProfissionalSistema ProfissionalComMaisDeTresExerciciosEmAberto { get; }
        ProfissionalSistema ProfissionalSemDescontoComExercicioAnteriorEmAbertoCancelado { get; }
        ProfissionalSistema ProfissionalProvisorioVencido { get; }
        ProfissionalSistema ProfissionalComPrimeiraAnuidadeEmAberto { get; }
        ProfissionalSistema ProfissionalComRenegociacaoEmAberto { get; }
        ProfissionalSistema ProfissionalSemDescontoComExercicioAnteriorEmAberto { get; }
        ProfissionalSistema ProfissionalComDescontoNoExercicioAnteriorComExercicioAnteriorEmAberto { get; }
        ProfissionalSistema ProfissionalComDescontoNoExercicioAtualComExercicioAnteriorEmAberto { get; }
        ProfissionalSistema ProfissionalComPagamentoIniciadoEComParcelamentoEmAberto { get; }
        ProfissionalSistema ProfissionalComDescontoComExercicioAnteriorEmAberto { get; }
        ProfissionalSistema ProfissionalComRestricaoDeAnuidade { get; }
        ProfissionalSistema ProfissionalSemTitulo { get; }
        ProfissionalSistema ProfissionalNivelTecnicoComDesconto90PorCento { get; }
        ProfissionalSistema ProfissionalSemAnuidade { get; }
        ProfissionalSistema ProfissionalComAnuidadeRecebidaDoConfeaEmABerto { get; }
        ProfissionalSistema ProfissionalComAnuidadeDoExercicioAtiva { get; }
        ProfissionalSistema ProfissionalComAnuidadeDoExercicioPaga { get; }
        ProfissionalSistema ProfissionalComAnuidadeDoExercicioParceladaEmDia { get; }
    }
}