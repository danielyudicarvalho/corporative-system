namespace Data.Logic.Modules.Cadastro.Arquivo.Anexo
{
    using System;
    using System.Linq;
    using Commons.Util;
    using Architecture;
    using Context;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Cadastro.Arquivo;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro.Arquivo.Anexo;

    public class SumarioAnexoRepository : BaseRepositorio<SumarioAnexo, ECreaContext>, ISumarioAnexoRepository
    {
        public IQueryable<SumarioAnexo> ObterAtivosPorChaveENomeTabela(int chavePrimaria, string nomeClass)
        {
            return ObterSomente(x => x.SituacaoValorID == ESituacaoSumarioAnexo.ATIVO && x.NomeTabela == nomeClass && x.ChavePrimariaTabela == chavePrimaria);
        }

        public SumarioAnexo ObterAtivoPorChaveENomeTabela(int chavePrimaria, string nomeClass)
        {
            return ObterUltimo(x => x.SituacaoValorID == ESituacaoSumarioAnexo.ATIVO && x.NomeTabela == nomeClass && x.ChavePrimariaTabela == chavePrimaria);
        }

        public bool PossuiAnexo(int chavePrimaria, string nomeClass)
        {
            return Existe(x => x.SituacaoValorID == ESituacaoSumarioAnexo.ATIVO && x.NomeTabela == nomeClass && x.ChavePrimariaTabela == chavePrimaria);
        }

        public SumarioAnexo ObterPorAnexoID(int anexoID)
        {
            return ObterUltimo(x => x.AnexoID == anexoID);
        }

        public SumarioAnexo ObterPorArquivoID(Guid arquivoID)
        {
            return Obter(x => x.ArquivoID == arquivoID);
        }
        public void Inserir(Anexo anexo)
        {
            var sumarioAnexo = new SumarioAnexo(anexo);
            
            if (!sumarioAnexo.EstadoValido()) return;

            if (!Inserir(sumarioAnexo))
            {
                anexo.AdicionarMensagem("Não foi possível salvar o anexo!", ETipoMensagem.ERRO);
                anexo.EhValido = false;
            }
            else
                anexo.SumarioAnexo = sumarioAnexo;
        }
    }
}