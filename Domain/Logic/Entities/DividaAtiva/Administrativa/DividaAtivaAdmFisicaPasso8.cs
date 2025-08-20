namespace Domain.Logic.Entities.DividaAtiva
{
    using Cadastro.PF.Profissional;
    using Cadastro.PJ.Empresa;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.DividaAtiva;
    using System.Linq;

    public partial class DividaAtiva
    {
        internal void RealizarOperacoesParaConcluir(int usuarioID, ProfissionalSistema profissionalSistema)
        {
            RealizarOperacoesParaConcluir(usuarioID, profissionalSistema, null);
        }

        internal void RealizarOperacoesParaConcluir(int usuarioID, EmpresaSistema empresaSistema)
        {
            RealizarOperacoesParaConcluir(usuarioID, null, empresaSistema);
        }

        internal void Concluir(int usuarioID)
        {
            if (SituacaoValorID != ESituacaoDividaAtiva.PRÉ_CADASTRO) return;

            SituacaoValorID = ObterSituacaoParaConclusao();
            DividaAtivaCobrancaValida?.AtribuirSituacaoPagamentoParaConclusaoDividaAtiva(usuarioID);
            AtualizarUltimoPasso(EPassoDividaAtiva.Passo_8________Conclusão, usuarioID);
            AdicionarHistorico(ObterAcaoParaConclusao(), usuarioID);
        }

        internal ESituacaoDividaAtiva ObterSituacaoParaConclusao()
        {
            var situacao = ESituacaoDividaAtiva.GERADO;
            if (!DividaAtivaCobrancaValidaID.HasValue) return situacao;

            switch (DividaAtivaCobrancaValida.TipoCobrancaValorID)
            {
                case ETipoCobrancaDividaAtiva.CDA:
                    situacao = ESituacaoDividaAtiva.CDA_GERADA;
                    break;
                case ETipoCobrancaDividaAtiva.CADIN:
                    situacao = ESituacaoDividaAtiva.CADIN;
                    break;
                case ETipoCobrancaDividaAtiva.Carta_de_Cobrança:
                    situacao = ESituacaoDividaAtiva.CARTA_DE_COBRANÇA_GERADA;
                    break;
                case ETipoCobrancaDividaAtiva.Protesto:
                    situacao = ESituacaoDividaAtiva.EM_PROTESTO;
                    break;
            }

            return situacao;
        }

        internal EAcaoDividaAtiva ObterAcaoParaConclusao()
        {
            EAcaoDividaAtiva acaoValorID = 0;

            switch (SituacaoValorID)
            {
                case ESituacaoDividaAtiva.GERADO:
                    acaoValorID = EAcaoDividaAtiva.Gerado;
                    break;
                case ESituacaoDividaAtiva.CDA_GERADA:
                    acaoValorID = EAcaoDividaAtiva.CDA_Gerada;
                    break;
                case ESituacaoDividaAtiva.CADIN:
                    acaoValorID = EAcaoDividaAtiva.CADIN;
                    break;
                case ESituacaoDividaAtiva.CARTA_DE_COBRANÇA_GERADA:
                    acaoValorID = EAcaoDividaAtiva.Carta_de_Cobrança_Gerada;
                    break;
                case ESituacaoDividaAtiva.EM_PROTESTO:
                    acaoValorID = EAcaoDividaAtiva.Protestado;
                    break;
            }

            return acaoValorID;
        }

        public void VerificaSePossuiCobrancaAtivaCADINParaProtesto()
        {
            if (!PossuiCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.CADIN)) return;

            AdicionarQuebraDeRegra($"Não é permitido informar {EPassoDividaAtiva.Passo_5________Informações_do_CADIN.Descricao()} e {EPassoDividaAtiva.Passo_6________Informações_do_Protesto.Descricao()} ao mesmo tempo!");
        }

        private void OrdenarCobrancasParaConcluir()
        {
            if (!CobrancasAtivas.Any()) return;

            var ordem = DividaAtivaCobranca.NumeroOrdemInicial;
            if (PossuiCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.Carta_de_Cobrança))
            {
                ObterCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.Carta_de_Cobrança).Ordem = ordem;
                ordem++;
            }

            if (PossuiCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.CDA))
            {
                ObterCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.CDA).Ordem = ordem;
                ordem++;
            }

            if (PossuiCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.CADIN))
                ObterCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.CADIN).Ordem = ordem;
            else if (PossuiCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.Protesto))
                ObterCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.Protesto).Ordem = ordem;
        }
        private void VerificaSePossuiPagamentoNaoVinculadoUltimaCobranca()
        {
            if (CobrancasAtivas.All(c => !c.PossuiPagamentoAtivo()) || ObterUltimaCobrancaAtivaComPagamento().DividaAtivaCobrancaID == DividaAtivaCobrancaValidaID) return;

            AdicionarQuebraDeRegra($"O pagamento foi informado na cobrança {ObterUltimaCobrancaAtivaComPagamento().TipoCobrancaValorID.Descricao()} e o mesmo deve ser informado na última cobrança válida {DividaAtivaCobrancaValida.TipoCobrancaValorID.Descricao()}!");
        }
        private void RealizarOperacoesParaConcluir(int usuarioID, ProfissionalSistema profissionalSistema, EmpresaSistema empresaSistema)
        {
            if (CobrancasAtivas.Any())
            {
                OrdenarCobrancasParaConcluir();
                DividaAtivaCobrancaValida = CobrancasAtivas.OrderByDescending(c => c.Ordem).First();
                DividaAtivaCobrancaValidaID = DividaAtivaCobrancaValida.DividaAtivaCobrancaID;

                VerificaSePossuiPagamentoNaoVinculadoUltimaCobranca();
            }

            if (TipoProcessoValorID == ETipoProcessoDividaAtiva.Anuidade)
            {
                DividaAtivaAI?.Cancelar(usuarioID);

                if (profissionalSistema != null)
                    RealizarOperacoesAnuidadeParaConcluir(usuarioID, profissionalSistema);
                else if (empresaSistema != null)
                    RealizarOperacoesAnuidadeParaConcluir(usuarioID, empresaSistema);
            }
            else
                AnuidadesAtivas.ToList().ForEach(a => a.Cancelar(usuarioID));
        }
    }
}