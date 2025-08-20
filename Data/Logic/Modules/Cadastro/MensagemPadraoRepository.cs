namespace Data.Logic.Modules.Cadastro
{
    using Architecture;
    using Context;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro;
    using Domain.Logic.ConstantTypes;

    public class MensagemPadraoRepository : BaseRepositorio<MensagemPadrao, ECreaContext>, IMensagemPadraoRepository
    {
        public MensagemPadrao ObterMensagemPadraoAtiva(ETipoMensagemPadrao tipoMensagemPadrao)
        {
            return Obter(x => x.TipoMensagemPadraoValorID == tipoMensagemPadrao && x.SituacaoValorID == ESituacao.ATIVO);
        }
    }
}