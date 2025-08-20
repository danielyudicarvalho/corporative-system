using Business.Architecture;
using Commons.Util;
using Domain.Logic.ConstantTypes;
using Domain.Logic.ConstantTypes.Fiscalizacao;
using Domain.Logic.Entities.Fiscalizacao.Auto;
using Repository.Logic.Modules.Fiscalizacao.Auto;
using Repository.Logic.Modules.IFiscalizacao.Auto;
using System;

namespace Business.Logic.Fiscalizacao.Auto
{
    public class HistoricoAutoInfracaoBusiness : BaseBusiness<HistoricoAutoInfracao>
    {
        private readonly IHistoricoAutoInfracaoRepository repository;

        public HistoricoAutoInfracaoBusiness()
        {
            repository = new HistoricoAutoInfracaoRepository();
        }

        public HistoricoAutoInfracao MontarHistorico(EAcaoAutoInfracao acaoHistoricoValorID, int usuarioHistoricoID,
            DateTime dataHistorico,
            ESituacaoAutoInfracao? situacaoValorID, int? enderecoAutuadoFiscalizacaoID, int? areaModalidadeID)
        {
            return MontarHistorico(acaoHistoricoValorID, usuarioHistoricoID, dataHistorico, situacaoValorID,
                enderecoAutuadoFiscalizacaoID, areaModalidadeID,null,null);
        }

        public HistoricoAutoInfracao MontarHistorico(EAcaoAutoInfracao acaoHistoricoValorID,  int usuarioHistoricoID, DateTime dataHistorico, 
                                                     ESituacaoAutoInfracao? situacaoValorID, int? enderecoAutuadoFiscalizacaoID, int? areaModalidadeID,int? autoSubstitutoID, int? autoSubstituidoID)
        {
            Entidade = new HistoricoAutoInfracao
            {
                AcaoHistoricoValorID = acaoHistoricoValorID,
                UsuarioHistoricoID = usuarioHistoricoID,
                DataHistorico =  dataHistorico,
                SituacaoValorID = situacaoValorID,
                EnderecoAutuadoFiscalizacaoID = enderecoAutuadoFiscalizacaoID,
                AreaModalidadeID = areaModalidadeID,
                AutoSubstituidoID = autoSubstituidoID,
                AutoSubstitutoID = autoSubstitutoID
            };

            EstadoValido();

            return Entidade;
        }

        public override void ConsultarPaginacao()
        {
            throw new NotImplementedException();
        }

        protected override void PrepararParametrosDaConsulta()
        {
            throw new NotImplementedException();
        }

        protected override int ContarPaginacao()
        {
            throw new NotImplementedException();
        }

        protected override bool EstadoValido()
        {
            if (Entidade.AcaoHistoricoValorID == 0)
            {
                AdicionarMensagem("Informe a ação do histórico!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }

            if (Entidade.UsuarioHistoricoID == 0)
            {
                AdicionarMensagem("Informe o usuário do histórico!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }

            if (Entidade.DataHistorico == new DateTime())
            {
                AdicionarMensagem("Informe a data do histórico!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }

            return EhValido;
        }
    }
}
