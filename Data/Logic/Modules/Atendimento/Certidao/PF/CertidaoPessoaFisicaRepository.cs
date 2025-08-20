namespace Data.Logic.Modules.Atendimento.Certidao.PF
{
    using System;
    using Domain.Logic.Entities.Atendimento.Certidao.PF;
    using Architecture;
    using Context;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Atendimento;
    using Domain.Logic.Interfaces.Repository.Modules.Atendimento.Certidao.PF;
    using System.Linq;
    public class CertidaoPessoaFisicaRepository : BaseRepositorio<CertidaoPessoaFisica, ECreaContext>, ICertidaoPessoaFisicaRepository
    {
        public int ObterMaiorIntervaloDeSelo()
        {
            return ObterSomente(x => x.SituacaoValorID != ESituacaoCertidaoPessoaFisica.CANCELADA && x.SeloFinal.HasValue)
                .AsEnumerable()
                .Select(x => x.SeloFinal.Value)
                .DefaultIfEmpty(0)
                .Max();
        }

        public int ObterMaiorIntervaloDeSeloPorTipo(ETipoSelo tipoSelo)
        {
            return  ObterSomente(x => x.SituacaoValorID != ESituacaoCertidaoPessoaFisica.CANCELADA && x.SeloFinal.HasValue && x.TipoSeloValorID == tipoSelo)
                 .AsEnumerable()
                 .Select(x => x.SeloFinal.Value)
                 .DefaultIfEmpty(0)
                 .Max();
        }
        public string ObterNumeroCertidao(int certidaoPessoaFisicaID)
        {
            return ObterPorID(certidaoPessoaFisicaID)?.Numero.ToString() ?? string.Empty;
        }

        public CertidaoPessoaFisica ObterPorNumero(Guid numero)
        {
            return Obter(x => x.Numero == numero);
        }
    }
}