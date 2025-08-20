namespace Domain.Logic.Entities.Diaria.Solicitacao
{
    using Administracao;
    using Architecture;
    using Autenticacao;
    using Cadastro;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Administracao;
    using ConstantTypes.Diaria;
    using DeslocamentoTerrestre;
    using Domain.Logic.ConstantTypes.Cadastro;
    using EspeciePagamento;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;
    public class DiariaSolicitacaoRoteiro : BaseEntity
    {
        public const int MenorNumeroRoteiro = 1;

        public int DiariaSolicitacaoRoteiroID { get; set; }
        public int DiariaSolicitacaoID { get; set; }
        public int Numero { get; set; }
        public DateTime? DataPrevisaoVoo { get; set; }
        public DateTime DataHoraInicio { get; set; }
        public int MunicipioOrigemID { get; set; }
        public DateTime DataHoraFim { get; set; }
        public int MunicipioDestinoID { get; set; }
        public bool ComDeslocamentoTerrestre { get; set; }
        public int? DiariaDeslocamentoTerrestreID { get; set; }
        public EMeioTransporte MeioTransporteValorID { get; set; }
        public string Justificativa { get; set; }
        public bool AuxilioTraslado { get; set; }
        public bool Retorno { get; set; }
        public bool Cancelado { get; set; }
        public ESituacaoDiariaSolicitacaoRoteiro SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public virtual DiariaSolicitacao Solicitacao { get; set; }
        public virtual Municipio MunicipioOrigem { get; set; }
        public virtual Municipio MunicipioDestino { get; set; }
        public virtual DiariaDeslocamentoTerrestre DeslocamentoTerrestre { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        public virtual ICollection<DiariaSolicitacaoRoteiroCalculo> Calculos { get; set; } = new List<DiariaSolicitacaoRoteiroCalculo>();

        public IEnumerable<DiariaSolicitacaoRoteiroCalculo> CalculosAtivos => Calculos.Where(c => c.SituacaoValorID == ESituacaoDiariaSolicitacaoRoteiroCalculo.ATIVO);

        public IEnumerable<DiariaSolicitacaoRoteiroCalculo> CalculosAtivosPorEspeciePagamento(EEspeciePagamento especiePagamento) => CalculosAtivos.Where(x => x.EspeciePagamento.EspecieValorID == especiePagamento);


        internal bool EhMeioDeTransporte(EMeioTransporte[] meiosDeTransporte)
        {
            return meiosDeTransporte.Contains(MeioTransporteValorID);
        }

        public override bool EstadoValido()
        {
            if (MunicipioOrigemID <= 0 || MunicipioOrigem == null)
                AdicionarQuebraDeRegra($"Obrigatório informar o local de origem do roteiro {Numero}!");

            if (MunicipioDestinoID <= 0 || MunicipioDestino == null)
                AdicionarQuebraDeRegra($"Obrigatório informar o local de destino do roteiro {Numero}!");
            else if (MunicipioOrigemID > 0 && MunicipioDestinoID == MunicipioOrigemID)
                AdicionarQuebraDeRegra($"O local de destino do roteiro {Numero} não pode ser o mesmo do de origem!");

            if (DataHoraInicio == MinValue)
                AdicionarQuebraDeRegra($"Obrigatório informar o início da permanência do roteiro {Numero}!");
            else if (DataHoraInicio < Now)
                AdicionarQuebraDeRegra($"O início da permanência do roteiro {Numero} não pode ser retroativo!");
            else if (Numero == MenorNumeroRoteiro && Solicitacao?.AgendaReuniao != null && DataHoraInicio > Solicitacao.AgendaReuniao.DataHoraInicio)
                AdicionarQuebraDeRegra($"O início da permanência {DataHoraInicio.DateTimeToStr()} do roteiro {Numero} não pode ser maior que o início {Solicitacao.AgendaReuniao.DataHoraInicio.DateTimeToStr()} da {Solicitacao.AgendaReuniao.ObterDescricao()}!");

            if (DataHoraFim == MinValue)
                AdicionarQuebraDeRegra($"Obrigatório informar o final da permanência do roteiro {Numero}!");
            else if (DataHoraFim < Now)
                AdicionarQuebraDeRegra($"O final da permanência do roteiro {Numero} não pode ser retroativo!");
            else if (DataHoraInicio != MinValue && DataHoraFim < DataHoraInicio)
                AdicionarQuebraDeRegra($"O final da permanência do roteiro {Numero} não pode ser menor que o início da permanência!");

            if (ComDeslocamentoTerrestre)
            {
                if (!DiariaDeslocamentoTerrestreID.HasValue || DeslocamentoTerrestre == null)
                    AdicionarQuebraDeRegra($"Não foi encontrado o deslocamento terrestre para o destino do roteiro {Numero}!");
                else
                {
                    DeslocamentoTerrestre.VerificaSeEstaComSituacao(ESituacaoDiariaDeslocamentoTerrestre.ATIVO);
                    if (!DeslocamentoTerrestre.EhValido)
                        AdicionarQuebraDeRegra($"O deslocamento terrestre do roteiro {Numero} não está {ESituacaoDiariaDeslocamentoTerrestre.ATIVO.Descricao()}!");
                }
            }

            if (MeioTransporteValorID <= 0)
                AdicionarQuebraDeRegra($"Obrigatório informar o meio de transporte do roteiro {Numero}!");
            else if (MeioTransporteValorID == EMeioTransporte.Aéreo)
            {
                if (!DataPrevisaoVoo.HasValue || DataPrevisaoVoo == MinValue)
                    AdicionarQuebraDeRegra($"Obrigatório informar a data de previsão para o voo do roteiro {Numero}!");
                else if (DataPrevisaoVoo < Now)
                    AdicionarQuebraDeRegra($"A data de previsão para o voo do roteiro {Numero} não pode ser retroativo!");
                // Regra ajustada: DataPrevisaoVoo pode ser menor ou igual ao início da permanência
                // Nova regra: Se for retorno, DataPrevisaoVoo deve ser igual ou posterior ao final da permanência
                if (Retorno && DataPrevisaoVoo < DataHoraFim)
                    AdicionarQuebraDeRegra($"A data de previsão para o voo de retorno do roteiro {Numero} deve ser igual ou posterior ao final da permanência!");
                // Nova regra: Se não for retorno, DataPrevisaoVoo deve ser igual ou anterior ao início da permanência
                if (!Retorno && DataPrevisaoVoo > DataHoraInicio)
                    AdicionarQuebraDeRegra($"A data de previsão para o voo de ida do roteiro {Numero} deve ser igual ou anterior ao início da permanência!");
            }

            if (Numero <= 0)
                AdicionarQuebraDeRegra($"Obrigatório informar o número do roteiro {this}!");

            if (SituacaoValorID <= 0)
                AdicionarQuebraDeRegra($"Obrigatório informar a situação do roteiro {Numero}!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra($"Obrigatório informar o usuário de cadastro do roteiro {Numero}!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra($"Obrigatório informar a data de cadastro do roteiro {Numero}!");

            if (Retorno)
            {
                if (Numero == MenorNumeroRoteiro)
                    AdicionarQuebraDeRegra($"O roteiro {Numero} não pode ser de retorno!");
                else if (Solicitacao != null && MunicipioDestinoID != Solicitacao.RoteirosValidos.OrderBy(r => r.Numero).First().MunicipioOrigemID && string.IsNullOrWhiteSpace(Justificativa))
                    AdicionarQuebraDeRegra("Obrigatório informar a justificativa quando o local de destino for diferente do de origem no roteiro de retorno!");
                // Regra: Data de retorno deve ser igual ou posterior à data final de permanência
                if (Solicitacao != null)
                {
                    var dataFinalPermanencia = Solicitacao.RoteirosValidos.OrderByDescending(r => r.Numero).FirstOrDefault()?.DataHoraFim;
                    if (dataFinalPermanencia != null && DataHoraFim < dataFinalPermanencia)
                        AdicionarQuebraDeRegra($"A data de retorno {DataHoraFim.DateTimeToStr()} deve ser igual ou posterior à data final de permanência {dataFinalPermanencia.Value.DateTimeToStr()}!");
                }
            }
            else
            {
                // Regra: Data de ida deve ser igual ou anterior à data de início do roteiro
                if (Solicitacao != null)
                {
                    var dataInicioRoteiro = Solicitacao.RoteirosValidos.OrderBy(r => r.Numero).FirstOrDefault()?.DataHoraInicio;
                    if (dataInicioRoteiro != null && DataHoraInicio > dataInicioRoteiro)
                        AdicionarQuebraDeRegra($"A data de ida {DataHoraInicio.DateTimeToStr()} deve ser igual ou anterior à data de início do roteiro {dataInicioRoteiro.Value.DateTimeToStr()}!");
                }
            }

            foreach (var calculo in CalculosAtivos)
            {
                calculo.Roteiro = this;
                calculo.EstadoValido();
                if (calculo.EhValido) continue;

                EhValido = false;
                AdicionarMensagens(calculo.ObterMensagens());
            }

            EstadoValidoNumeroDataHoraInicioComBaseNoRoteiroAnterior();
            return EhValido;
        }

        internal void ConfigurarCamposInsercao(int usuarioID)
        {
            DataCadastro = Now;
            UsuarioCadastroID = usuarioID;
            SituacaoValorID = ESituacaoDiariaSolicitacaoRoteiro.PENDENTE;
        }

        public void Cancelar(int usuarioID)
        {
            VerificaSePodeSerCancelado();
            if (!EhValido) return;

            AtualizarSituacao(ESituacaoDiariaSolicitacaoRoteiro.CANCELADO, usuarioID);
        }

        public void Ativar(int usuarioID)
        {
            if (SituacaoValorID != ESituacaoDiariaSolicitacaoRoteiro.PENDENTE)
            {
                AdicionarQuebraDeRegra($"Não é possível ativar o roteiro {Numero} porque o mesmo está com a situação {SituacaoValorID.Descricao().ToLower()}!");
                return;
            }

            AtualizarSituacao(ESituacaoDiariaSolicitacaoRoteiro.ATIVO, usuarioID);
        }

        public override string ToString()
        {
            return $"{DataHoraInicio} - {MunicipioOrigem?.Descricao} / {DataHoraFim} - {MunicipioDestino?.Descricao}";
        }

        public void GerarCalculoDiaria(int totalDiasEntrePeriodo, DiariaEspeciePagamento especiePagamentoDiaria, int usuarioID)
        {
            if (totalDiasEntrePeriodo <= 0) return;

            EstadoValidoTipoEspeciePagamento(especiePagamentoDiaria, EEspeciePagamento.Diária);
            if (!EhValido) return;

            var calculo = new DiariaSolicitacaoRoteiroCalculo(especiePagamentoDiaria, false, totalDiasEntrePeriodo, usuarioID);
            AdicionarCalculo(calculo);
        }

        public void GerarCalculoMeiaDiaria(DiariaEspeciePagamento especiePagamentoDiaria, int usuarioID)
        {
            EstadoValidoTipoEspeciePagamento(especiePagamentoDiaria, EEspeciePagamento.Diária);
            if (!EhValido) return;

            var calculo = new DiariaSolicitacaoRoteiroCalculo(especiePagamentoDiaria, true, new decimal(0.5), usuarioID);
            AdicionarCalculo(calculo);
        }

        public void GerarCalculoAuxilioTraslado(DiariaEspeciePagamento especiePagamentoAuxilioTraslado, int usuarioID)
        {
            EstadoValidoTipoEspeciePagamento(especiePagamentoAuxilioTraslado, EEspeciePagamento.Auxílio_Traslado);
            if (!EhValido) return;

            var calculo = new DiariaSolicitacaoRoteiroCalculo(especiePagamentoAuxilioTraslado, false, 1, usuarioID);
            AdicionarCalculo(calculo);
        }

        public void GerarCalculoIndenizacaoQuilometroRodado(DiariaEspeciePagamento especiePagamentoIndenizacaoQuilometroRodado, List<ConfiguracaoModulo> configuracoes, int usuarioID)
        {
            EstadoValidoTipoEspeciePagamento(especiePagamentoIndenizacaoQuilometroRodado, EEspeciePagamento.Indenização_por_quilometro_rodado);
            if (!EhValido) return;

            const ETipoConfiguracaoModulo tipo = ETipoConfiguracaoModulo.Distância_mínima_de_deslocamento_terrestre;
            var configuracaoLimiteQuilometragemDeslocamentoTerrestre = configuracoes.LastOrDefault(c => c.TipoValorID == tipo);
            if (configuracaoLimiteQuilometragemDeslocamentoTerrestre == null)
            {
                AdicionarQuebraDeRegra($"Configuração {tipo.Descricao().ToLower()} não cadastrada para o roteiro {Numero}!");
                return;
            }

            if (DeslocamentoTerrestre.Quilometro < configuracaoLimiteQuilometragemDeslocamentoTerrestre.Inteiro) return;

            var calculo = new DiariaSolicitacaoRoteiroCalculo(especiePagamentoIndenizacaoQuilometroRodado, false, DeslocamentoTerrestre.Quilometro, usuarioID);
            AdicionarCalculo(calculo);
        }

        public void EstadoValidoCalculo(int totalDiasEntrePeriodo)
        {
            if (totalDiasEntrePeriodo > 0 && !CalculosAtivos.Any(c => c.EspeciePagamento.EspecieValorID == EEspeciePagamento.Diária && !c.MeiaDiaria))
                AdicionarQuebraDeRegra($"O roteiro {Numero}, deve possuir cálculo ativo de diária inteira!");

            if (totalDiasEntrePeriodo != (CalculosAtivos.FirstOrDefault(c => c.EspeciePagamento.EspecieValorID == EEspeciePagamento.Diária && !c.MeiaDiaria)?.Quantidade ?? 0))
                AdicionarQuebraDeRegra($"O roteiro {Numero}, deve possuir {totalDiasEntrePeriodo} cálculo{(totalDiasEntrePeriodo > 1 ? "s" : string.Empty)} ativo de diária inteira!");

            if (Retorno && !CalculosAtivos.Any(c => c.EspeciePagamento.EspecieValorID == EEspeciePagamento.Diária && c.MeiaDiaria))
                AdicionarQuebraDeRegra($"O roteiro {Numero}, deve possuir cálculo ativo de meia diária!");

            if (AuxilioTraslado && CalculosAtivos.All(c => c.EspeciePagamento.EspecieValorID != EEspeciePagamento.Auxílio_Traslado))
                AdicionarQuebraDeRegra($"O roteiro {Numero}, deve possuir cálculo ativo de {EEspeciePagamento.Auxílio_Traslado.Descricao().ToLower()}!");
        }

        public void EstadoValidoCalculoDeslocamentoTerrestre(int? limiteKMDeslocamentoTerrestre)
        {
            if (!ComDeslocamentoTerrestre) return;

            if (!limiteKMDeslocamentoTerrestre.HasValue)
            {
                AdicionarQuebraDeRegra($"Obrigatório informar a {ETipoConfiguracaoModulo.Distância_mínima_de_deslocamento_terrestre.Descricao().ToLower()} do roteiro {Numero}!");
                return;
            }

            if (DeslocamentoTerrestre.Quilometro > limiteKMDeslocamentoTerrestre && CalculosAtivos.All(c => c.EspeciePagamento.EspecieValorID != EEspeciePagamento.Indenização_por_quilometro_rodado))
                AdicionarQuebraDeRegra($"O roteiro {Numero}, deve possuir cálculo ativo de {EEspeciePagamento.Indenização_por_quilometro_rodado.Descricao().ToLower()}!");
        }

        public int ObterTotalDiasEntrePeriodo(DiariaSolicitacaoRoteiro proximoRoteiro)
        {
            return proximoRoteiro == null ? (DataHoraFim.Date - DataHoraInicio.Date).Days : (proximoRoteiro.DataHoraInicio.Date - DataHoraInicio.Date).Days;
        }


        internal EUF ObterUFParaCalcularValorDoRoteiro()
        {
            if (MunicipioDestino.UF != EUF.MS)
                return MunicipioDestino.UF;

            if (MunicipioDestino.UF == EUF.MS && MunicipioOrigem.UF != EUF.MS)
                return MunicipioOrigem.UF;

            return MunicipioDestino.UF;
        }



        internal DiariaSolicitacaoRoteiro Clone()
        {
            return new DiariaSolicitacaoRoteiro
            {
                Numero = Numero,
                DataPrevisaoVoo = DataPrevisaoVoo,
                DataHoraInicio = DataHoraInicio,
                MunicipioOrigemID = MunicipioOrigemID,
                DataHoraFim = DataHoraFim,
                MunicipioDestinoID = MunicipioDestinoID,
                ComDeslocamentoTerrestre = ComDeslocamentoTerrestre,
                DiariaDeslocamentoTerrestreID = DiariaDeslocamentoTerrestreID,
                MeioTransporteValorID = MeioTransporteValorID,
                Justificativa = Justificativa,
                AuxilioTraslado = AuxilioTraslado,
                Retorno = Retorno
            };
        }

        public void MarcarParaSerCancelado(int usuarioID)
        {
            VerificaSePodeSerCancelado();
            if (!EhValido) return;

            Cancelado = true;
            AtribuirDataAtualizacaoUsuarioAtualizacao(usuarioID);
        }

        public void CopiarDadosDaTelaDeEdicao(DiariaSolicitacaoRoteiro roteiroTela, int usuarioID)
        {
            DataPrevisaoVoo = roteiroTela.DataPrevisaoVoo;
            DataHoraInicio = roteiroTela.DataHoraInicio;
            MunicipioOrigemID = roteiroTela.MunicipioOrigemID;
            MunicipioOrigem = roteiroTela.MunicipioOrigem;
            DataHoraFim = roteiroTela.DataHoraFim;
            MunicipioDestinoID = roteiroTela.MunicipioDestinoID;
            MunicipioDestino = roteiroTela.MunicipioDestino;
            ComDeslocamentoTerrestre = roteiroTela.ComDeslocamentoTerrestre;
            DiariaDeslocamentoTerrestreID = roteiroTela.DiariaDeslocamentoTerrestreID;
            DeslocamentoTerrestre = roteiroTela.DeslocamentoTerrestre;
            MeioTransporteValorID = roteiroTela.MeioTransporteValorID;
            Justificativa = roteiroTela.Justificativa;
            AuxilioTraslado = roteiroTela.AuxilioTraslado;
            Retorno = roteiroTela.Retorno;

            AtualizarSituacao(ESituacaoDiariaSolicitacaoRoteiro.PENDENTE, usuarioID);
        }

        private void AtualizarSituacao(ESituacaoDiariaSolicitacaoRoteiro situacao, int usuarioID)
        {
            SituacaoValorID = situacao;
            AtribuirDataAtualizacaoUsuarioAtualizacao(usuarioID);
        }
        private void AtribuirDataAtualizacaoUsuarioAtualizacao(int usuarioID)
        {
            DataAtualizacao = Now;
            UsuarioAtualizacaoID = usuarioID;
        }
        private void VerificaSePodeSerCancelado()
        {
            if (SituacaoValorID != ESituacaoDiariaSolicitacaoRoteiro.CANCELADO) return;

            AdicionarQuebraDeRegra($"Não é possível cancelar o roteiro {Numero} porque o mesmo está com a situação {SituacaoValorID.Descricao().ToLower()}!");
        }
        private void EstadoValidoTipoEspeciePagamento(DiariaEspeciePagamento especiePagamento, EEspeciePagamento especiePagamentoValorID)
        {
            if (especiePagamento == null)
            {
                AdicionarQuebraDeRegra($"Não existe espécie de pagamento ativa de {especiePagamentoValorID.Descricao().ToLower()} para o cálculo da diária do roteiro {Numero}");
                return;
            }

            if (especiePagamentoValorID == EEspeciePagamento.Indenização_por_quilometro_rodado)
                especiePagamento.VerificaSePodeSerUtilizadaParaCalculoDeIndenizacaoPorQuilometroOuValorLimitePassagemAerea(Numero);

            if (especiePagamento.EhValido) return;

            EhValido = false;
            AdicionarMensagens(especiePagamento.ObterMensagens());
        }
        private void AdicionarCalculo(DiariaSolicitacaoRoteiroCalculo calculo)
        {
            calculo.EstadoValido();
            if (calculo.EhValido)
            {
                Calculos.Add(calculo);
                return;
            }

            EhValido = false;
            AdicionarMensagens(calculo.ObterMensagens());
        }
        private void EstadoValidoNumeroDataHoraInicioComBaseNoRoteiroAnterior()
        {
            if (Numero <= MenorNumeroRoteiro) return;

            var roteiroAnterior = Solicitacao.RoteirosValidos.LastOrDefault(r => r.Numero < Numero);
            if (roteiroAnterior == null) return;

            const int diferencaIntervaloNumeroRoteiro = 1;

            if (Numero - roteiroAnterior.Numero != diferencaIntervaloNumeroRoteiro)
                AdicionarQuebraDeRegra($"O número do roteiro {Numero}, deve ser {roteiroAnterior.Numero + diferencaIntervaloNumeroRoteiro}!");

            if (roteiroAnterior.DataHoraFim > DataHoraInicio)
                AdicionarQuebraDeRegra($"O início da permanência {DataHoraInicio.DateTimeToStr()} do roteiro {Numero}, deve ser maior que o final da permanência {roteiroAnterior.DataHoraFim.DateTimeToStr()} do roteiro {roteiroAnterior.Numero}!");
        }
    }
}