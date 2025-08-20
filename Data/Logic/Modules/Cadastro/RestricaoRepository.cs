namespace Data.Logic.Modules.Cadastro
{
    using Architecture;
    using Commons.Util;
    using Context;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    public class RestricaoRepository : BaseRepositorio<Restricao, ECreaContext>, IRestricaoRepository
    {
        public Restricao ObterAtiva(ETipoRestricao tipoRestricao, int pessoaID)
        {
            var tipo = tipoRestricao.ToInt32();

            return ObterUltimo(r => r.Tipos.Any(rt => rt.ValorID == tipo)
                && r.SituacaoValorID == ESituacaoRestricao.ATIVO
                && r.PessoaID == pessoaID);
        }

        public Restricao ObterAtiva(ETipoRestricao tipoRestricao, List<int> titulos)
        {
            var tipo = tipoRestricao.ToInt32();
            return ObterUltimo(r => r.Tipos.Any(rt => rt.ValorID == tipo)
                                    && r.SituacaoValorID == ESituacaoRestricao.ATIVO
                                    && titulos.Contains(r.TituloProfissionalID ?? 0));
        }

        public bool TemRestricao(ETipoRestricao tipoRestricao, string cpfCnpj)
        {
            var tipo = tipoRestricao.ToInt32();
            cpfCnpj = cpfCnpj.RemoveMascara();
            return Existe(r => r.Tipos.Any(rt => rt.ValorID == tipo)
                && r.SituacaoValorID == ESituacaoRestricao.ATIVO
                && r.Pessoa.CpfCnpj == cpfCnpj);
        }

        public bool TemRestricao(ETipoRestricao tipoRestricao, int pessoaID, List<int> titulos = null)
        {
            var tipo = tipoRestricao.ToInt32();

            if (Existe(r => r.Tipos.Any(rt => rt.ValorID == tipo) && r.SituacaoValorID == ESituacaoRestricao.ATIVO && r.PessoaID == pessoaID))
                return true;

            if (titulos == null) return false;


            return Existe(r => r.Tipos.Any(rt => rt.ValorID == tipo)
                && r.SituacaoValorID == ESituacaoRestricao.ATIVO
                && r.TituloProfissionalID != null
                && titulos.Contains(r.TituloProfissionalID.Value));
        }

        public Restricao ObterRestricaoInterrompePrazoProcessualFinalizada(DateTime data)
        {
            return ObterSomente(r => r.DataInicio <= data && r.DataFinal >= data && r.SituacaoValorID == ESituacaoRestricao.FINALIZADO && r.Tipos.Any(t => t.ValorID == (int)ETipoRestricao.Interrompe_prazo_processual)).FirstOrDefault();
        }
    }
}
