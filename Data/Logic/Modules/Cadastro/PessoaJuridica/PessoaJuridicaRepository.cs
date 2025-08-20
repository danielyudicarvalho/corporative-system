namespace Data.Logic.Modules.Cadastro.PessoaJuridica
{
    using System.Linq;
    using Architecture;
    using Context;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.Entities.Cadastro.PJ;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro.PessoaJuridica;

    public class PessoaJuridicaRepository : BaseRepositorio<PessoaJuridica, ECreaContext>, IPessoaJuridicaRepository
    {
        public IQueryable<PessoaJuridica> ObterAtivasPorTipos(ETipoEmpresa[] tipos)
        {
            return ObterSomente(x => tipos.Contains(x.TipoEmpresaValorID));
        }

        public IQueryable<PessoaJuridica> ObterInstituicaoDeEnsinoParaCadastroConselheiro()
        {
            return ObterSomente(x => x.TipoEmpresaValorID == ETipoEmpresa.Instituição_de_Ensino
                && x.SituacaoValorID != ESituacaoPessoa.CANCELADO
                && x.Campus.Any(c=> c.SituacaoValorID == ESituacao.ATIVO && c.Municipio.UnidadeFederativaID == (int)EUF.MS));
        }

        public IQueryable<PessoaJuridica> ObterPessoaPorRazaoSocial(string razaoSocial, int qtdRegistros)
        {
            var situacoesValidas = new[] { ESituacaoPessoa.ATIVO, ESituacaoPessoa.PENDENTE };

            return ObterSomente(x => x.RazaoSocial.StartsWith(razaoSocial)
                                     && situacoesValidas.Contains(x.SituacaoValorID)).Take(qtdRegistros);
        }
    }
}