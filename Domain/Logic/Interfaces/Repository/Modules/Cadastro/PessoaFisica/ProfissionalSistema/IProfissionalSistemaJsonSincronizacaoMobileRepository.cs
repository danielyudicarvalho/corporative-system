namespace Domain.Logic.Interfaces.Repository.Modules.Cadastro.PessoaFisica.ProfissionalSistema
{
    using Architecture;
    using Entities.Cadastro.PF.Profissional.SincronizacaoMobile;
    using System.Collections.Generic;

    public interface IProfissionalSistemaJsonSincronizacaoMobileRepository : IBaseRepositorio<ProfissionalSistemaJsonSincronizacaoMobile>
    {
        int ObterTotalProfissionaisSincronizacaoMobile();
        List<ProfissionalSistemaJsonSincronizacaoMobile> ObterProfissionaisSincronizacaoMobile(int quantidadeMaximaRegistros, int profissionalSistemaJsonSincronizacaoMobileID);
        List<ProfissionalSistemaJsonSincronizacaoMobile> ObterProfissionaisParaCancelarJson();
    }
}