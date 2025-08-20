using Application.ViewModel.Processo.Administrativo.Documento.Assinatura.Lote;

namespace Application.AutoMapper.Processo
{
    using Commons.Util;
    using Domain.Logic.ConstantTypes.Cadastro.Arquivo;
    using Domain.Logic.Entities.Poco.Processo.Administrativo;
    using Domain.Logic.Entities.Processo;
    using Domain.Logic.Entities.Processo.Administrativo;
    using Domain.Logic.Entities.Processo.Administrativo.Documento;
    using Domain.Logic.Entities.Processo.Administrativo.Relacionado;
    using Domain.Logic.Entities.Processo.Administrativo.TipoPublicacao;
    using global::AutoMapper;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using ViewModel.Autenticacao.Usuario;
    using ViewModel.Cadastro.Arquivo.Anexo.Sumario;
    using ViewModel.Cadastro.Pessoa;
    using ViewModel.Processo;
    using ViewModel.Processo.Administrativo;
    using ViewModel.Processo.Administrativo.Documento;
    using ViewModel.Processo.Administrativo.Documento.Assinatura;
    using ViewModel.Processo.Administrativo.Documento.Ciencia;
    using ViewModel.Processo.Administrativo.Manutencao;
    using ViewModel.Processo.Administrativo.Manutencao.Documento;
    using ViewModel.Processo.Administrativo.NivelAcesso;
    using ViewModel.Processo.Administrativo.NovoAlterar;
    using ViewModel.Processo.Administrativo.Visualizar;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Processo.Administrativo;
    public partial class ProcessoAdministrativoMapper : Profile
    {
        public ProcessoAdministrativoMapper()
        {
            MapeamentosClassificacao();

            CreateMap<ProcessoAdmNivelAcesso, ProcessoAdmNivelAcessoViewModel>();
            CreateMap<ProcessoAdmInteressado, ProcessoAdmInteressadoViewModel>();
            CreateMap<ProcessoAdministrativo, ResultadoConsultaProcessoAdministrativoViewModel>()
                .ForMember(x => x.PossuiDocumentosValidosParaMergePDF, vm => vm.MapFrom(u => u.PossuiDocumentosValidosParaMergePDF()))
                .ForMember(x => x.AreaAtual, vm => vm.MapFrom(u => u.AreaAtual.Descricao))
                .ForMember(x => x.AreaOrigem, vm => vm.MapFrom(u => u.AreaOrigem.Descricao))
                .ForMember(x => x.Servico, vm => vm.MapFrom(u => u.Servico.Descricao))
                .ForMember(x => x.NomeUsuarioCadastro, vm => vm.MapFrom(u => u.UsuarioCadastro.Nome))
                .ForMember(p => p.NumeroProtocoloAnexado, o =>
                {
                    o.PreCondition(x => x.ProcessoAdministrativoAnexadoID.HasValue);
                    o.MapFrom(x => x.ProcessoAdministrativoAnexado.NumeroProtocoloFormatado);
                })
                .ForMember(p => p.NomeUsuarioAtribuicao, o =>
                {
                    o.PreCondition(x => x.UsuarioAtribuicaoID.HasValue);
                    o.MapFrom(x => x.UsuarioAtribuicao.Nome);
                }).ForMember(p => p.ClassificacaoDescricao, o =>
                {
                    o.PreCondition(x => x.Classificacao != null);
                    o.MapFrom(x => x.Classificacao.Descricao);
                });
            CreateMap<NovoAlterarProcessoAdministrativoViewModel, ProcessoAdministrativo>();
            CreateMap<ProcessoAdministrativo, NovoAlterarProcessoAdministrativoViewModel>()
                .ForMember(x => x.NaturezaProcessoAdministrativo, y => y.MapFrom(z => z.NaturezaProcesso))
                .ForMember(x => x.Interessados, y => y.MapFrom(z => z.InteressadosAtivos));
            CreateMap<NovoProcessoAdmInteressadoViewModel, ProcessoAdmInteressado>();
            CreateMap<ProcessoAdmInteressado, NovoProcessoAdmInteressadoViewModel>();
            CreateMap<ProcessoAdmInteressado, PessoaViewModel>();
            CreateMap<PessoaViewModel, ProcessoAdmInteressado>();
            CreateMap<ProcessoAdministrativo, VisualizarProcessoAdministrativoViewModel>()
                .ForMember(p => p.DocumentosEmEdicao, o =>
                {
                    o.PreCondition(x => x.DocumentosComSituacao(ESituacaoProcessoAdmDocumento.PENDENTE).Any());
                    o.MapFrom(x => x.DocumentosComSituacao(ESituacaoProcessoAdmDocumento.PENDENTE));
                })
                .ForMember(x => x.PossuiDocumentosAtivos, t => t.MapFrom(x => x.DocumentosComSituacao(ESituacaoProcessoAdmDocumento.ATIVO).Any()))
                .ForMember(x => x.PossuiDocumentosNaoFinalizadosParaAreaAtua,
                    t => t.MapFrom(x => x.PossuiDocumentosNaoFinalizadosParaAreaAtua()))
                .ForMember(x => x.PossuiDocumentosValidosParaMergePDF,
                    t => t.MapFrom(x => x.PossuiDocumentosValidosParaMergePDF()))
                .ForMember(p => p.ClassificacaoDescricao, o =>
                {
                    o.PreCondition(x => x.Classificacao != null);
                    o.MapFrom(x => x.Classificacao.Descricao);
                });


            CreateMap<ProcessoAdministrativo, VisualizarProcessoAdmAnexadoViewModel>();

            CreateMap<ProcessoAdministrativo, MenuDocumentoVisualizarProcessoAdmViewModel>()
                .ForMember(p => p.MenuDocumentosAtivos, o =>
                {
                    o.PreCondition(x => x.DocumentosComSituacao(ESituacaoProcessoAdmDocumento.ATIVO).Any());
                    o.MapFrom(x => Mapper.Map<List<VisualizarProcessoAdmDocumentoViewModel>>(x.DocumentosComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)));
                });

            CreateMap<VisualizarProcessoAdministrativoViewModel, ConfirmarVisualizarProcessoAdministrativoViewModel>();
            CreateMap<VisualizarUsuarioViewModel, ProcessoAdmEmail>();
            CreateMap<TramitarProcessoAdmViewModel, ProcessoAdmTramitar>()
                .ForMember(x => x.AreaDestinoID, vm => vm.MapFrom(u => u.AreaOrigemID))
                .ForMember(p => p.Emails, o =>
                {
                    o.PreCondition(x => x.Usuarios.Any());
                    o.MapFrom(x => Mapper.Map<List<ProcessoAdmEmail>>(x.Usuarios.Where(u => u.Selecionado)));
                });
            CreateMap<ProcessoAdmMonitor, ProcessoAdmMonitorViewModel>();
            CreateMap<ProcessoAdmMonitorViewModel, ProcessoAdmMonitor>();
            CreateMap<NovoProcessoAdmMonitorViewModel, ProcessoAdmMonitor>();
            CreateMap<ProcessoAdmHistoricoViewModel, ProcessoAdmHistorico>();
            CreateMap<ProcessoAdmHistorico, ProcessoAdmHistoricoViewModel>()
                .ForMember(p => p.ClassificacaoDescricao, o =>
                {
                    o.PreCondition(x => x.Classificacao != null);
                    o.MapFrom(x => x.Classificacao.Descricao);
                });
            CreateMap<ProcessoMotivoViewModel, ProcessoMotivo>();
            CreateMap<ProcessoMotivo, ProcessoMotivoViewModel>();
            CreateMap<ProcessoAdmDocumentoMetadadoViewModel, ProcessoAdmDocumentoMetadado>()
                .ForMember(x => x.Texto,
                    y => y.MapFrom(z =>
                        z.TipoMetaDadoValorID == ETipoMetadado.CNPJ || z.TipoMetaDadoValorID == ETipoMetadado.CPF
                            ? z.Texto.RemoveMascara()
                            : z.Texto))
                .ForMember(p => p.Logico, o =>
                {
                    o.PreCondition(x => x.TipoMetaDadoValorID == ETipoMetadado.Logico);
                    o.MapFrom(x => x.Logico);
                });
            CreateMap<ProcessoAdmDocumentoMetadado, ProcessoAdmDocumentoMetadadoViewModel>();
            CreateMap<DocumentoAnexoProcessoAdmViewModel, ProcessoAdmDocumento>()
                .ForMember(p => p.Metadados, o =>
                {
                    o.PreCondition(x => x.Metadados.Any());
                    o.MapFrom(x => Mapper.Map<List<ProcessoAdmDocumentoMetadado>>(x.Metadados));
                });
            CreateMap<ProcessoAdministrativo, DocumentoAnexoProcessoAdmViewModel>()
                .ForMember(x => x.Documentos, vm => vm.Ignore());
            CreateMap<ImpedimentoProcessoAdmViewModel, ProcessoAdministrativo>();
            CreateMap<ArquivarDesarquivarProcessoAdmViewModel, ProcessoAdministrativo>();

            CreateMap<ProcessoAdmDocumento, VisualizarProcessoAdmDocumentoViewModel>()
                .ForMember(x => x.PossuiSolicitacaoAssinaturaAtiva, t => t.MapFrom(x => x.PossuiSolicitacaoAssinaturaAtiva()))
                .ForMember(x => x.PossuiSolicitacaoCienciaAtiva, t => t.MapFrom(x => x.PossuiSolicitacaoCienciaAtiva()))
                .ForMember(x => x.JaFoiAssinado, t => t.MapFrom(x => x.FoiAssinadoPorTodosUsuarios()))
                .ForMember(x => x.IdentificacaoVisualizacao, t => t.MapFrom(x => x.ObterIdentificacaoParaVisualizacao()))
                .ForMember(p => p.Icone, o =>
                {
                    o.PreCondition(x => x.SumarioAnexoID.HasValue);
                    o.MapFrom(x => x.SumarioAnexo.ObterIcone());
                });

            CreateMap<ProcessoAdmDocumento, ProcessoAdmDocumentoViewModel>()
                .ForMember(p => p.SumarioAnexo, o =>
                {
                    o.PreCondition(x => x.SumarioAnexoID.HasValue);
                    o.MapFrom(x => Mapper.Map<SumarioAnexoViewModel>(x.SumarioAnexo));
                })
                .ForMember(x => x.SumarioAnexoArquivoID, y => y.MapFrom(z => z.SumarioAnexo != null ? z.SumarioAnexo.ArquivoID : (Guid?)null))
                .ForMember(x => x.NumeroProtocoloFormatado, t => t.MapFrom(x => x.Processo.NumeroProtocoloFormatado))
                .ForMember(x => x.AreaAtualID, t => t.MapFrom(x => x.Processo.AreaAtualID))
                .ForMember(x => x.IdentificacaoVisualizacao, t => t.MapFrom(x => x.ObterIdentificacaoParaVisualizacao()))
                .ForMember(x => x.ProcessoAdmDocumentoOrigemID, t => t.MapFrom(x => x.ProcessoAdmDocumentoOrigemID));
            CreateMap<ProcessoAdmDocumentoViewModel, ProcessoAdmDocumento>();
            CreateMap<ProcessoAdmDocumento, AlterarOuIncluirDocumentoProcessoAdmViewModel>()
                .ForMember(x => x.NumeroProtocoloFormatado, y => y.MapFrom(z => z.Processo.NumeroProtocoloFormatado));
            CreateMap<AlterarOuIncluirDocumentoProcessoAdmViewModel, ProcessoAdmDocumento>();
            CreateMap<SolicitarAssinaturaProcessoAdmViewModel, ProcessoAdmControleAssinatura>();
            CreateMap<ProcessoAdmControleAssinatura, ProcessoAdmControleAssinaturaViewModel>()
                .ForMember(x => x.NomeUsuarioAssinador, y => y.MapFrom(z => z.UsuarioAssinador.Nome))
                .ForMember(x => x.NomeUsuarioCadastro, y => y.MapFrom(z => z.UsuarioCadastro.Nome))
                .ForMember(p => p.NomeUsuarioAtualizacao, o =>
                {
                    o.PreCondition(x => x.UsuarioAtualizacaoID.HasValue);
                    o.MapFrom(x => x.UsuarioAtualizacao.Nome);
                })
                .ForMember(p => p.NumeroProtocoloFormatado, o =>
                {
                    o.PreCondition(x => x.Documento?.Processo != null);
                    o.MapFrom(x => x.Documento.Processo.NumeroProtocoloFormatado);
                })
                .ForMember(p => p.InteressadosDocumento, o =>
                {
                    o.PreCondition(x => x.Documento?.Processo != null);
                    o.MapFrom(x => x.Documento.Processo.InteressadosAtivos);
                })
                .ForMember(p => p.TituloDocumento, o =>
                {
                    o.PreCondition(x => x.Documento != null);
                    o.MapFrom(x => x.Documento.Titulo);
                })
                .ForMember(p => p.TextoDocumento, o =>
                {
                    o.PreCondition(x => x.Documento != null);
                    o.MapFrom(x => x.Documento.Texto);
                })
                .ForMember(p => p.ProcessoAdministrativoID, o =>
                {
                    o.PreCondition(x => x.Documento != null);
                    o.MapFrom(x => x.Documento.ProcessoAdministrativoID);
                })
                .ForMember(p => p.SumarioAnexoArquivoDocumentoID, o =>
                {
                    o.PreCondition(x => x.Documento?.SumarioAnexo != null);
                    o.MapFrom(x => x.Documento.SumarioAnexo.ArquivoID);
                });
            CreateMap<ProcessoAdmRelacionado, ProcessoAdmRelacionadoViewModel>()
                .ForMember(x => x.NumeroProtocoloRelacionado, y =>
                {
                    y.PreCondition(z => z.ProcessoAdministrativo != null);
                    y.MapFrom(z => z.ProcessoAdministrativoRelacionado.NumeroProtocoloFormatado);
                })
                .ForMember(x => x.NumeroProtocolo, y =>
                {
                    y.PreCondition(z => z.ProcessoAdministrativo != null);
                    y.MapFrom(z => z.ProcessoAdministrativo.NumeroProtocoloFormatado);
                })
                .ForMember(x => x.Assunto, y =>
                {
                    y.PreCondition(z => z.ProcessoAdministrativo != null);
                    y.MapFrom(z => z.ProcessoAdministrativo.Assunto);
                })
                .ForMember(x => x.AssuntoRelacionado, y =>
                {
                    y.PreCondition(z => z.ProcessoAdministrativoRelacionado != null);
                    y.MapFrom(z => z.ProcessoAdministrativoRelacionado.Assunto);
                })
                .ForMember(x => x.NomeUsuarioCadastro, y =>
                {
                    y.PreCondition(x => x.UsuarioCadastro != null);
                    y.MapFrom(z => z.UsuarioCadastro.Nome);
                })
                .ForMember(p => p.NomeUsuarioAtualizacao, o =>
                {
                    o.PreCondition(x => x.UsuarioAtualizacaoID.HasValue);
                    o.MapFrom(x => x.UsuarioAtualizacao.Nome);
                });
            CreateMap<ProcessoAdmDocumento, ProcessoAdmLogGeracaoPdfDocumentoViewModel>()
                .ForMember(p => p.ArquivoID, o =>
                {
                    o.PreCondition(x => x.SumarioAnexoID.HasValue);
                    o.MapFrom(x => x.SumarioAnexo.ArquivoID);
                })
                .ForMember(x => x.NomeArquivo, y => y.MapFrom(z => $"{z.ObterIdentificacaoParaVisualizacao()}{(z.EhAnexo ? $".{z.SumarioAnexo.Extensao}" : string.Empty)}"));
            CreateMap<ProcessoAdministrativo, ProcessoAdmLogGeracaoPdfViewModel>()
                .ForMember(x => x.DocumentosValidosParaGeracao,
                    y =>
                    {
                        y.PreCondition(x => !x.Volumes.Any());
                        y.MapFrom(z => z.ObterDocumentosValidosParaMergePDF());
                    });
            CreateMap<SolicitacaoPendenteDeAssinaturaViewModel, ProcessoAdmDocumento>();
            CreateMap<SolicitacaoPendenteDeAssinaturaViewModel, ProcessoAdmControleAssinatura>()
                .ForMember(p => p.Documento, o =>
                {
                    o.PreCondition(x => x.Selecionado);
                    o.MapFrom(x => x);
                });
            CreateMap<ProcessoAdmControleAssinatura, SolicitacaoPendenteDeAssinaturaViewModel>()
                .ForMember(x => x.ProcessoAdministrativoID, y => y.MapFrom(z => z.Documento.ProcessoAdministrativoID))
                .ForMember(x => x.Texto, y => y.MapFrom(z => z.Documento.Texto))
                .ForMember(x => x.Titulo, y => y.MapFrom(z => z.Documento.Titulo))
                .ForMember(x => x.NumeroProtocoloFormatado,
                    y => y.MapFrom(z => z.Documento.Processo.NumeroProtocoloFormatado))
                .ForMember(x => x.Interessados,
                    y => y.MapFrom(z =>
                        Mapper.Map<List<ProcessoAdmInteressadoViewModel>>(z.Documento.Processo.InteressadosAtivos)))
                .ForMember(x => x.NomeUsuarioCadastro, y => y.MapFrom(z => z.UsuarioCadastro.Nome))
                .ForMember(p => p.ArquivoID, o =>
                {
                    o.PreCondition(x => x.Documento.SumarioAnexoID.HasValue);
                    o.MapFrom(x => x.Documento.SumarioAnexo.ArquivoID);
                });
            CreateMap<CancelarSolicitacaoAssinaturaDocumentoProcessoAdmViewModel, ProcessoAdmControleAssinatura>();
            CreateMap<SolicitarCienciaDocumentoProcessoAdmViewModel, SolicitarCienciaDocumentoProcessoAdmPoco>();
            CreateMap<ProcessoAdministrativoViewModel, ProcessoAdministrativo>();
            CreateMap<ProcessoAdmDocumentoCiencia, ProcessoAdmDocumentoCienciaViewModel>();
            CreateMap<ProcessoAdmDocumentoCienciaViewModel, ProcessoAdmDocumentoCiencia>();
            CreateMap<NovoProcessoAdmTipoPublicacaoViewModel, ProcessoAdmTipoPublicacao>();
            CreateMap<ProcessoAdmTipoPublicacaoViewModel, ProcessoAdmTipoPublicacao>();
            CreateMap<ProcessoAdmTipoPublicacao, ProcessoAdmTipoPublicacaoViewModel>();
            CreateMap<TipoPublicacaoProcessoAdmViewModel, TipoPublicacaoProcessoAdm>();
            CreateMap<TipoPublicacaoProcessoAdm, TipoPublicacaoProcessoAdmViewModel>();
            CreateMap<InformarTextoAssinaturaDocumentoProcessoAdmViewModel, ProcessoAdmControleAssinatura>();
            CreateMap<ProcessoAdmDocumento, ResultadoConsultaConsultaDocumentoPorMetadadoViewModel>()
                .ForMember(x => x.ArquivoID, y => y.MapFrom(z => z.SumarioAnexo != null ? z.SumarioAnexo.ArquivoID : (Guid?)null))
                .ForMember(x => x.NivelAcessoValorID, y => y.MapFrom(z => z.Processo != null ? z.Processo.NivelAcessoValorID : 0))
                .ForMember(x => x.NivelAcessosAtivos, y => y.MapFrom(z => z.Processo != null ? z.Processo.NivelAcessosAtivos : new List<ProcessoAdmNivelAcesso>()))
                .ForMember(x => x.NumeroProtocoloFormatado, y => y.MapFrom(z => z.Processo != null ? z.Processo.NumeroProtocoloFormatado : string.Empty));


            CreateMap<ProcessoAdmHistoricoDocumento, VisualizarProcessoAdmHistoricoDocumentoViewModel>();

            CreateMap<ProcessoAdmHistorico, VisualizarProcessoAdmHistoricoProcessoAnexadoViewModel>()
                .ForMember(p => p.Assunto, o =>
                {
                    o.PreCondition(x => x.ProcessoAdministrativo != null && x.ProcessoAdministrativo.NivelAcessoValorID != ENivelAcessoProcessoAdministrativo.Restrito);
                    o.MapFrom(x => x.ProcessoAdministrativo.Assunto);
                })
                .ForMember(p => p.AreaAtual, o =>
                {
                    o.PreCondition(x => x.ProcessoAdministrativo != null);
                    o.MapFrom(x => x.ProcessoAdministrativo.AreaAtual);
                })
                .ForMember(x => x.NumeroProtocoloFormatado, y => y.MapFrom(z => z.ProcessoAdministrativo != null ? z.ProcessoAdministrativo.NumeroProtocoloFormatado : string.Empty));

            CreateMap<ProcessoAdmVolume, VisualizarProcessoAdmVolumeViewModel>();

            CreateMap<ProcessoAdministrativo, SolicitarAssinaturaEmLoteProcessoAdmViewModel>()
                .ForMember(x => x.MenuDocumentosAtivos,
                    y =>
                    {
                        y.PreCondition(x => !x.Volumes.Any());
                        y.MapFrom(z => z.ObterDocumentosValidosParaMergePDF());
                    });
        }
    }
}