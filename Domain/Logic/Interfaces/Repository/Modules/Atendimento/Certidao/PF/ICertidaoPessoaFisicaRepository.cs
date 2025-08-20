namespace Domain.Logic.Interfaces.Repository.Modules.Atendimento.Certidao.PF
{
    using Architecture;
    using System;
    using Domain.Logic.Entities.Atendimento.Certidao.PF;
    using Domain.Logic.ConstantTypes.Atendimento;
    public interface ICertidaoPessoaFisicaRepository : IBaseRepositorio<CertidaoPessoaFisica>
    {
        int ObterMaiorIntervaloDeSelo();

        int ObterMaiorIntervaloDeSeloPorTipo(ETipoSelo tipoSelo);

        string ObterNumeroCertidao(int certidaoPessoaFisicaID);
        CertidaoPessoaFisica ObterPorNumero(Guid numero);
    }
}