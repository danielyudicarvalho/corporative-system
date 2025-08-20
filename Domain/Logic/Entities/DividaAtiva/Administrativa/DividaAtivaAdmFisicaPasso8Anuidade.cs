namespace Domain.Logic.Entities.DividaAtiva
{
    using Cadastro.PF.Profissional;
    using Cadastro.PJ.Empresa;

    public partial class DividaAtiva
    {
        private void RealizarOperacoesAnuidadeParaConcluir(int usuarioID, ProfissionalSistema profissionalSistema)
        {
            foreach (var anuidade in AnuidadesAtivas)
            {
                var anuidadeProfissional = profissionalSistema.ObterAnuidadeAtivaPorExercicio(anuidade.Exercicio);
                if (anuidadeProfissional == null) continue;
                
                if (anuidade.AnuidadeProfissional == null)
                    anuidade.AnuidadeProfissional = anuidadeProfissional;

                anuidade.CancelarCancelarGuiasSemPagamentoAnuidade(usuarioID);
            }
        }
        private void RealizarOperacoesAnuidadeParaConcluir(int usuarioID, EmpresaSistema empresaSistema)
        {
            foreach (var anuidade in AnuidadesAtivas)
            {
                var anuidadeEmpresa = empresaSistema.ObterAnuidadeAtivaPorExercicio(anuidade.Exercicio);
                if (anuidadeEmpresa == null) continue;
               
                if (anuidade.AnuidadeEmpresa == null)
                    anuidade.AnuidadeEmpresa = anuidadeEmpresa;

                anuidade.CancelarCancelarGuiasSemPagamentoAnuidade(usuarioID);
            }
        }
    }
}