namespace Domain.Logic.Entities.Processo.AutoInfracao.Confissao
{
    using Administrativo.Documento;
    using Architecture;
    using Autenticacao;
    using Cadastro.Arquivo;
    using ConstantTypes;
    using ConstantTypes.Processo.AutoInfracao;
    using Financeiro;
    using Julgamento;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    public class ProcessoAIConfissaoDivida : BaseEntity
    {
        public ProcessoAIConfissaoDivida()
        {
            Parcelas = new List<ProcessoAIConfissaoDividaParcela>();
        }

        public ProcessoAIConfissaoDivida(Titulo titulo, int usuarioID)
        {
            Parcelas = new List<ProcessoAIConfissaoDividaParcela>();

            QuantidadeParcela = titulo.TotalParcelas;
            Valor = titulo.Valor;
            DataGeracao = Now;
            SituacaoValorID = ESituacaoProcessoAIConfissaoDivida.ATIVO;
            DataCadastro = Now;
            UsuarioCadastroID = usuarioID;

            ConfigurarParcelaPorTitulo(titulo, usuarioID);
        }

        public int ProcessoAIConfissaoDividaID { get; set; }
        public int ProcessoAutoInfracaoID { get; set; }
        public int ProcessoAIJulgamentoID { get; set; }
        public int? ProcessoAdmDocumentoID { get; set; }
        public int QuantidadeParcela { get; set; }
        public int TotalParcelaPaga { get; set; }
        public decimal Valor { get; set; }
        public DateTime DataGeracao { get; set; }
        public ESituacaoProcessoAIConfissaoDivida SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public virtual ProcessoAutoInfracao ProcessoAutoInfracao { get; set; }
        public virtual ProcessoAIJulgamento ProcessoAIJulgamento { get; set; }
        public virtual ProcessoAdmDocumento ProcessoAdmDocumento { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        public virtual ICollection<ProcessoAIConfissaoDividaParcela> Parcelas { get; set; }

        public IEnumerable<ProcessoAIConfissaoDividaParcela> ParcelasAtivas => Parcelas.Where(x => x.SituacaoValorID == ESituacaoProcessoAIConfissaoDivida.ATIVO);
        public Anexo Anexo { get; set; }

        public int ObterTotalDeParcelasPagas()
        {
            return ParcelasAtivas.Count(x => x.ParcelaEstaPaga);
        }

        public bool ConfissaoEstaPaga()
        {
            return ParcelasAtivas.All(p => p.ParcelaEstaPaga);
        }

        public bool PossuiBoletoSubstituido()
        {
            return Parcelas.Any(x => x.BoletoEstaSubstituido());
        }
        public bool PossuiBoletoGeraradoQueNaoFoiVinculado()
        {
            return Parcelas.Any(x => x.BoletoEstaGeradoENaoVinculado());
        }

        public void ConfigurarNaParcelaDataUsuarioSituacaoCadastro(int usuarioID)
        {
            foreach (var parcela in Parcelas)
                parcela.ConfigurarDataUsuarioSituacaoCadastro(usuarioID);
        }

        public void Cancelar(int usuarioID)
        {
            if (SituacaoValorID != ESituacaoProcessoAIConfissaoDivida.ATIVO) return;

            SituacaoValorID = ESituacaoProcessoAIConfissaoDivida.CANCELADO;
            DataAtualizacao = Now;
            UsuarioAtualizacaoID = usuarioID;

            foreach (var parcela in ParcelasAtivas)
            {
                parcela.Cancelar(usuarioID);
            }
        }
        private void ConfigurarParcelaPorTitulo(Titulo titulo, int usuarioID)
        {
            for (int i = 1; i <= titulo.TotalParcelas; i++)
            {
                var guias = titulo.ObterGuiasAtivasPorParcela(i).ToList();
                if (guias.Any())
                    Parcelas.Add(new ProcessoAIConfissaoDividaParcela(guias.ToList(), usuarioID));
            }
        }

        public bool ValidarParcelasComNossoNumero()
        {
            return ValidarParcelas(true);
        }

        public bool ValidarParcelasSemNossoNumero()
        {
            return ValidarParcelas(false);
        }

        public void VerificaSeProcessoAdmDocumentoIDFoiInformado()
        {
            if (ProcessoAdmDocumentoID > 0) return;

            AdicionarQuebraDeRegra("O Documento de Confissão de Dívida não foi informado!");
        }
        public override bool EstadoValido()
        {
            if (QuantidadeParcela <= 0)
            {
                AdicionarQuebraDeRegra("Informe o Total de Parcelas!");
                return false;
            }

            if (QuantidadeParcela > (int)ELimiteParcelaConfissaoDivida.Máximo)
            {
                AdicionarQuebraDeRegra($"O Total de Parcelas não pode ser superior a {(int)ELimiteParcelaConfissaoDivida.Máximo}!");
                return false;
            }

            if (Valor == 0)
            {
                AdicionarQuebraDeRegra("O Valor não foi informado!");
                return false;
            }

            if (DataGeracao == MinValue)
            {
                AdicionarQuebraDeRegra("Informe a Data de Geração do termo da confissão da dívida!");
                return false;
            }

            if (DataGeracao.Date > Today)
            {
                AdicionarQuebraDeRegra("A Data da Geração da dívida não pode ser superior a data atual!");
                return false;
            }

            if (DataCadastro == MinValue)
            {
                AdicionarQuebraDeRegra("Data de cadastro não informada!");
                return false;
            }

            if (SituacaoValorID == 0)
            {
                AdicionarQuebraDeRegra("Informe a situação!");
                return false;
            }

            if (UsuarioCadastroID == 0)
            {
                AdicionarQuebraDeRegra("Informe o usuário de cadastro!");
                return false;
            }

            if (!Parcelas.Any())
            {
                AdicionarQuebraDeRegra("Informe o ao menos uma parcela!");
                return false;
            }

            if (Parcelas.Count != QuantidadeParcela)
            {
                AdicionarQuebraDeRegra($"A quantidade de parcelas informadas {ParcelasAtivas.Count()} é diferente do número de parcelas {QuantidadeParcela} requeridas!");
                return false;
            }

            if (ProcessoAIJulgamentoID == 0)
            {
                AdicionarQuebraDeRegra("Julgamento não informado!");
                return false;
            }

            return true;
        }

        public void VerificaSePodeSerCancelado()
        {
            ProcessoAutoInfracao.ProcessoAdministrativo.VerificaSeEstaComSituacao(ESituacaoProcessoAdministrativo.ATIVO);
            if (!ProcessoAutoInfracao.ProcessoAdministrativo.EhValido)
            {
                EhValido = false;
                AdicionarMensagens(ProcessoAutoInfracao.ProcessoAdministrativo.ObterMensagens());
                return;
            }

            if (ParcelasAtivas.Any(p => p.ParcelaEstaPaga))
                AdicionarQuebraDeRegra("O Termo de Confissão de Dívida não pode ser cancelado pois existe pagamento de uma ou mais parcelas!");
        }
        
        private bool ValidarParcelas(bool validarNossoNumero)
        {
            if (!Parcelas.Any())
            {
                AdicionarQuebraDeRegra("Parcelas não informadas!");
                return EhValido;
            }

            foreach (var parcela in Parcelas)
            {
                if (parcela.ConfissaoDivida == null)
                    parcela.ConfissaoDivida = this;

                if (!parcela.EstadoValido())
                {
                    EhValido = false;
                    AdicionarMensagens(parcela.ObterMensagens());
                }

                if (!validarNossoNumero) continue;

                parcela.ValidarNossoNumero();

                if (!parcela.EhValido)
                {
                    EhValido = false;
                    AdicionarMensagens(parcela.ObterMensagens());
                }
            }

            return EhValido;
        }

        public void AtualizarBoletoSubstiuido(int usuarioID)
        {
            foreach (var parcela in Parcelas.Where(x=>x.BoletoEstaSubstituido()))
            {
                parcela.AtualizarBoletoSubstiuido(usuarioID);
            }
        }

        public void AtualizarParcelasSemBoletoVinculadoQueJaForamGerados(int usuarioID)
        {
            foreach (var parcela in Parcelas.Where(x => x.BoletoEstaGeradoENaoVinculado()))
            {
                parcela.AtualizarBoletoGeradoNaoVinculado(usuarioID);
            }
        }
    }
}