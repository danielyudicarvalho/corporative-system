namespace Domain.Logic.Entities.DividaAtiva
{
    using ConstantTypes;
    using ConstantTypes.DividaAtiva;
    using System;
    using System.Linq;
    public partial class DividaAtiva
    {
        public ESituacaoDividaAtiva[] SituacoesQuePermiteAlterarDataTermoInicial()
        {
            return new[] {ESituacaoDividaAtiva.GERADO, ESituacaoDividaAtiva.CARTA_DE_COBRANÇA_GERADA, ESituacaoDividaAtiva.CADIN};
        }

        public bool PodeAlterarDataTermoInicial()
        {
            return SituacoesQuePermiteAlterarDataTermoInicial().Contains(SituacaoValorID)
                   && TipoProcessoValorID == ETipoProcessoDividaAtiva.Auto_de_infração;
        }

        internal void VerificaSePodeAlterarDataDoTermoInicial()
        {
            VerificaSeEhDoTipo(ETipoProcessoDividaAtiva.Auto_de_infração);

            VerificaSeEstaComSituacao(SituacoesQuePermiteAlterarDataTermoInicial());

            ProcessoAdministrativo.VerificaSeEstaComSituacao(ESituacaoProcessoAdministrativo.ATIVO);

            if (ProcessoAdministrativo.EhValido) return;

            AdicionarQuebrasDeRegra(ProcessoAdministrativo.ObterMensagens());
        }
        internal void AtualizarDataTermoInicialDataInicioJurusValorDevido(string justificativa, DateTime dataTermoInicial, DateTime dataInicioJuros, decimal valorDevido, int usuarioID)
        {
            VerificaSePodeAlterarDataDoTermoInicial();
            if (!EhValido) return;

            Descricao = justificativa;
            DividaAtivaAI.AtualizarDataTermoInicialDataInicioJurusValorDevido(dataTermoInicial, dataInicioJuros, valorDevido, usuarioID);

            if (DividaAtivaAI.EhValido)
                AdicionarHistorico(EAcaoDividaAtiva.Alterar_Data_do_Termo_Inicial, usuarioID);
            else
                AdicionarQuebrasDeRegra(DividaAtivaAI.ObterMensagens());
        }

    }
}