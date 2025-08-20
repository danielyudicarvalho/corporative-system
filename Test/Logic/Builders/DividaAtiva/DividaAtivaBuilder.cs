namespace Test.Logic.Builders.DividaAtiva
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.DividaAtiva;
    using Domain.Logic.Entities.DividaAtiva;
    using Domain.Logic.Entities.DividaAtiva.TermoConfissao;
    using Domain.Logic.Entities.Processo;
    using Domain.Logic.Entities.Processo.Administrativo;
    using Domain.Logic.Entities.Processo.AutoInfracao;
    using System;
    using System.Collections.Generic;

    internal class DividaAtivaBuilder
    {
        private int dividaAtivaID;
        private int processoAdministrativoID;
        private int? processoAutoInfracaoID;
        private ETipoProcessoDividaAtiva tipoProcessoValorID;
        private DateTime dataRecebimento;
        private int? dividaAtivaCobrancaValidaID;
        private int? ultimaDividaAtivaAtualizacaoPassoID;
        private EFaseDividaAtiva faseValorID;
        private ESituacaoDividaAtiva situacaoValorID;
        private string descricao;
        private int? processoMotivoID;
        private int usuarioCadastroID;
        private DateTime dataCadastro;
        private DividaAtivaAI dividaAtivaAI;
        private DividaAtivaTCRescindido dividaAtivaTcRescindido;
        private ProcessoAdministrativo processoAdministrativo;
        private DividaAtivaAtualizacaoPasso ultimoPasso;
        private DividaAtivaCobranca dividaAtivaCobrancaValida;
        private ProcessoMotivo processoMotivo;
        private ProcessoAutoInfracao processoAutoInfracao;
        private readonly IList<DividaAtivaAnuidade> anuidades = new List<DividaAtivaAnuidade>();
        private readonly IList<DividaAtivaAtualizacaoPasso> passos = new List<DividaAtivaAtualizacaoPasso>();
        private readonly IList<DividaAtivaCobranca> cobrancas = new List<DividaAtivaCobranca>();
        private readonly IList<DividaAtivaHistorico> historicos = new List<DividaAtivaHistorico>();

        internal static DividaAtivaBuilder CriarUmaNovaDividaAtiva()
        {
            return new DividaAtivaBuilder();
        }

        internal DividaAtivaBuilder ComDividaAtivaID(int dividaAtivaID)
        {
            this.dividaAtivaID = dividaAtivaID;
            return this;
        }

        internal DividaAtivaBuilder ComProcessoAdministrativoID(int processoAdministrativoID)
        {
            this.processoAdministrativoID = processoAdministrativoID;
            return this;
        }

        internal DividaAtivaBuilder ComProcessoAdministrativo(ProcessoAdministrativo processoAdministrativo)
        {
            this.processoAdministrativo = processoAdministrativo;
            processoAdministrativoID = processoAdministrativo.ProcessoAdministrativoID;
            return this;
        }

        internal DividaAtivaBuilder ComTipoProcesso(ETipoProcessoDividaAtiva tipoProcessoValorID)
        {
            this.tipoProcessoValorID = tipoProcessoValorID;
            return this;
        }

        internal DividaAtivaBuilder ComDataRecebimento(DateTime dataRecebimento)
        {
            this.dataRecebimento = dataRecebimento;
            return this;
        }

        internal DividaAtivaBuilder ComDividaAtivaCobrancaValidaID(int dividaAtivaCobrancaValidaID)
        {
            this.dividaAtivaCobrancaValidaID = dividaAtivaCobrancaValidaID;
            return this;
        }

        internal DividaAtivaBuilder ComDividaAtivaCobrancaValida(DividaAtivaCobranca dividaAtivaCobrancaValida)
        {
            this.dividaAtivaCobrancaValida = dividaAtivaCobrancaValida;
            dividaAtivaCobrancaValidaID = dividaAtivaCobrancaValida.DividaAtivaCobrancaID;
            return this;
        }

        internal DividaAtivaBuilder ComUltimaDividaAtivaAtualizacaoPassoID(int ultimaDividaAtivaAtualizacaoPassoID)
        {
            this.ultimaDividaAtivaAtualizacaoPassoID = ultimaDividaAtivaAtualizacaoPassoID;
            return this;
        }

        internal DividaAtivaBuilder ComUltimoPasso(DividaAtivaAtualizacaoPasso ultimoPasso)
        {
            this.ultimoPasso = ultimoPasso;
            ultimaDividaAtivaAtualizacaoPassoID = ultimoPasso.DividaAtivaAtualizacaoPassoID;
            return this;
        }

        internal DividaAtivaBuilder ComSituacao(ESituacaoDividaAtiva situacaoValorID)
        {
            this.situacaoValorID = situacaoValorID;
            return this;
        }

        internal DividaAtivaBuilder ComUsuarioCadastroID(int usuarioCadastroID)
        {
            this.usuarioCadastroID = usuarioCadastroID;
            return this;
        }

        internal DividaAtivaBuilder ComDataCadastro(DateTime dataCadastro)
        {
            this.dataCadastro = dataCadastro;
            return this;
        }

        internal DividaAtivaBuilder ComDividaAtivaAI(DividaAtivaAI dividaAtivaAI)
        {
            this.dividaAtivaAI = dividaAtivaAI;
            return this;
        }

        internal DividaAtivaBuilder ComDividaAtivaTCRescindido(DividaAtivaTCRescindido termoRescindido)
        {
            dividaAtivaTcRescindido = termoRescindido;
            return this;
        }

        internal DividaAtivaBuilder AdicionarAnuidade(DividaAtivaAnuidade dividaAtivaAnuidade)
        {
            anuidades.Add(dividaAtivaAnuidade);
            return this;
        }

        internal DividaAtivaBuilder AdicionarPasso(DividaAtivaAtualizacaoPasso dividaAtivaAtualizacaoPasso)
        {
            passos.Add(dividaAtivaAtualizacaoPasso);
            return this;
        }

        internal DividaAtivaBuilder ComFase(EFaseDividaAtiva faseValorID)
        {
            this.faseValorID = faseValorID;
            return this;
        }

        internal DividaAtivaBuilder AdicionarCobranca(DividaAtivaCobranca dividaAtivaCobranca)
        {
            cobrancas.Add(dividaAtivaCobranca);
            return this;
        }

        internal DividaAtivaBuilder ComDescricao(string descricao)
        {
            this.descricao = descricao;
            return this;
        }

        internal DividaAtivaBuilder ComProcessoMotivoID(int processoMotivoID)
        {
            this.processoMotivoID = processoMotivoID;
            return this;
        }

        internal DividaAtivaBuilder ComProcessoMotivo(ProcessoMotivo processoMotivo)
        {
            processoMotivoID = processoMotivo.ProcessoMotivoID;
            this.processoMotivo = processoMotivo;
            return this;
        }

        internal DividaAtivaBuilder ComProcessoAutoInfracaoID(int processoAutoInfracaoID)
        {
            this.processoAutoInfracaoID = processoAutoInfracaoID;
            return this;
        }

        internal DividaAtivaBuilder ComProcessoAutoInfracao(ProcessoAutoInfracao processoAutoInfracao)
        {
            this.processoAutoInfracao = processoAutoInfracao;
            processoAutoInfracaoID = processoAutoInfracao.ProcessoAutoInfracaoID;
            return this;
        }

        internal DividaAtivaBuilder AdicionarHistorico(DividaAtivaHistorico historico)
        {
            historicos.Add(historico);
            return this;
        }

        internal DividaAtiva Criar()
        {
            return new DividaAtiva
            {
                DividaAtivaID = dividaAtivaID,
                ProcessoAdministrativoID = processoAdministrativoID,
                ProcessoAdministrativo = processoAdministrativo,
                TipoProcessoValorID = tipoProcessoValorID,
                DataRecebimento = dataRecebimento,
                DividaAtivaCobrancaValidaID = dividaAtivaCobrancaValidaID,
                DividaAtivaCobrancaValida = dividaAtivaCobrancaValida,
                UltimaDividaAtivaAtualizacaoPassoID = ultimaDividaAtivaAtualizacaoPassoID,
                UltimoPasso = ultimoPasso,
                SituacaoValorID = situacaoValorID,
                UsuarioCadastroID = usuarioCadastroID,
                DataCadastro = dataCadastro,
                DividaAtivaAI = dividaAtivaAI,
                Anuidades = anuidades,
                Passos = passos,
                FaseValorID = faseValorID,
                Cobrancas = cobrancas,
                Descricao = descricao,
                ProcessoMotivoID = processoMotivoID,
                ProcessoMotivo = processoMotivo,
                TermoConfissaoRescindido = dividaAtivaTcRescindido,
                ProcessoAutoInfracao = processoAutoInfracao,
                ProcessoAutoInfracaoID = processoAutoInfracaoID,
                Historicos = historicos
            };
        }
    }
}