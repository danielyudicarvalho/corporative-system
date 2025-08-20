namespace Application.Interfaces.Modules.Cadastro.PessoaFisica.ProfissionalSistema
{
    using Architecture;
    using Domain.Logic.Entities.Cadastro.PF.Profissional.SincronizacaoMobile;
    using System.Collections.Generic;

    public interface IProfissionalSistemaJsonSincronizacaoMobileApplication : IBaseApplication<ProfissionalSistemaJsonSincronizacaoMobile>
    {
        int ObterTotalProfissionaisSincronizacaoMobile();
        List<ProfissionalSistemaJsonSincronizacaoMobile> ObterProfissionaisSincronizacaoMobile(int quantidadeMaximaRegistros, int profissionalSistemaJsonSincronizacaoMobileID);
        void InserirAtualizarProfissionais(List<ProfissionalSistemaJsonSincronizacaoMobile> profissionais);
        void CancelarJsonDeProfissionaisNaoAtivos();
    }
}