namespace Repository.Logic.Modules.Fiscalizacao.FichaVisita
{
    using Architecture;
    using Commons.Util;
    using Context;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Fiscalizacao;
    using Domain.Logic.Entities.Fiscalizacao.FichaVisita;
    using Modules.IFiscalizacao.FichaVisita;
    using System.Linq;

    public class FichaVisitaRepository : RepositorioGenerico<FichaVisita, FiscalizacaoContext>, IFichaVisitaRepository
    {
        public EnderecoFiscalizacao ObterEnderecoContratante(string cpfCnpj)
        {
            cpfCnpj = cpfCnpj.RemoveMascara();
            return ObterUltimo(x => x.SituacaoValorID == ESituacaoFichaVisita.CONCLUÍDA && x.CpfCnpjContratante == cpfCnpj)?.EnderecosContratante?.LastOrDefault();
        }

        public EnderecoFiscalizacao ObterEnderecoProprietario(string cpfCnpj)
        {
            cpfCnpj = cpfCnpj.RemoveMascara();
            return ObterUltimo(x => x.SituacaoValorID == ESituacaoFichaVisita.CONCLUÍDA && x.CpfCnpjContratante == cpfCnpj)?.EnderecosProprietario?.LastOrDefault();
        }

        public FichaVisita ObterFichaPorNumeroFichaVisitaMobile(string numeroFichaVisitaMobile)
        {
            return Obter(x => x.NumeroFichaVisitaMobile.Equals(numeroFichaVisitaMobile));
        }

        public IQueryable<FichaVisita> ObterFichasDeVisitaConcluidasQuePodemGerarComunicado(int? fiscalPessoaID)
        {
            return ObterSomente(x => x.SituacaoValorID == ESituacaoFichaVisita.CONCLUÍDA
                && x.Responsaveis.Any(u => u.Atividades.Any(j => j.IrregularidadesFiscalizadas.Any()))
                    && (fiscalPessoaID == null || x.FiscalPessoaID == fiscalPessoaID)
                    && x.Responsaveis.Any(r => r.Atividades.Any(a => a.IrregularidadesFiscalizadas.Any(ir => !ir.Comunicados.Any() && !ir.AutosDeInfracao.Any() && ir.DeveGerarComunicado))));
        }

        public FichaVisita ObterPorProcessoAdministrativoID(int processoAdministrativoID)
        {
            return ObterUltimo(x => x.ProcessoAdministrativoID == processoAdministrativoID);
        }
    }
}