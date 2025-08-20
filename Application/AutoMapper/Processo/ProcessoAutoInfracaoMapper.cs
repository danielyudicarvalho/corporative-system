namespace Application.AutoMapper.Processo
{
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Processo;
    using Domain.Logic.ConstantTypes.Processo.AutoInfracao;
    using Domain.Logic.Entities.Fiscalizacao.Auto;
    using Domain.Logic.Entities.Fiscalizacao.DefesaRecurso;
    using Domain.Logic.Entities.Poco.Processo.AutoInfracao;
    using Domain.Logic.Entities.Postagem;
    using Domain.Logic.Entities.Processo.Administrativo.Documento;
    using Domain.Logic.Entities.Processo.AutoInfracao;
    using Domain.Logic.Entities.Processo.AutoInfracao.Confissao;
    using Domain.Logic.Entities.Processo.AutoInfracao.Distribuicao;
    using Domain.Logic.Entities.Processo.AutoInfracao.Julgamento;
    using global::AutoMapper;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using ViewModel.DividaAtiva.Administrativa;
    using ViewModel.Processo.Administrativo;
    using ViewModel.Processo.Administrativo.Documento;
    using ViewModel.Processo.AutoInfracao;
    using ViewModel.Processo.AutoInfracao.ApresentarRecurso;
    using ViewModel.Processo.AutoInfracao.Confissao;
    using ViewModel.Processo.AutoInfracao.Distribuir;
    using ViewModel.Processo.AutoInfracao.Distribuir.Lote;
    using ViewModel.Processo.AutoInfracao.Distribuir.Lote.Visualizar;
    using ViewModel.Processo.AutoInfracao.Julgamento;
    using ViewModel.Processo.AutoInfracao.Julgamento.Decicao;
    using ViewModel.Processo.AutoInfracao.Manutencao;
    using ViewModel.Processo.AutoInfracao.Manutencao.Julgado;
    using ViewModel.Processo.AutoInfracao.Novo;
    using ViewModel.Processo.AutoInfracao.Visualizar;
    using static System.DateTime;

    public class ProcessoAutoInfracaoMapper : Profile
    {
        public ProcessoAutoInfracaoMapper()
        {
            CreateMap<NovoProcessoAutoInfracaoViewModel, ProcessoAutoInfracao>();
            CreateMap<ProcessoAutoInfracaoViewModel, ProcessoAutoInfracao>();
            CreateMap<ProcessoAutoInfracao, ProcessoAutoInfracaoViewModel>()
                .ForMember(x => x.PessoaAutuadaID, y => y.MapFrom(z => z.ObterAutuado().PessoaID))
                .ForMember(x => x.CpfCnpjAutuado, y => y.MapFrom(z => z.ObterAutuado().CpfCnpj))
                .ForMember(x => x.NomeAutuado, y => y.MapFrom(z => z.ObterAutuado().Nome))
                .ForMember(x => x.EmailAutuado, y => y.MapFrom(z => z.ObterAutuado().Email));
            CreateMap<ProcessoAutoInfracao, ConfissaoDividaProcessoAIViewModel>()
                .ForMember(x => x.PessoaAutuadaID, y => y.MapFrom(z => z.ObterAutuado().PessoaID))
                .ForMember(x => x.CpfCnpjAutuado, y => y.MapFrom(z => z.ObterAutuado().CpfCnpj))
                .ForMember(x => x.NomeAutuado, y => y.MapFrom(z => z.ObterAutuado().Nome))
                .ForMember(x => x.NumeroProtocoloFormatado, y => y.MapFrom(z => z.ProcessoAdministrativo.NumeroProtocoloFormatado));
            CreateMap<ProcessoAIInstanciaJulgadoraViewModel, ProcessoAIInstanciaJulgadora>();
            CreateMap<ProcessoAIInstanciaJulgadora, ProcessoAIInstanciaJulgadoraViewModel>()
                .ForMember(x => x.DescricaoProximaInstanciaJulgadora, y => y.MapFrom(z => z.ProcessoAIProximaInstanciaJulgadora != null ? $"{z.ProcessoAIProximaInstanciaJulgadora.SiglaComDescricao}" : string.Empty))
                .ForMember(x => x.TipoInstanciaJulgadoraProximaInstanciaValorID, y => y.MapFrom(z => z.ProcessoAIProximaInstanciaJulgadora != null ? z.ProcessoAIProximaInstanciaJulgadora.TipoInstanciaJulgadoraValorID : 0));
            CreateMap<InformarJulgamentoProcessoAIViewModel, ProcessoAIJulgamento>();
            CreateMap<InformarJulgamentoProcessoAIViewModel, ControlePostagem>()
                .ForMember(x => x.NumeroAR, y => y.MapFrom(z => z.NumeroAR.RemoveMascara().RemoveEspacoVazio()))
                .ForMember(x => x.DataRecebimento, y => y.MapFrom(z => z.DataRecebimentoAR))
                .ForMember(x => x.DataPostagem, y => y.MapFrom(z => z.DataEnvioAR));
            CreateMap<ProcessoAIJulgamento, InformarJulgamentoProcessoAIViewModel>();
            CreateMap<ProcessoAIJulgamentoViewModel, ProcessoAIJulgamento>();
            CreateMap<ProcessoAIJulgamento, ProcessoAIJulgamentoViewModel>();
            CreateMap<ProcessoAutoInfracao, ResultadoConsultaProcessoAutoInfracaoViewModel>()
                .ForMember(x => x.NumeroProtocoloFormatado, y =>
                {
                    y.PreCondition(z => z.ProcessoAdministrativo != null);
                    y.MapFrom(z => z.ProcessoAdministrativo.NumeroProtocoloFormatado);
                })
                .ForMember(x => x.SituacaoProcessoAdmValorID, y =>
                {
                    y.PreCondition(z => z.ProcessoAdministrativo != null);
                    y.MapFrom(z => z.ProcessoAdministrativo.SituacaoValorID);
                })
                .ForMember(x => x.MotivoProcessoAdm, y =>
                {
                    y.PreCondition(z => z.ProcessoAdministrativo != null);
                    y.MapFrom(z => z.ProcessoAdministrativo.ProcessoMotivo);
                })
                .ForMember(x => x.NovaAcao, vm => vm.MapFrom(u => u.NovaAcao()))
                .ForMember(x => x.IrregularidadeFiscalizadaNome, vm => vm.MapFrom(u => u.IrregularidadeFiscalizada != null ? u.IrregularidadeFiscalizada.Nome : string.Empty))
                .ForMember(x => x.SituacaoPostagemValorID, vm => vm.MapFrom(u => u.ProcessoAIJulgamentoValido != null && u.ProcessoAIJulgamentoValido.Postagem != null ? u.ProcessoAIJulgamentoValido.Postagem.SituacaoPostagemValorID : (ESituacaoPostagem?)null))
                .ForMember(p => p.Interessados, o =>
                {
                    o.PreCondition(x => x.ProcessoAdministrativo.Interessados.Any());
                    o.MapFrom(x => Mapper.Map<List<ProcessoAdmInteressadoViewModel>>(x.ProcessoAdministrativo.InteressadosAtivos));
                })
                .ForMember(p => p.SiglaArea, o =>
                {
                    o.PreCondition(x => x.ProcessoAIJulgamentoValido != null);
                    o.MapFrom(x => x.ProcessoAIJulgamentoValido.ProcessoAIInstanciaJulgadora.SiglaArea);
                })
                .ForMember(p => p.NivelInstanciaDescricao, o =>
                {
                    o.PreCondition(x => x.ProcessoAIJulgamentoValido != null);
                    o.MapFrom(x => x.ProcessoAIJulgamentoValido.NivelInstanciaValorID.Descricao());
                })
                .ForMember(p => p.NumeroAutoInfracao, o =>
                {
                    o.PreCondition(x => x.AutoInfracaoID.HasValue);
                    o.MapFrom(x => x.AutoInfracao.Numero.ToString());
                })
                .ForMember(p => p.FichaVisitaID, o =>
                {
                    o.PreCondition(x => x.AutoInfracaoID.HasValue);
                    o.MapFrom(x => x.AutoInfracao.IrregularidadeAtividadeResponsavelFichaVisita.AtividadeResponsavelFichaVisita.ResponsavelFichaVisita.FichaVisitaID);
                })
                .ForMember(p => p.JulgamentosAtivos, o =>
                {
                    o.PreCondition(x => x.JulgamentosComSituacao(ESituacaoProcessoAIJulgamento.ATIVO).Any());
                    o.MapFrom(x => x.JulgamentosComSituacao(ESituacaoProcessoAIJulgamento.ATIVO));
                })
                .ForMember(p => p.AnalistaRelatorDiligenciaImpedimento, o =>
                {
                    o.PreCondition(x => x.AnalistaRelatorDiligenciaImpedimento != null);
                    o.MapFrom(x => x.AnalistaRelatorDiligenciaImpedimento.Nome);
                });
            CreateMap<ProcessoAutoInfracao, ResultadoConsultaProcessoAutoInfracaoAguardandoGeracaoDividaAtivaViewModel>()
                .ForMember(x => x.NumeroProtocoloFormatado, y =>
                {
                    y.PreCondition(z => z.ProcessoAdministrativo != null);
                    y.MapFrom(z => z.ProcessoAdministrativo.NumeroProtocoloFormatado);
                })
                .ForMember(p => p.Interessados, o =>
                {
                    o.PreCondition(x => x.ProcessoAdministrativo != null);
                    o.MapFrom(x => x.ProcessoAdministrativo.InteressadosAtivos);
                });
            CreateMap<ProcessoAutoInfracao, ResultadoConsultaProcessoAutoInfracaoJulgadoViewModel>()
                .ForMember(x => x.InfracaoPenalidade, vm => vm.MapFrom(u => u.IrregularidadeFiscalizada != null ? u.IrregularidadeFiscalizada.InfracaoPenalidade : string.Empty))
                .ForMember(x => x.IrregularidadeFiscalizadaNome, vm => vm.MapFrom(u => u.IrregularidadeFiscalizada != null ? u.IrregularidadeFiscalizada.Nome : string.Empty))
                .ForMember(x => x.NumeroProtocoloFormatado, vm => vm.MapFrom(u => u.ProcessoAdministrativo != null ? u.ProcessoAdministrativo.NumeroProtocoloFormatado : string.Empty))
                .ForMember(p => p.Interessados, o =>
                {
                    o.PreCondition(x => x.ProcessoAdministrativo.Interessados.Any());
                    o.MapFrom(x => Mapper.Map<List<ProcessoAdmInteressadoViewModel>>(x.ProcessoAdministrativo.InteressadosAtivos));
                })
                .ForMember(p => p.Julgamentos, o =>
                {
                    o.PreCondition(x => x.Julgamentos.Any(j => j.DataDecisaoInstancia.HasValue && j.SituacaoValorID == ESituacaoProcessoAIJulgamento.ATIVO));
                    o.MapFrom(x => x.Julgamentos.Where(j => j.DataDecisaoInstancia.HasValue && j.SituacaoValorID == ESituacaoProcessoAIJulgamento.ATIVO));
                });
            CreateMap<ProcessoAIJulgamento, ResultadoConsultaProcessoAutoInfracaoJulgadoJulgamentoViewModel>()
                .ForMember(p => p.SiglaArea, o =>
                {
                    o.PreCondition(x => x.ProcessoAIInstanciaJulgadora != null);
                    o.MapFrom(x => x.ProcessoAIInstanciaJulgadora.SiglaArea);
                })
                .ForMember(p => p.NivelInstanciaDescricao, o => o.MapFrom(x => x.NivelInstanciaValorID.Descricao()))
                .ForMember(p => p.Motivo, o =>
                {
                    o.PreCondition(x => x.ProcessoMotivo != null);
                    o.MapFrom(x => x.ProcessoMotivo);
                })
                .ForMember(p => p.DataDecisao, o => o.MapFrom(x => x.DataDecisaoInstancia));
            CreateMap<ProcessoAIHistoricoViewModel, ProcessoAIHistorico>();
            CreateMap<ProcessoAIHistorico, ProcessoAIHistoricoViewModel>()
                .ForMember(p => p.Relator, o =>
                {
                    o.PreCondition(x => x.Relator != null);
                    o.MapFrom(x => x.Relator.Nome);
                });
            CreateMap<ProcessoAutoInfracao, VisualizarProcessoAutoInfracaoViewModel>()
                .ForMember(x => x.CpfCnpjAutuado, y => y.MapFrom(z => z.ObterAutuado().CpfCnpj))
                .ForMember(x => x.NomeAutuado, y => y.MapFrom(z => z.ObterAutuado().Nome))
                .ForMember(x => x.EmailAutuado, y => y.MapFrom(z => z.ObterAutuado().Email))
                .ForMember(x => x.AutuadoEhEmpresaOuProfissionalDoSistema, y => y.MapFrom(z => z.ObterAutuado().EhEmpresaSistema || z.ObterAutuado().EhProfissionalSistema))
                .ForMember(x => x.SituacaoPostagemValorID, vm => vm.MapFrom(u => u.ProcessoAIJulgamentoValido != null && u.ProcessoAIJulgamentoValido.Postagem != null ? u.ProcessoAIJulgamentoValido.Postagem.SituacaoPostagemValorID : (ESituacaoPostagem?)null))
                .ForMember(x => x.Documentos, y =>
                {
                    y.Condition(z => z.ProcessoAdministrativo.DocumentosComSituacao(ESituacaoProcessoAdmDocumento.ATIVO).Any(x => x.AssinaturasAtivas.Any()));
                    y.MapFrom(z => Mapper.Map<IEnumerable<ProcessoAdmDocumentoViewModel>>(z.ProcessoAdministrativo.DocumentosComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)));
                })
                .ForMember(x => x.ProcessosAutuado, y =>
                {
                    y.Condition(z => z.EhValido && z.ObterAutuado() != null && z.ObterAutuado().Pessoa != null && z.ObterAutuado().Pessoa.ProcessosAutoInfracao.Any(pai => pai.ProcessoAutoInfracaoID != z.ProcessoAutoInfracaoID));
                    y.MapFrom(z => Mapper.Map<List<VisualizarProcessoAutoInfracaoAutuadoViewModel>>(z.ObterAutuado().Pessoa.ProcessosAutoInfracao.Where(pai => pai.ProcessoAutoInfracaoID != z.ProcessoAutoInfracaoID)));
                })
                .ForMember(x => x.AnalistaRelatorDiligenciaImpedimento, y =>
                {
                    y.PreCondition(z => z.AnalistaRelatorDiligenciaImpedimento != null);
                    y.MapFrom(z => z.AnalistaRelatorDiligenciaImpedimento.Nome);
                })
                .ForMember(x => x.PodeAtualizarSituacao, y => y.MapFrom(z => z.PodeAtualizarSituacao()))
                .ForMember(x => x.PodeImprimirOuGerarBoleto, y => y.MapFrom(z => z.PodeImprimirOuGerarBoleto()))
                .ForMember(x => x.PodeInformarJulgamento, y => y.MapFrom(z => z.PodeInformarJulgamento()))
                .ForMember(x => x.PodeTransferirJulgamento, y => y.MapFrom(z => z.PodeTransferirJulgamento()))
                .ForMember(x => x.PodeDistribuir, y => y.MapFrom(z => z.PodeDistribuir()))
                .ForMember(x => x.PodeDistribuirAnalistaTecnico, y => y.MapFrom(z => z.PodeDistribuirAnalistaTecnico()))
                .ForMember(x => x.PodeAlterarTipoProcesso, y => y.MapFrom(z => z.PodeAlterarTipoProcesso()))
                .ForMember(x => x.PodeAlterarModalidade, y => y.MapFrom(z => z.PodeAlterarModalidade()))
                .ForMember(x => x.PodeInformarDecisaoInstancia, y => y.MapFrom(z => z.PodeInformarDecisaoInstancia()))
                .ForMember(x => x.PodeInformarConfissaoDivida, y => y.MapFrom(z => z.PodeInformarConfissaoDivida()))
                .ForMember(x => x.PodeSolicitarAssinaturaConfissao, y => y.MapFrom(z => z.PodeSolicitarAssinaturaConfissao()))
                .ForMember(x => x.PodeApresentarRecurso, y => y.MapFrom(z => z.PodeApresentarRecurso()))
                .ForMember(x => x.PossuiRecursoAtivoParaUltimoJulgamento, y => y.MapFrom(z => z.PossuiRecursoAtivoParaUltimoJulgamento()))
                .ForMember(x => x.PodeEnviarParaJulgamento, y => y.MapFrom(z => z.PodeEnviarParaJulgamento()))
                .ForMember(x => x.PodeRelatar, y => y.MapFrom(z => z.PodeRelatar()))
                .ForMember(x => x.PodeGerarOficio, y => y.MapFrom(z => z.PodeGerarOficio()))
                .ForMember(x => x.PodeGerarTituloFinanceiro, y => y.MapFrom(z => z.PodeGerarTituloFinanceiro()))
                .ForMember(x => x.PodeImprimirBoletoGerado, y => y.MapFrom(z => z.PodeImprimirBoletoGerado()))
                .ForMember(x => x.PodeGerarSegundaViaBoleto, y => y.MapFrom(z => z.PodeGerarSegundaViaBoleto()))
                .ForMember(x => x.PodeCancelarConfissaoDeDivida, y => y.MapFrom(z => z.PodeCancelarConfissaoDeDivida()))
                .ForMember(x => x.PodeBloquearEmissaoDeCertidao, y => y.MapFrom(z => z.PodeBloquearEmissaoDeCertidao()))
                .ForMember(x => x.PodeDesbloquearEmissaoDeCertidao, y => y.MapFrom(z => z.PodeDesbloquearEmissaoDeCertidao()))
                .ForMember(x => x.PodeAlterarSituacaoRelato, y => y.MapFrom(z => z.PodeAlterarSituacaoRelato()))
                .ForMember(x => x.PodeAlterarSituacaoPenalidadeJulgamento, y => y.MapFrom(z => z.PodeAlterarSituacaoPenalidadeJulgamento()))
                .ForMember(x => x.PodeInstruir, y => y.MapFrom(z => z.PodeInstruir()));
            CreateMap<ProcessoAIJulgamentoInstrucaoTecnica, VisualizarProcessoAIJulgamentoInstrucaoTecnicaViewModel>()
                .ForMember(x => x.AnalistaTecnico, y =>
                 {
                     y.PreCondition(z => z.AnalistaTecnico != null);
                     y.MapFrom(z => z.AnalistaTecnico.Nome);
                 })
                .ForMember(x => x.TextoDocumento, y =>
                {
                    y.Condition(z => z.Documento != null);
                    y.MapFrom(z => z.Documento.Texto);
                })
                .ForMember(x => x.TituloDocumento, y =>
                {
                    y.Condition(z => z.Documento != null);
                    y.MapFrom(z => z.Documento.Titulo);
                });
            CreateMap<ProcessoAIJulgamento, VisualizarProcessoAIJulgamentoViewModel>()
                .ForMember(x => x.ProcessoAdministrativoID, y =>
                {
                    y.Condition(z => z.ProcessoAutoInfracao != null);
                    y.MapFrom(z => z.ProcessoAutoInfracao.ProcessoAdministrativoID);
                })
                .ForMember(x => x.NomeRelatorProcesso, y =>
                {
                    y.Condition(z => z.RelatorProcesso != null);
                    y.MapFrom(z => z.RelatorProcesso.Nome);
                })
                .ForMember(x => x.RelatorPessoaID, y =>
                {
                    y.Condition(z => z.ProcessoAIJulgamentoRelator != null);
                    y.MapFrom(z => z.ProcessoAIJulgamentoRelator.RelatorPessoaID);
                })
                .ForMember(x => x.Relato, y =>
                {
                    y.Condition(z => z.ProcessoAIJulgamentoRelator?.Documento?.Texto != null);
                    y.MapFrom(z => z.ProcessoAIJulgamentoRelator.Documento.Texto);
                })
                .ForMember(x => x.SituacaoRelatoValorID, y =>
                {
                    y.Condition(z => z.ProcessoAIJulgamentoRelator != null);
                    y.MapFrom(z => z.ProcessoAIJulgamentoRelator.SituacaoValorID);
                })
                .ForMember(x => x.SituacaoPenalidadeRelatoValorID, y =>
                {
                    y.Condition(z => z.ProcessoAIJulgamentoRelator != null);
                    y.MapFrom(z => z.ProcessoAIJulgamentoRelator.SituacaoPenalidadeValorID);
                })
                .ForMember(x => x.MotivoPenalidadeRelato, y =>
                {
                    y.Condition(z => z.ProcessoAIJulgamentoRelator?.MotivoPenalidade != null);
                    y.MapFrom(z => z.ProcessoAIJulgamentoRelator.MotivoPenalidade.Descricao);
                })
                .ForMember(x => x.MotivoAlterarSituacaoRelato, y =>
                {
                    y.Condition(z => z.ProcessoAIJulgamentoRelator?.MotivoAlterarSituacao != null);
                    y.MapFrom(z => z.ProcessoAIJulgamentoRelator.MotivoAlterarSituacao.Descricao);
                })
                .ForMember(x => x.JustificativaAlterarSituacaoRelato, y =>
                {
                    y.Condition(z => z.ProcessoAIJulgamentoRelator != null);
                    y.MapFrom(z => z.ProcessoAIJulgamentoRelator.JustificativaAlterarSituacao);
                })
                .ForMember(x => x.DataAlterarSituacaoRelato, y =>
                {
                    y.Condition(z => z.ProcessoAIJulgamentoRelator != null);
                    y.MapFrom(z => z.ProcessoAIJulgamentoRelator.DataAlterarSituacao);
                })
                .ForMember(x => x.UsuarioAlterarSituacaoRelato, y =>
                {
                    y.Condition(z => z.ProcessoAIJulgamentoRelator != null);
                    y.MapFrom(z => z.ProcessoAIJulgamentoRelator.UsuarioAlterarSituacao);
                })
                .ForMember(x => x.TituloRelato, y =>
                {
                    y.Condition(z => z.ProcessoAIJulgamentoRelator?.Documento?.Texto != null);
                    y.MapFrom(z => z.ProcessoAIJulgamentoRelator.Documento.Titulo);
                })
                .ForMember(x => x.AreaJulgamentoID, y =>
                {
                    y.PreCondition(z => z.ProcessoAIInstanciaJulgadora?.AreaID != null);
                    y.MapFrom(z => z.ProcessoAIInstanciaJulgadora.AreaID);
                })

                .ForMember(x => x.PossuiInstrucaoTecnica, y => y.MapFrom(z => z.PossuiInstrucaoTecnica()))
                .ForMember(x => x.DescricaoProcessoAIInstanciaJulgadora, y => y.MapFrom(z => z.ProcessoAIInstanciaJulgadora.SiglaComDescricao))
                .ForMember(x => x.TipoInstanciaJulgadoraValorID, y => y.MapFrom(z => z.ProcessoAIInstanciaJulgadora.TipoInstanciaJulgadoraValorID))
                .ForMember(x => x.SumarioAnexoDecisaoInstanciaArquivoID, y =>
                {
                    y.Condition(z => z.ProcessoAdmDocumento?.SumarioAnexo != null);
                    y.MapFrom(z => z.ProcessoAdmDocumento.SumarioAnexo.ArquivoID);
                })
                .ForMember(x => x.NossoNumeroBoleto, y =>
                {
                    y.Condition(z => z.Titulo != null && z.Titulo.GuiasAtivas.Any() && z.Titulo.GuiasAtivas.Any(g => g.Boleto != null));
                    y.MapFrom(z => z.Titulo.GuiasAtivas.Where(g => g.Boleto != null).Select(g => g.Boleto.NossoNumero).FirstOrDefault());
                })
                .ForMember(x => x.PagadorFormatadoBoleto, y =>
                {
                    y.Condition(z => z.Titulo != null && z.Titulo.GuiasAtivas.Any() && z.Titulo.GuiasAtivas.Any(g => g.Boleto != null));
                    y.MapFrom(z => z.Titulo.GuiasAtivas.Where(g => g.Boleto != null).Select(g => g.Boleto.PagadorFormatado).FirstOrDefault());
                })
                .ForMember(x => x.DataVencimentoBoleto, y =>
                {
                    y.Condition(z => z.Titulo != null && z.Titulo.GuiasAtivas.Any() && z.Titulo.GuiasAtivas.Any(g => g.Boleto != null));
                    y.MapFrom(z => z.Titulo.GuiasAtivas.Where(g => g.Boleto != null).Select(g => g.Boleto.DataVencimento).FirstOrDefault());
                })
                .ForMember(x => x.ValorBoleto, y =>
                {
                    y.Condition(z => z.Titulo != null && z.Titulo.GuiasAtivas.Any() && z.Titulo.GuiasAtivas.Any(g => g.Boleto != null));
                    y.MapFrom(z => z.Titulo.GuiasAtivas.Where(g => g.Boleto != null).Select(g => g.Boleto.Valor).FirstOrDefault());
                })
                .ForMember(x => x.DataPagamentoBoleto, y =>
                {
                    y.Condition(z => z.Titulo != null && z.Titulo.GuiasAtivas.Any() && z.Titulo.GuiasAtivas.Any(g => g.Boleto != null && (g.Boleto.ObterDataPagamento(ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO) ?? g.Boleto.ObterDataPagamento(ESituacaoTituloMovimento.BAIXADO_POR_RETORNO_ONLINE)).HasValue));
                    y.MapFrom(z => z.Titulo.GuiasAtivas.Where(g => g.Boleto != null).Select(g => g.Boleto.ObterDataPagamento(ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO) ?? g.Boleto.ObterDataPagamento(ESituacaoTituloMovimento.BAIXADO_POR_RETORNO_ONLINE)).FirstOrDefault());
                })
                .ForMember(x => x.ValorPagoBoleto, y =>
                {
                    y.Condition(z => z.Titulo != null && z.Titulo.GuiasAtivas.Any() && z.Titulo.GuiasAtivas.Any(g => g.Boleto != null && (g.Boleto.ObterValorPago(ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO) ?? g.Boleto.ObterValorPago(ESituacaoTituloMovimento.BAIXADO_POR_RETORNO_ONLINE)).HasValue));
                    y.MapFrom(z => z.Titulo.GuiasAtivas.Where(g => g.Boleto != null).Select(g => g.Boleto.ObterValorPago(ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO) ?? g.Boleto.ObterValorPago(ESituacaoTituloMovimento.BAIXADO_POR_RETORNO_ONLINE)).FirstOrDefault());
                })
                .ForMember(x => x.SituacaoBoletoValorID, y =>
                {
                    y.Condition(z => z.Titulo != null && z.Titulo.GuiasAtivas.Any() && z.Titulo.GuiasAtivas.Any(g => g.Boleto != null));
                    y.MapFrom(z => z.Titulo.GuiasAtivas.Where(g => g.Boleto != null).Select(g => g.Boleto.SituacaoValorID).FirstOrDefault());
                })
                .ForMember(x => x.BoletoID, y =>
                {
                    y.Condition(z => z.Titulo != null && z.Titulo.GuiasAtivas.Any() && z.Titulo.GuiasAtivas.Any(g => g.BoletoID.HasValue));
                    y.MapFrom(z => z.Titulo.GuiasAtivas.Where(g => g.BoletoID.HasValue).Select(g => g.BoletoID).FirstOrDefault());
                })
                .ForMember(x => x.ProcessoMotivoDescricao, y =>
                {
                    y.Condition(z => z.ProcessoMotivo != null);
                    y.MapFrom(z => z.ProcessoMotivo.Descricao);
                });
            CreateMap<ProcessoAIRecurso, VisualizarProcessoAIRecursoViewModel>()
                .ForMember(x => x.DescricaoInstancia, y => y.MapFrom(z => z.ProcessoAIInstanciaJulgadora != null ? $"{z.ProcessoAIInstanciaJulgadora.SiglaComDescricao}" : string.Empty))
                .ForMember(x => x.DataDefesa, y => y.MapFrom(z => z.DefesaRecurso != null ? z.DefesaRecurso.DataDefesa : MinValue))
                .ForMember(x => x.CpfCnpjApresentouDefesa, y => y.MapFrom(z => z.DefesaRecurso != null ? z.DefesaRecurso.CpfCnpj : string.Empty))
                .ForMember(x => x.NomeApresentouDefesa, y => y.MapFrom(z => z.DefesaRecurso != null ? z.DefesaRecurso.Nome : string.Empty))
                .ForMember(x => x.CpfCnpjAutuadoNotificado, y => y.MapFrom(z => z.DefesaRecurso != null ? z.DefesaRecurso.CpfCnpjAutuadoNotificado : string.Empty))
                .ForMember(x => x.NomeAutuadoNotificado, y => y.MapFrom(z => z.DefesaRecurso != null ? z.DefesaRecurso.NomeAutuadoNotificado : string.Empty))
                .ForMember(x => x.AnexosDefesaRecurso, y =>
                {
                    y.Condition(z => z.DefesaRecurso?.Anexos != null);
                    y.MapFrom(z => z.DefesaRecurso.Anexos);
                });
            CreateMap<ProcessoAIHistorico, VisualizarProcessoAIHistoricoViewModel>()
                .ForMember(x => x.NomeUsuarioCadastro, y => y.MapFrom(z => z.UsuarioCadastro != null ? z.UsuarioCadastro.Nome : string.Empty))
                .ForMember(x => x.NumeroProtocoloFormatado, y => y.MapFrom(z => z.ProcessoAdministrativo != null ? z.ProcessoAdministrativo.NumeroProtocoloFormatado : string.Empty))
                .ForMember(x => x.ProcessoAIJulgamentoNivelInstanciaValorID, y =>
                {
                    y.Condition(z => z.ProcessoAIJulgamentoID.HasValue);
                    y.MapFrom(z => z.ProcessoAIJulgamento.NivelInstanciaValorID);
                })
                .ForMember(x => x.ProcessoAIInstanciaJulgadoraDescricao, y =>
                {
                    y.Condition(z => z.ProcessoAIJulgamentoID.HasValue || z.ProcessoAIInstanciaJulgadoraID.HasValue);
                    y.MapFrom(z => !z.ProcessoAIInstanciaJulgadoraID.HasValue ? z.ProcessoAIJulgamento.ProcessoAIInstanciaJulgadora.SiglaComDescricao : z.ProcessoAIInstanciaJulgadora.SiglaComDescricao);
                })
                .ForMember(x => x.ProcessoMotivoDescricao, y =>
                {
                    y.Condition(z => z.ProcessoMotivoID.HasValue);
                    y.MapFrom(z => z.ProcessoMotivo.Descricao);
                })
                .ForMember(x => x.Relator, y =>
                {
                    y.Condition(z => z.RelatorPessoaID.HasValue);
                    y.MapFrom(z => z.Relator.Nome);
                })
                .ForMember(x => x.ProcessoMotivoModalidadeDescricao, y =>
                {
                    y.Condition(z => z.ProcessoMotivoModalidadeID.HasValue);
                    y.MapFrom(z => z.ProcessoMotivoModalidade.Descricao);
                })
                .ForMember(x => x.AcaoPodeSerDetalhada, y => y.MapFrom(z => z.AcaoPodeSerDetalhada()));
            CreateMap<ProcessoAIConfissaoDivida, VisualizarProcessoAIConfissaoDividaViewModel>()
                .ForMember(x => x.DataUltimoPagamento, y =>
                {
                    y.Condition(z => z.ParcelasAtivas.Any(p => p.ParcelaEstaPaga));
                    y.MapFrom(z => z.ParcelasAtivas.Where(p => p.ParcelaEstaPaga).Select(p => p.DataPagamento).Max(p => p));
                })
                .ForMember(x => x.SumarioAnexoArquivoID, y =>
                {
                    y.Condition(z => z.ProcessoAdmDocumento?.SumarioAnexo != null);
                    y.MapFrom(z => z.ProcessoAdmDocumento.SumarioAnexo.ArquivoID);
                });
            CreateMap<ProcessoAIConfissaoDividaParcela, VisualizarProcessoAIConfissaoDividaParcelaViewModel>()
                .ForMember(x => x.SituacaoBoleto, y =>
                {
                    y.Condition(z => z.Boleto != null);
                    y.MapFrom(z => z.Boleto.SituacaoValorID.Descricao());
                })
                .ForMember(p => p.PagadorPessoaID, o =>
                {
                    o.PreCondition(x => x.Boleto != null);
                    o.MapFrom(x => x.Boleto.PagadorPessoaID);
                }).ForMember(p => p.TituloID, o =>
                {
                    o.PreCondition(x => x.Guias.Any());
                    o.MapFrom(x => x.Guias.First().TituloID);
                });
            CreateMap<AtualizarSituacaoProcessoAIViewModel, ProcessoAutoInfracao>()
                .ForMember(x => x.SituacaoValorID, y => y.MapFrom(z => z.SituacaoProcessoAIValorID));
            CreateMap<ProcessoAIConfissaoDividaParcelaViewModel, ProcessoAIConfissaoDividaParcela>();
            CreateMap<ProcessoAIConfissaoDividaParcela, ProcessoAIConfissaoDividaParcelaViewModel>()
                .ForMember(p => p.SituacaoBoleto, o =>
                {
                    o.PreCondition(x => x.Boleto != null);
                    o.MapFrom(x => x.Boleto.SituacaoValorID.Descricao());
                })
                .ForMember(p => p.PagadorPessoaID, o =>
                {
                    o.PreCondition(x => x.Boleto != null);
                    o.MapFrom(x => x.Boleto.PagadorPessoaID);
                });
            CreateMap<ProcessoAIConfissaoDividaViewModel, ProcessoAIConfissaoDivida>();
            CreateMap<ProcessoAIConfissaoDivida, ProcessoAIConfissaoDividaViewModel>();
            CreateMap<ConfissaoDividaProcessoAIViewModel, ProcessoAIConfissaoDivida>();
            CreateMap<ParcelaConfissaoDividaProcessoAIViewModel, ProcessoAIConfissaoDividaParcela>()
                .ForMember(x => x.DataPagamento, y => y.MapFrom(z => z.EstaPaga ? Now : (DateTime?)null))
                .ForMember(x => x.ValorPago, y => y.MapFrom(z => z.EstaPaga ? new decimal(0.01) : (decimal?)null))
                .ForMember(x => x.Valor, y => y.MapFrom(z => z.EstaPaga ? new decimal(0.01) : z.Valor))
                .ForMember(x => x.DataVencimento, y => y.MapFrom(z => z.EstaPaga ? Now : z.DataVencimento));
            CreateMap<ProcessoAutoInfracao, ApresentarRecursoProcessoAIViewModel>()
                .ForMember(x => x.NumeroProtocoloFormatado, y => y.MapFrom(z => z.ProcessoAdministrativo != null ? z.ProcessoAdministrativo.NumeroProtocoloFormatado : string.Empty))
                .ForMember(x => x.CpfCnpjAutuado, y => y.MapFrom(z => z.ObterAutuado().CpfCnpj))
                .ForMember(x => x.NomeAutuado, y => y.MapFrom(z => z.ObterAutuado().Nome))
                .ForMember(t => t.Email, y => y.MapFrom(z => z.ObterAutuado().Email))
                .ForMember(t => t.ProcessoAutoInfracao, y => y.MapFrom(z => z))
                .ForMember(t => t.FichaVisitaID, y =>
                {
                    y.Condition(z => z.AutoInfracaoID.HasValue);
                    y.MapFrom(z => z.AutoInfracao.ComunicadoFiscalizacao.FichaVisitaID);
                });
            CreateMap<ProcessoAIConfissaoDividaParcela, ParcelaConfissaoDividaProcessoAIViewModel>();
            CreateMap<ProcessoAIConfissaoDivida, ConfissaoDividaProcessoAIViewModel>();
            CreateMap<ApresentarRecursoProcessoAIViewModel, DefesaRecurso>();
            CreateMap<ProcessoAIRecurso, ProcessoAIRecursoViewModel>()
                .ForMember(x => x.DescricaoInstanciaJulgadora, y => y.MapFrom(z => z.ProcessoAIInstanciaJulgadora != null ? $"{z.ProcessoAIInstanciaJulgadora.SiglaComDescricao}" : string.Empty))
                .ForMember(x => x.TipoInstanciaJulgadoraValorID, y => y.MapFrom(z => z.ProcessoAIInstanciaJulgadora != null ? z.ProcessoAIInstanciaJulgadora.TipoInstanciaJulgadoraValorID : 0));
            CreateMap<AutoInfracao, AutoInfracaoGerarProcessoViewModel>()
                .ForMember(x => x.NumeroProtocoloFormatado, y =>
                {
                    y.PreCondition(z => z.Protocolo != null);
                    y.MapFrom(z => z.Protocolo.ProtocoloFormatado);
                })
                .ForMember(x => x.NomeFiscal, y =>
                {
                    y.PreCondition(z => z.Fiscal != null);
                    y.MapFrom(z => z.Fiscal.Nome);
                });
            CreateMap<AutoInfracao, GerarProcessoAutoInfracaoViewModel>()
                .ForMember(x => x.NumeroProtocoloFormatado, y =>
                {
                    y.PreCondition(z => z.Protocolo != null);
                    y.MapFrom(z => z.Protocolo.ProtocoloFormatado);
                })
                .ForMember(x => x.NumeroAutoInfracao, y => y.MapFrom(z => z.Numero))
                .ForMember(x => x.CpfCnpjAutuado, y => y.MapFrom(z => z.CpfCnpj))
                .ForMember(x => x.DataAutuacao, y => y.MapFrom(z => z.DataCadastro))
                .ForMember(x => x.EmailAutuado, y => y.MapFrom(z => z.Email))
                .ForMember(x => x.FichaVisitaID, y =>
                {
                    y.PreCondition(z => z.IrregularidadeAtividadeResponsavelFichaVisita?.AtividadeResponsavelFichaVisita?.ResponsavelFichaVisita != null);
                    y.MapFrom(z => z.IrregularidadeAtividadeResponsavelFichaVisita.AtividadeResponsavelFichaVisita.ResponsavelFichaVisita.FichaVisitaID);
                })
                .ForMember(x => x.ModalidadeAutoInfracao, y => y.MapFrom(z => z.ModalidadeValorID))
                .ForMember(x => x.NossoNumero, y =>
                {
                    y.PreCondition(z => z.TituloID.HasValue && z.TituloFinanceiro.TituloEstaQuitado && z.TituloFinanceiro.ObterBoletoPorParcela(1) != null);
                    y.MapFrom(z => z.TituloFinanceiro.ObterBoletoPorParcela(1).NossoNumero);
                });
            CreateMap<GerarProcessoAutoInfracaoViewModel, ProcessoAutoInfracao>()
                .ForMember(x => x.EmailAutuadoGeracaoProcessoAI, y => y.MapFrom(z => z.EmailAutuado));
            CreateMap<EnviarParaJulgamentoProcessoAIViewModel, ProcessoAIJulgamento>();
            CreateMap<ProcessoAIJulgamento, EnviarParaJulgamentoProcessoAIViewModel>();
            CreateMap<ProcessoAIJulgamentoRelator, ProcessoAIJulgamentoRelatorViewModel>();
            CreateMap<DistribuirProcessoAIViewModel, ProcessoAIJulgamentoRelator>();
            CreateMap<RelatarJulgamentoProcessoAIViewModel, ProcessoAIJulgamentoRelator>()
                .ForMember(x => x.SituacaoPenalidadeValorID, y =>
                {
                    y.PreCondition(z => z.SituacaoPenalidadeValorID.HasValue && !new[] { ESituacaoPenalidadeComSituacaoRelato.DECLARAR___SE_IMPEDIDO, ESituacaoPenalidadeComSituacaoRelato.DILIGÊNCIA }.Contains(z.SituacaoPenalidadeValorID.Value));
                    y.MapFrom(z => (ESituacaoPenalidade)z.SituacaoPenalidadeValorID);
                })
                .ForMember(x => x.SituacaoValorID, y =>
                {
                    y.PreCondition(z => z.SituacaoPenalidadeValorID.HasValue && new[] { ESituacaoPenalidadeComSituacaoRelato.DECLARAR___SE_IMPEDIDO, ESituacaoPenalidadeComSituacaoRelato.DILIGÊNCIA }.Contains(z.SituacaoPenalidadeValorID.Value));
                    y.MapFrom(z => (ESituacaoProcessoAIJulgamentoRelator)z.SituacaoPenalidadeValorID);
                });
            CreateMap<ProcessoAIJulgamentoRelator, RelatarJulgamentoProcessoAIViewModel>()
                .ForMember(x => x.ProcessoAutoInfracaoID, y =>
                {
                    y.PreCondition(z => z.Julgamento != null);
                    y.MapFrom(z => z.Julgamento.ProcessoAutoInfracaoID);
                })
                .ForMember(x => x.NumeroProtocoloFormatado, y =>
                {
                    y.PreCondition(z => z.Julgamento?.ProcessoAutoInfracao?.ProcessoAdministrativo != null);
                    y.MapFrom(z => z.Julgamento.ProcessoAutoInfracao.ProcessoAdministrativo.NumeroProtocoloFormatado);
                })
                .ForMember(x => x.SituacaoPenalidadeInstrucaoTecnicaValorID, y =>
                {
                    y.PreCondition(z => z.Julgamento?.InstrucaoTecnica?.SituacaoValorID == ESituacaoProcessoAIJulgamentoInstrucaoTecnica.FINALIZADA);
                    y.MapFrom(z => z.Julgamento.InstrucaoTecnica.SituacaoPenalidadeValorID);
                })
                .ForMember(x => x.MotivoPenalidadeInstrucaoTecnicaID, y =>
                {
                    y.PreCondition(z => z.Julgamento?.InstrucaoTecnica?.SituacaoValorID == ESituacaoProcessoAIJulgamentoInstrucaoTecnica.FINALIZADA && z.Julgamento?.InstrucaoTecnica?.MotivoPenalidade != null);
                    y.MapFrom(z => z.Julgamento.InstrucaoTecnica.MotivoPenalidadeID);
                })
                .ForMember(x => x.MotivoPenalidadeInstrucaoTecnica, y =>
                {
                    y.PreCondition(z => z.Julgamento?.InstrucaoTecnica?.SituacaoValorID == ESituacaoProcessoAIJulgamentoInstrucaoTecnica.FINALIZADA && z.Julgamento?.InstrucaoTecnica?.MotivoPenalidade != null);
                    y.MapFrom(z => z.Julgamento.InstrucaoTecnica.MotivoPenalidade.Descricao);
                })
                .ForMember(x => x.FundamentacaoInstrucaoTecnica, y =>
                {
                    y.PreCondition(z => z.Julgamento?.InstrucaoTecnica?.SituacaoValorID == ESituacaoProcessoAIJulgamentoInstrucaoTecnica.FINALIZADA);
                    y.MapFrom(z => z.Julgamento.InstrucaoTecnica.Fundamentacao);
                })
                .ForMember(x => x.SugestaoVotoInstrucaoTecnica, y =>
                {
                    y.PreCondition(z => z.Julgamento?.InstrucaoTecnica?.SituacaoValorID == ESituacaoProcessoAIJulgamentoInstrucaoTecnica.FINALIZADA);
                    y.MapFrom(z => z.Julgamento.InstrucaoTecnica.SugestaoVoto);
                })
                .ForMember(x => x.JustificativaPenalidadeInstrucaoTecnica, y =>
                {
                    y.PreCondition(z => z.Julgamento?.InstrucaoTecnica?.SituacaoValorID == ESituacaoProcessoAIJulgamentoInstrucaoTecnica.FINALIZADA);
                    y.MapFrom(z => z.Julgamento.InstrucaoTecnica.JustificativaPenalidade);
                })
                .ForMember(x => x.Fundamentacao, y =>
                {
                    y.PreCondition(z => z.Julgamento?.InstrucaoTecnica?.SituacaoValorID == ESituacaoProcessoAIJulgamentoInstrucaoTecnica.FINALIZADA || !string.IsNullOrWhiteSpace(z.Fundamentacao));
                    y.MapFrom(z => z.Fundamentacao ?? (z.Julgamento != null && z.Julgamento.InstrucaoTecnica != null ? z.Julgamento.InstrucaoTecnica.Fundamentacao : z.Texto));
                })
                .ForMember(x => x.Voto, y =>
                {
                    y.PreCondition(z => z.Julgamento?.InstrucaoTecnica?.SituacaoValorID == ESituacaoProcessoAIJulgamentoInstrucaoTecnica.FINALIZADA || !string.IsNullOrWhiteSpace(z.Voto));
                    y.MapFrom(z => z.Voto ?? (z.Julgamento != null && z.Julgamento.InstrucaoTecnica != null ? z.Julgamento.InstrucaoTecnica.SugestaoVoto : string.Empty));
                })
                .ForMember(x => x.SituacaoPenalidadeValorID, y =>
                {
                    y.Condition(z => z.Julgamento?.InstrucaoTecnica?.SituacaoValorID == ESituacaoProcessoAIJulgamentoInstrucaoTecnica.FINALIZADA || z.SituacaoPenalidadeValorID.HasValue || z.SituacaoValorID.HasValue);
                    y.MapFrom(z => z.SituacaoValorID.HasValue ? (ESituacaoPenalidadeComSituacaoRelato)z.SituacaoValorID : z.SituacaoPenalidadeValorID.HasValue ? (ESituacaoPenalidadeComSituacaoRelato)z.SituacaoPenalidadeValorID : z.Julgamento != null && z.Julgamento.InstrucaoTecnica != null && z.Julgamento.InstrucaoTecnica.SituacaoValorID == ESituacaoProcessoAIJulgamentoInstrucaoTecnica.FINALIZADA ? z.Julgamento.InstrucaoTecnica.SituacaoPenalidadeValorID : 0);
                })
                .ForMember(x => x.ProcessoMotivoID, y =>
                {
                    y.Condition(z => (z.Julgamento?.InstrucaoTecnica?.SituacaoValorID == ESituacaoProcessoAIJulgamentoInstrucaoTecnica.FINALIZADA && z.Julgamento?.InstrucaoTecnica?.MotivoPenalidade != null) || z.ProcessoMotivoID.HasValue);
                    y.MapFrom(z => z.ProcessoMotivoID.HasValue ? z.ProcessoMotivoID : z.Julgamento.InstrucaoTecnica.MotivoPenalidadeID);
                })
                .ForMember(x => x.ProcessoAutoInfracaoID, y => y.MapFrom(z => z.Julgamento.ProcessoAutoInfracaoID));
            CreateMap<ProcessoAIJulgamentoRelator, VisualizarProcessoAIJulgamentoRelatorViewModel>();
            CreateMap<VisualizarProcessoAutoInfracaoViewModel, DecisaoInstanciaProcessoAIViewModel>()
                .ForMember(x => x.ProcessoAIJulgamentoID, y => y.MapFrom(j => j.ObterUltimoProcessoAIJulgamentoID() ?? 0))
                .ForMember(x => x.AreaAtualID, y => y.MapFrom(j => j.ProcessoAdministrativo.AreaAtualID))
                .ForMember(x => x.TipoInstanciaJulgadoraValorID, y =>
                {
                    y.Condition(z => z.ProcessoAIJulgamentoValido != null);
                    y.MapFrom(z => z.ProcessoAIJulgamentoValido.TipoInstanciaJulgadoraValorID);
                })
                .ForMember(x => x.SituacaoPenalidadeRelatoValorID, y =>
                {
                    y.Condition(z => z.ProcessoAIJulgamentoValido?.ProcessoAIJulgamentoRelator != null);
                    y.MapFrom(z => z.ProcessoAIJulgamentoValido.ProcessoAIJulgamentoRelator.SituacaoPenalidadeValorID);
                })
                .ForMember(x => x.MotivoSituacaoPenalidade, y =>
                {
                    y.Condition(z => z.ProcessoAIJulgamentoValido?.ProcessoAIJulgamentoRelator != null);
                    y.MapFrom(z => z.ProcessoAIJulgamentoValido.ProcessoAIJulgamentoRelator.MotivoPenalidade);
                })
                .ForMember(x => x.InstanciaJulgadora, y =>
                {
                    y.Condition(z => z.ProcessoAIJulgamentoValido != null);
                    y.MapFrom(z => z.ProcessoAIJulgamentoValido.DescricaoProcessoAIInstanciaJulgadora);
                });
            CreateMap<DecisaoInstanciaProcessoAIViewModel, ProcessoAIJulgamento>();
            CreateMap<ProcessoAIProcessoAdmDocumento, ProcessoAIProcessoAdmDocumentoViewModel>();
            CreateMap<ProcessoAIRecursoDocumento, ProcessoAIRecursoDocumentoViewModel>();
            CreateMap<GerarOficioJulgamentoProcessoAIViewModel, ProcessoAIJulgamentoOficio>()
                .ForMember(x => x.ProcessoAdmDocumento, y => y.MapFrom(z => new ProcessoAdmDocumento { Texto = z.Oficio }));
            CreateMap<ProcessoAIJulgamentoOficio, GerarOficioJulgamentoProcessoAIViewModel>()
                .ForMember(x => x.Oficio, y => y.MapFrom(z => z.ProcessoAdmDocumento.Texto))
                .ForMember(x => x.ProcessoAutoInfracaoID, y => y.MapFrom(z => z.ProcessoAIJulgamento.ProcessoAutoInfracaoID));
            CreateMap<ProcessoAIJulgamentoOficio, VisualizarProcessoAIJulgamentoOficioViewModel>()
                .ForMember(x => x.AssinouOficio, y => y.MapFrom(z => z.ProcessoAdmDocumento.AssinaturasAtivas.Any(aa => aa.UsuarioDeveAssinarID == z.UsuarioDeveAssinarID && aa.DataAssinatura.HasValue)))
                .ForMember(x => x.Oficio, y => y.MapFrom(z => z.ProcessoAdmDocumento.Texto))
                .ForMember(x => x.TituloOficio, y => y.MapFrom(z => z.ProcessoAdmDocumento.Titulo))
                .ForMember(x => x.NomeUsuarioDeveAssinar, y =>
                {
                    y.Condition(z => z.UsuarioDeveAssinarID.HasValue);
                    y.MapFrom(z => z.UsuarioDeveAssinar.Nome);
                });
            CreateMap<AtualizarProcessoAIPoco, AtualizarProcessoAIViewModel>();
            CreateMap<ProcessoAutoInfracao, GerarProcessoDividaAtivaAIViewModel>()
                .ForMember(x => x.NumeroProtocoloFormatado, y => y.MapFrom(z => z.ProcessoAdministrativo != null ? z.ProcessoAdministrativo.NumeroProtocoloFormatado : string.Empty))
                .ForMember(x => x.CpfCnpjAutuado, y => y.MapFrom(z => z.ObterAutuado().CpfCnpj))
                .ForMember(x => x.NomeAutuado, y => y.MapFrom(z => z.ObterAutuado().Nome))
                .ForMember(x => x.EmailAutuado, y => y.MapFrom(z => z.ObterAutuado().Email))
                .ForMember(x => x.EnderecoAutuado, y => y.MapFrom(z => z.Endereco))
                .ForMember(x => x.NumeroAutoInfracao, y => y.MapFrom(z => z.AutoInfracao != null && z.AutoInfracao.Protocolo != null ? z.AutoInfracao.Protocolo.ProtocoloFormatado : string.Empty))
                .ForMember(x => x.NomeFiscal, y => y.MapFrom(z => z.AutoInfracao != null && z.AutoInfracao.Fiscal != null ? z.AutoInfracao.Fiscal.Nome : string.Empty))
                .ForMember(x => x.JulgamentoDataDecisaoInstancia, y => y.MapFrom(z => z.ProcessoAIJulgamentoValido != null ? z.ProcessoAIJulgamentoValido.DataDecisaoInstancia : null))
                .ForMember(x => x.JulgamentoNumeroSessao, y => y.MapFrom(z => z.ProcessoAIJulgamentoValido != null ? z.ProcessoAIJulgamentoValido.NumeroSessao : null))
                .ForMember(x => x.JulgamentoExercicioSessao, y => y.MapFrom(z => z.ProcessoAIJulgamentoValido != null ? z.ProcessoAIJulgamentoValido.ExercicioSessao : null))
                .ForMember(x => x.JulgamentoTipoSessaoValorID, y => y.MapFrom(z => z.ProcessoAIJulgamentoValido != null ? z.ProcessoAIJulgamentoValido.TipoSessaoValorID : null))
                .ForMember(x => x.JulgamentoSituacaoPenalidadeValorID, y => y.MapFrom(z => z.ProcessoAIJulgamentoValido != null ? z.ProcessoAIJulgamentoValido.SituacaoPenalidadeValorID : null))
                .ForMember(x => x.JulgamentoSituacaoPostagemValorID, y => y.MapFrom(z => z.ProcessoAIJulgamentoValido != null && z.ProcessoAIJulgamentoValido.Postagem != null ? z.ProcessoAIJulgamentoValido.Postagem.SituacaoPostagemValorID : (ESituacaoPostagem?)null))
                .ForMember(x => x.JulgamentoDataRecebimentoAR, y => y.MapFrom(z => z.ProcessoAIJulgamentoValido != null && z.ProcessoAIJulgamentoValido.Postagem != null && z.ProcessoAIJulgamentoValido.Postagem.UltimoControlePostagem != null ? z.ProcessoAIJulgamentoValido.Postagem.UltimoControlePostagem.DataRecebimento : null))
                .ForMember(x => x.JulgamentoDataPublicaoDiarioOficial, y => y.MapFrom(z => z.ProcessoAIJulgamentoValido != null && z.ProcessoAIJulgamentoValido.Postagem != null ? z.ProcessoAIJulgamentoValido.Postagem.DataPublicacao : null))
                .ForMember(x => x.IrregularidadeFiscalizadaNome, y => y.MapFrom(z => z.IrregularidadeFiscalizada != null ? z.IrregularidadeFiscalizada.Nome : string.Empty))
                .ForMember(x => x.IrregularidadeFiscalizadaPenalidadeNome, y => y.MapFrom(z => z.IrregularidadeFiscalizada != null && z.IrregularidadeFiscalizada.Penalidade != null ? z.IrregularidadeFiscalizada.Penalidade.Nome : string.Empty))
                .ForMember(x => x.IrregularidadeFiscalizadaInfracaoNome, y => y.MapFrom(z => z.IrregularidadeFiscalizada != null && z.IrregularidadeFiscalizada.Infracao != null ? z.IrregularidadeFiscalizada.Infracao.Nome : string.Empty))
                .ForMember(x => x.TipoInstanciaJulgadoraValorID, y => y.MapFrom(z => z.ProcessoAIInstanciaJulgadora != null ? z.ProcessoAIInstanciaJulgadora.TipoInstanciaJulgadoraValorID : (ETipoInstanciaJulgadora?)null))
                .ForMember(x => x.DescricaoInstanciaJulgadora, y => y.MapFrom(z => z.ProcessoAIInstanciaJulgadora != null ? z.ProcessoAIInstanciaJulgadora.SiglaComDescricao : string.Empty));
            CreateMap<ProcessoAutoInfracao, VisualizarProcessoAutoInfracaoAutuadoViewModel>()
                .ForMember(x => x.NumeroProtocoloFormatado, y => y.MapFrom(z => z.ProcessoAdministrativo != null ? z.ProcessoAdministrativo.NumeroProtocoloFormatado : string.Empty))
                .ForMember(x => x.DescricaoProcessoAIInstanciaJulgadora, y => y.MapFrom(z => z.ProcessoAIInstanciaJulgadora != null ? z.ProcessoAIInstanciaJulgadora.SiglaComDescricao : string.Empty))
                .ForMember(x => x.SituacaoPenalidadeValorID, y => y.MapFrom(z => z.ProcessoAIJulgamentoValido != null ? z.ProcessoAIJulgamentoValido.SituacaoPenalidadeValorID : null));
            CreateMap<TransferirJulgamentoProcessoAIViewModel, ProcessoAutoInfracao>();
            CreateMap<DistribuirProcessoAIEmLoteViewModel, ProcessoAIDistribuicaoLote>()
                .ForMember(x => x.TipoProcessoProcessoAIValorID, y =>
                {
                    y.PreCondition(z => z.TipoProcessoProcessoAIValorID.HasValue && z.TipoProcessoProcessoAIValorID != 0);
                    y.MapFrom(z => z.TipoProcessoProcessoAIValorID);
                })
                .ForMember(x => x.ProcessosComInstrucao, y =>
                {
                    y.PreCondition(z => z.ProcessosComInstrucao.HasValue);
                    y.MapFrom(z => z.ProcessosComInstrucao == EBoleano.SIM);
                })
                .ForMember(x => x.ProfissionalPessoaID, y =>
                {
                    y.PreCondition(z => z.AnalistaTecnicoPessoaID.HasValue || z.ConselheiroPessoaID.HasValue);
                    y.MapFrom(z => z.ConselheiroPessoaID ?? z.AnalistaTecnicoPessoaID);
                });
            CreateMap<ProcessoAIDistribuicaoLote, ResultadoConsultaDistribuicaoLoteProcessoAIViewModel>();
            CreateMap<ProcessoAIDistribuicaoLote, VisualizarProcessoAIDistribuicaoLoteViewModel>();
            CreateMap<ProcessoAIDistribuicaoLoteProfissional, VisualizarProcessoAIDistribuicaoLoteProfissionalViewModel>();
            CreateMap<ProcessoAIDistribuicaoLoteProcesso, VisualizarProcessoAIDistribuicaoLoteProcessoViewModel>()
                .ForMember(x => x.Autuado, y => y.MapFrom(z => z.ProcessoAutoInfracao.ObterAutuado().ToString()))
                .ForMember(x => x.NumeroProtocolo, y => y.MapFrom(z => z.ProcessoAutoInfracao.ProcessoAdministrativo.NumeroProtocoloFormatado));
            CreateMap<AlterarModalidadeProcessoAIViewModel, ProcessoAutoInfracao>();
            CreateMap<AlterarSituacaoRelatoJulgamentoProcessoAIViewModel, ProcessoAIJulgamentoRelator>()
                .ForMember(x => x.SituacaoValorID, y => y.MapFrom(z => z.SituacaoRelatoValorID));
            CreateMap<AlterarSituacaoJulgamentoProcessoAIViewModel, ProcessoAIJulgamento>()
                .ForMember(x => x.SituacaoPenalidadeValorID, y => y.MapFrom(z => z.NovaSituacaoPenalidadeValorID))
                .ForMember(x => x.ProcessoMotivoID, y => y.MapFrom(z => z.NovoProcessoMotivoID));
            CreateMap<ProcessoAIJulgamentoHistoricoPenalidade, VisualizarProcessoAIJulgamentoHistoricoPenalidadeViewModel>();
            CreateMap<ProcessoAutoInfracao, InstruirProcessoAIViewModel>()
                .ForMember(x => x.NumeroProtocoloFormatado, y =>
                {
                    y.PreCondition(z => z.ProcessoAdministrativo != null);
                    y.MapFrom(z => z.ProcessoAdministrativo.NumeroProtocoloFormatado);
                })
                .ForMember(x => x.Fundamentacao, y =>
                {
                    y.PreCondition(z => z.ProcessoAIJulgamentoValido?.InstrucaoTecnica != null);
                    y.MapFrom(z => z.ProcessoAIJulgamentoValido.InstrucaoTecnica.Fundamentacao);
                })
                .ForMember(x => x.SugestaoVoto, y =>
                {
                    y.PreCondition(z => z.ProcessoAIJulgamentoValido?.InstrucaoTecnica != null);
                    y.MapFrom(z => z.ProcessoAIJulgamentoValido.InstrucaoTecnica.SugestaoVoto);
                })
                .ForMember(x => x.SituacaoPenalidadeValorID, y =>
                {
                    y.PreCondition(z => z.ProcessoAIJulgamentoValido?.InstrucaoTecnica != null);
                    y.MapFrom(z => z.ProcessoAIJulgamentoValido.InstrucaoTecnica.SituacaoPenalidadeValorID);
                })
                .ForMember(x => x.MotivoPenalidadeID, y =>
                {
                    y.PreCondition(z => z.ProcessoAIJulgamentoValido?.InstrucaoTecnica != null);
                    y.MapFrom(z => z.ProcessoAIJulgamentoValido.InstrucaoTecnica.MotivoPenalidadeID);
                })
                .ForMember(x => x.JustificativaPenalidade, y =>
                {
                    y.PreCondition(z => z.ProcessoAIJulgamentoValido?.InstrucaoTecnica != null);
                    y.MapFrom(z => z.ProcessoAIJulgamentoValido.InstrucaoTecnica.JustificativaPenalidade);
                });
            CreateMap<InstruirProcessoAIViewModel, ProcessoAIJulgamentoInstrucaoTecnica>();
        }
    }
}