namespace Domain.Logic.Interfaces.Service.Modules.Cadastro.PessoaFisica.ProfissionalSistema
{
    using Entities.Cadastro.PF.Profissional.SincronizacaoMobile;
    using System.Collections.Generic;

    public interface IProfissionalSistemaJsonSincronizacaoMobileService
    {
        void InserirAtualizarProfissionais(List<ProfissionalSistemaJsonSincronizacaoMobile> profissionais);
        void CancelarJsonDeProfisisonaisNaoAtivos();
    }
}