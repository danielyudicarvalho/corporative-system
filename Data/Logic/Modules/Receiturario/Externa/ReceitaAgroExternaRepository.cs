namespace Data.Logic.Modules.Receiturario.Externa
{
    using Architecture;
    using Context;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Receituario.Externa;
    using Domain.Logic.Interfaces.Repository.Modules.Receiturario.Externa;
    using System.Linq;

    public class ReceitaAgroExternaRepository : BaseRepositorio<ReceitaAgroExterna, ECreaContext>, IReceitaAgroExternaRepository
    {
        public IQueryable<ReceitaAgroExterna> ObterReceitasQueEstaoAguardandoProcessamento(int quantidade)
        {
            return ObterSomente(x => x.SituacaoValorID == ESituacaoReceitaAgroExterna.AGUARDANDO_PROCESSAMENTO && !x.CulturaValidarIagro && x.Recomendacoes.All(r => !r.DiagnosticoValidarIagro
               && !r.ProdutoValidarIagro && !r.ModalidadeValidarIagro && !r.ClasseAgronomicaValidarIagro)).Take(quantidade);
        }

        public IQueryable<ReceitaAgroExterna> ObterReceitasQueEstaoAguardandoProcessamentoParaValidarNoWbsIagro(int quantidade)
        {
            return ObterSomente(x => x.SituacaoValorID == ESituacaoReceitaAgroExterna.AGUARDANDO_PROCESSAMENTO && (x.CulturaValidarIagro || x.Recomendacoes.Any(r => r.DiagnosticoValidarIagro
                || r.ProdutoValidarIagro || r.ModalidadeValidarIagro || r.ClasseAgronomicaValidarIagro))).Take(quantidade);
        }

        public IQueryable<ReceitaAgroExterna> ObterReceitasQueEstaoPendentes(int quantidade)
        {
            return ObterSomente(x => x.SituacaoValorID == ESituacaoReceitaAgroExterna.PENDENTE).Take(quantidade);
        }

        public bool ReceitaJaFoiRecebidaComSituacaoDiferenteDeErroDeValidacao(string numeroReceita, string cpfCnpj, string cpf)
        {
            return Existe(r => r.NumeroReceita == numeroReceita && r.CpfProfissional == cpf && r.ProfissionalCredenciado.ReceitaAgroCredenciamento.UsuarioWbs.CpfCnpj == cpfCnpj && r.SituacaoValorID != ESituacaoReceitaAgroExterna.ERRO_DE_VALIDAÇÃO);
        }

        public ReceitaAgroExterna ObterPorCpfNumeroReceitaExterna(string cpf, string numeroReceitaExterna)
        {
            return ObterUltimo(x => x.CpfProfissional == cpf && x.NumeroReceita == numeroReceitaExterna);
        }
    }
}