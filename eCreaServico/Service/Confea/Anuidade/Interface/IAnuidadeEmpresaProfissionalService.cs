using System.Collections.Generic;
using Domain.Logic.Entities.Cadastro;
using Domain.Logic.Entities.Financeiro;

namespace eCreaServico.Service.Confea.Anuidade.Interface
{
    public interface IAnuidadeEmpresaProfissionalService
    {
        void InserirAnuidades();
        void AtualizarParcelasAnuidade();
        bool InserirAnuidadeQuitadaRecebidaDoConfea(List<AnuidadeProfissional> anuidadesDoConfea, ProfissionalSistema profissionalSistema);
    }
}