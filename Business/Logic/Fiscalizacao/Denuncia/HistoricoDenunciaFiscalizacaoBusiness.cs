namespace Business.Logic.Fiscalizacao.Denuncia
{
    using Architecture;
    using Domain.Logic.Entities.Fiscalizacao.Denuncia;
    using System;
    using static System.DateTime;
    using Domain.Logic.ConstantTypes;

    public class HistoricoDenunciaFiscalizacaoBusiness : BaseBusiness<HistoricoDenunciaFiscalizacao>
    {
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
            throw new NotImplementedException();
        }

        public HistoricoDenunciaFiscalizacao MontarAnaliseDenuncia(DenunciaFiscalizacao denuncia)
        {
            var h = new HistoricoDenunciaFiscalizacao();
            h.DenunciaFiscalizacaoID = denuncia.DenunciaFiscalizacaoID;
            h.SituacaoValorID = denuncia.SituacaoValorID;
            h.DataCadastro = denuncia.DataAtualizacao.Value;
            h.UsuarioCadastroID = denuncia.UsuarioAtualizacaoID.Value;
            return h;
        }

        public HistoricoDenunciaFiscalizacao MontarHistoricoDistribuirDenuncia(DenunciaFiscalizacao denuncia, int novoFiscalID, int usuarioID)
        {
            var h = new HistoricoDenunciaFiscalizacao();
            h.DataCadastro = Now;
            h.SituacaoValorID = ESituacaoDenuncia.EM_ANDAMENTO;
            h.FiscalPessoaID = novoFiscalID;
            h.UsuarioCadastroID = usuarioID;
            return h;
        }

        public HistoricoDenunciaFiscalizacao MontarApontar(ApontarDenunciaFiscalizacao apontar, DateTime dataCadastro, int usuarioID, int fiscalPessoaID)
        {
            var h = new HistoricoDenunciaFiscalizacao();
            h.DenunciaFiscalizacaoID = apontar.DenunciaFiscalizacaoID;
            h.SituacaoValorID = (ESituacaoDenuncia)apontar.SituacaoValorID;
            h.DataCadastro = dataCadastro;
            h.UsuarioCadastroID = usuarioID;
            h.FiscalPessoaID = fiscalPessoaID;
            return h;
        }
    }
}