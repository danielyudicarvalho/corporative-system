namespace Application.AutoMapper
{
    using Commons.Util;
    using ViewModel.Fiscalizacao.Auto.Visualizar;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Art;
    using Domain.Logic.ConstantTypes.Fiscalizacao;
    using Domain.Logic.Entities.Administracao;
    using Domain.Logic.Entities.Art;
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.Entities.Cadastro.Arquivo;
    using Domain.Logic.Entities.Cadastro.Postagem;
    using Domain.Logic.Entities.Fiscalizacao;
    using Domain.Logic.Entities.Fiscalizacao.Auto;
    using Domain.Logic.Entities.Fiscalizacao.Cadastro;
    using Domain.Logic.Entities.Fiscalizacao.Comunicado;
    using Domain.Logic.Entities.Fiscalizacao.DefesaRecurso;
    using Domain.Logic.Entities.Fiscalizacao.Denuncia;
    using Domain.Logic.Entities.Fiscalizacao.FichaVisita;
    using Domain.Logic.Entities.Fiscalizacao.Poco;
    using Domain.Logic.Entities.Fiscalizacao.Postagem;
    using Domain.Logic.Entities.Poco.Fiscalizacao;
    using global::AutoMapper;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using ViewModel.Administracao;
    using ViewModel.Cadastro.Componentes;
    using ViewModel.Cadastro.Componentes.Endereco;
    using ViewModel.Fiscalizacao.Auto;
    using ViewModel.Fiscalizacao.Cadastro.Atividade;
    using ViewModel.Fiscalizacao.Cadastro.Fase;
    using ViewModel.Fiscalizacao.Cadastro.MotivoFiscalizacao;
    using ViewModel.Fiscalizacao.Comunicado;
    using ViewModel.Fiscalizacao.DefesaRecurso;
    using ViewModel.Fiscalizacao.Denuncia;
    using ViewModel.Fiscalizacao.Endereco;
    using ViewModel.Fiscalizacao.FichaVisita;
    using ViewModel.Fiscalizacao.FichaVisita.Auto;
    using ViewModel.Fiscalizacao.FichaVisita.Manutencao;
    using ViewModel.Fiscalizacao.FichaVisita.Responsavel;
    using ViewModel.Fiscalizacao.FichaVisita.Visualizar;
    using ViewModel.Fiscalizacao.Postagem;
    public class FiscalizacaoMapper : Profile
    {
        public FiscalizacaoMapper()
        {
            CreateMap<ConsultaFichaVisitaViewModel, ConsultaFichaVisita>();
            CreateMap<FichaVisita, ProprietarioViewModel>()
                .ForMember(p => p.TelefoneFichaViewModel, o =>
                {
                    o.MapFrom(x => new TelefoneFichaViewModel { FichaVisitaID = x.FichaVisitaID, Telefones = x.TelefonesProprietario.ToList() });
                })
                .ForMember(p => p.EnderecoFiscalizacaoViewModel, o =>
                {
                    o.MapFrom(x => new EnderecoFiscalizacaoViewModel { FichaVisitaID = x.FichaVisitaID, Enderecos = x.EnderecosProprietario.ToList() });
                });
            CreateMap<ProprietarioViewModel, FichaVisita>();
            CreateMap<FichaVisita, ContratanteViewModel>()
               .ForMember(p => p.TelefoneFichaViewModel, o =>
               {
                   o.MapFrom(x => new TelefoneFichaViewModel { FichaVisitaID = x.FichaVisitaID, Telefones = x.TelefonesContratante.ToList() });
               })
               .ForMember(p => p.EnderecoFiscalizacaoViewModel, o =>
               {
                   o.MapFrom(x => new EnderecoFiscalizacaoViewModel { FichaVisitaID = x.FichaVisitaID, Enderecos = x.EnderecosContratante.ToList() });
               });
            CreateMap<ContratanteViewModel, FichaVisita>();
            CreateMap<FichaVisita, DadosObraServicoViewModel>()
                .ForMember(z => z.LatitudePropriedadeRural, y =>
                {
                    y.PreCondition(z => z.CoordenadaGeograficaPropriedadeRural != null);
                    y.MapFrom(z => z.CoordenadaGeograficaPropriedadeRural.LatitudeDecimal);
                })
                .ForMember(z => z.LongitudePropriedadeRural, y =>
                {
                    y.PreCondition(z => z.CoordenadaGeograficaPropriedadeRural != null);
                    y.MapFrom(z => z.CoordenadaGeograficaPropriedadeRural.LongitudeDecimal);
                });
            CreateMap<DadosObraServicoViewModel, FichaVisita>()
                .ForMember(x => x.NumeroDecisaoCamaraPlenario, y =>
                {
                    y.PreCondition(z => z.TipoLocalMotivoFiscalizacaoID == (int)ETipoLocalObraServico.Decisão_de_Câmara_Especializada___________Plenário);
                    y.MapFrom(z => z.NumeroDecisaoCamaraPlenario);
                })
                .ForMember(x => x.CartorioValorCedulaRural, y =>
                {
                    y.PreCondition(z => z.TipoLocalMotivoFiscalizacaoID == (int)ETipoLocalObraServico.Cartório);
                    y.MapFrom(z => Convert.ToDecimal(z.CartorioValorCedulaRural));
                })
                .ForMember(x => x.AnoInicialSafra, y =>
                {
                    y.PreCondition(z => z.TipoLocalPodeInformarAnoSafra);
                    y.MapFrom(z => z.AnoInicialSafra);
                })
                .ForMember(x => x.AnoFinalSafra, y =>
                {
                    y.PreCondition(z => z.TipoLocalPodeInformarAnoSafra);
                    y.MapFrom(z => z.AnoFinalSafra);
                })
                .ForMember(x => x.CoordenadaGeograficaPropriedadeRural, y =>
                {
                    y.PreCondition(z => (z.EhPropriedadeRural ?? false) && !string.IsNullOrWhiteSpace(z.LatitudePropriedadeRural) && !string.IsNullOrWhiteSpace(z.LongitudePropriedadeRural));
                    y.MapFrom(z => new CoordenadaGeografica(z.LatitudePropriedadeRural, z.LongitudePropriedadeRural));
                })
                .ForMember(x => x.NomePropriedadeRural, y =>
                {
                    y.PreCondition(z => z.EhPropriedadeRural ?? false);
                    y.MapFrom(z => z.NomePropriedadeRural);
                })
                .ForMember(x => x.EnderecoPropriedadeRural, y =>
                {
                    y.PreCondition(z => z.EhPropriedadeRural ?? false);
                    y.MapFrom(z => z.EnderecoPropriedadeRural);
                })
                .ForMember(x => x.InscricaoEstadualPropriedadeRural, y =>
                {
                    y.PreCondition(z => z.EhPropriedadeRural ?? false);
                    y.MapFrom(z => z.InscricaoEstadualPropriedadeRural);
                });
            CreateMap<CoordenadaViewModel, CoordenadaGeografica>();
            CreateMap<EnderecoViewModel, EnderecoFiscalizacaoViewModel>()
                .ForMember(t => t.MunicipioID, vm => vm.MapFrom(x => x.MunicipioEnderecoID))
                .ForMember(t => t.UnidadeFederativaID, vm => vm.MapFrom(x => x.UnidadeFederativaEnderecoID));
            CreateMap<EnderecoViewModel, EnderecoResponsavelFichaViewModel>()
              .ForMember(t => t.MunicipioID, vm => vm.MapFrom(x => x.MunicipioEnderecoID))
              .ForMember(t => t.UnidadeFederativaID, vm => vm.MapFrom(x => x.UnidadeFederativaEnderecoID));
            CreateMap<EnderecoViewModel, EnderecoComunicadoViewModel>()
                .ForMember(t => t.MunicipioID, vm => vm.MapFrom(x => x.MunicipioEnderecoID))
                .ForMember(t => t.UnidadeFederativaID, vm => vm.MapFrom(x => x.UnidadeFederativaEnderecoID));
            CreateMap<EnderecoViewModel, EnderecoAutoViewModel>()
                .ForMember(t => t.MunicipioID, vm => vm.MapFrom(x => x.MunicipioEnderecoID))
                .ForMember(t => t.UnidadeFederativaID, vm => vm.MapFrom(x => x.UnidadeFederativaEnderecoID));
            CreateMap<EnderecoFiscalizacao, EnderecoFiscalizacaoViewModel>()
                .ForMember(t => t.UnidadeFederativaID, vm => vm.MapFrom(x => x.Municipio.UnidadeFederativaID))
                .ForMember(t => t.MunicipioNome, vm => vm.MapFrom(x => x.Municipio.Nome))
                .ForMember(t => t.Coordenada, vm => vm.MapFrom(x => x.CoordenadaGeografica));
            CreateMap<EnderecoFiscalizacao, EnderecoResponsavelFichaViewModel>()
                .ForMember(t => t.UnidadeFederativaID, vm => vm.MapFrom(x => x.Municipio.UnidadeFederativaID))
                .ForMember(t => t.MunicipioNome, vm => vm.MapFrom(x => x.Municipio.Nome))
                .ForMember(t => t.EhCaixaPostal, vm => vm.MapFrom(x => !string.IsNullOrEmpty(x.CaixaPostal)));
            CreateMap<Endereco, EnderecoFiscalizacaoViewModel>()
                .ForMember(t => t.UnidadeFederativaID, vm => vm.MapFrom(x => x.Municipio.UnidadeFederativaID))
                .ForMember(t => t.MunicipioNome, vm => vm.MapFrom(x => x.Municipio.Nome));
            CreateMap<EnderecoFiscalizacao, EnderecoComunicadoViewModel>()
                .ForMember(t => t.UnidadeFederativaID, vm => vm.MapFrom(x => x.Municipio.UnidadeFederativaID))
                .ForMember(t => t.MunicipioNome, vm => vm.MapFrom(x => x.Municipio.Nome));
            CreateMap<EnderecoFiscalizacaoViewModel, EnderecoFiscalizacao>()
                .ForMember(t => t.Cep, vm => vm.MapFrom(x => x.Cep.RemoveMascara()))
                .ForMember(x => x.CoordenadaGeografica, vm => vm.MapFrom(x => x.Coordenada != null && (x.Coordenada.CoordenadaGeograficaID > 0 ||
                    x.Coordenada.LatitudeGrau.HasValue || x.Coordenada.LatitudeMinuto.HasValue ||
                    x.Coordenada.LatitudeSegundo.HasValue || x.Coordenada.TipoPosicaoGeograficaLatitudeValorID.HasValue ||
                    x.Coordenada.TipoPosicaoGeograficaLongitudeValorID.HasValue || x.Coordenada.LongitudeGrau.HasValue ||
                    x.Coordenada.LongitudeMinuto.HasValue || x.Coordenada.LongitudeSegundo.HasValue) ? x.Coordenada : null));
            CreateMap<EnderecoResponsavelFichaViewModel, EnderecoFiscalizacao>()
                .ForMember(t => t.Cep, vm => vm.MapFrom(x => x.Cep.RemoveMascara()))
                .ForMember(x => x.CoordenadaGeografica, vm => vm.MapFrom(x => x.Coordenada != null && (x.Coordenada.CoordenadaGeograficaID > 0 ||
                                                                                                       x.Coordenada.LatitudeGrau.HasValue || x.Coordenada.LatitudeMinuto.HasValue ||
                                                                                                       x.Coordenada.LatitudeSegundo.HasValue || x.Coordenada.TipoPosicaoGeograficaLatitudeValorID.HasValue ||



                                                                                                       x.Coordenada.TipoPosicaoGeograficaLongitudeValorID.HasValue || x.Coordenada.LongitudeGrau.HasValue ||
                                                                                                       x.Coordenada.LongitudeMinuto.HasValue || x.Coordenada.LongitudeSegundo.HasValue) ? x.Coordenada : null));
            CreateMap<EnderecoFiscalizacao, VisualizarEnderecoFiscalizacaoViewModel>()
                .ForMember(t => t.FichaVisitaID,
                    vm => vm.MapFrom(x => x.FichasEnderecoObra.FirstOrDefault().FichaVisitaID))
                .ForMember(t => t.UF, vm => vm.MapFrom(x => x.Municipio.UnidadeFederativa.UF))
                .ForMember(t => t.MunicipioNome, vm => vm.MapFrom(x => x.Municipio.Nome))
                .ForMember(t => t.MunicipioLatitude, vm => vm.MapFrom(x => x.Municipio.Latitude))
                .ForMember(t => t.MunicipioLongitude, vm => vm.MapFrom(x => x.Municipio.Longitude))
                .ForMember(t => t.Coordenada, vm => vm.MapFrom(x => x.CoordenadaGeografica))
                .ForMember(t => t.Local, vm => vm.MapFrom(x => x.FichasEnderecoObra.FirstOrDefault().LocalObraServicoMotivoFiscalizacao.Descricao))
                .ForMember(t => t.DataVisita, vm => vm.MapFrom(x => x.FichasEnderecoObra.FirstOrDefault().DataVisita));


            CreateMap<VisualizarEnderecoFiscalizacaoViewModel, EnderecoFiscalizacaoViewModel>();

            CreateMap<EnderecoComunicadoViewModel, EnderecoFiscalizacao>()
                .ForMember(t => t.Cep, vm => vm.MapFrom(x => x.Cep.RemoveMascara()));
            CreateMap<TelefoneFichaViewModel, Telefone>()
                .ForMember(t => t.DDD, vm => vm.MapFrom(x => x.DDD.Descricao().SoNumeros()));
            CreateMap<Telefone, TelefoneFichaViewModel>();
            CreateMap<FichaVisitaCedulaRuralItemViewModel, FichaVisitaCedulaRuralItem>();
            CreateMap<FichaVisitaCedulaRuralItem, FichaVisitaCedulaRuralItemViewModel>()
                .ForMember(x => x.UnidadeAtividadeArtID, y =>
                {
                    y.PreCondition(z => z.UnidadeMedidaID.HasValue); y.MapFrom(z => (EUnidadeAtividadeArt)z.UnidadeMedidaID);
                });
            CreateMap<ResponsavelFichaVisita, NovoResponsavelViewModel>();
            CreateMap<NovoResponsavelViewModel, ResponsavelFichaVisita>();
            CreateMap<AtividadeResponsavelFichaVisita, AtividadeResponsavelViewModel>()
                .ForMember(x => x.AreaSelecionada, y => y.MapFrom(z => z.AreasModalidade.Select(a => a.AreaID)));
            CreateMap<AtividadeResponsavelViewModel, AtividadeResponsavelFichaVisita>()
                .ForMember(x => x.Area, y =>
                {
                    y.PreCondition(z => z.Area.HasValue && z.Area > 0);
                    y.MapFrom(z => z.Area);
                })
                .ForMember(x => x.AreasModalidade, y => y.MapFrom(z => z.AreaSelecionada.Select(a => new Area { AreaID = a })));
            CreateMap<ArquivarFichaVisitaViewModel, FichaVisita>();
            CreateMap<PesquisarModalArtViewModel, ConsultaArtFiscalizacao>();
            CreateMap<ConsultaComunicadoViewModel, ConsultaComunicadoFiscalizacao>();
            CreateMap<PesquisaAtividadeFiscalizadaViewModel, AtividadeFiscalizada>();
            CreateMap<AtividadeFiscalizadaViewModel, AtividadeFiscalizada>();
            CreateMap<AtividadeFiscalizada, AtividadeFiscalizadaViewModel>();
            CreateMap<PesquisaFaseExecucaoFiscalizacaoViewModel, FaseExecucaoFiscalizacao>();
            CreateMap<FaseExecucaoFiscalizacaoViewModel, FaseExecucaoFiscalizacao>();
            CreateMap<FaseExecucaoFiscalizacao, FaseExecucaoFiscalizacaoViewModel>();
            CreateMap<InformarDataEnvioPostagemPoco, InformarDataEnvioPostagemComunicadoFiscalizacaoViewModel>();
            CreateMap<InformarDataEnvioPostagemComunicadoFiscalizacaoViewModel, InformarDataEnvioPostagemPoco>()
                .ForMember(x => x.EnderecoComunicado, y =>
                {
                    y.Condition(z => z.EnderecoComunicado != null);
                    y.MapFrom(z => new EnderecoFiscalizacao
                    {
                        Cep = z.Cep,
                        Complemento = z.EnderecoComunicado.Complemento,
                        Numero = z.EnderecoComunicado.Numero,
                        Bairro = z.EnderecoComunicado.Bairro,
                        Logradouro = z.EnderecoComunicado.Logradouro,
                        MunicipioID = z.EnderecoComunicado.MunicipioID,
                        CaixaPostal = z.CaixaPostal
                    });
                });
            CreateMap<Protocolo, ApresentarDefesaRecursoViewModel>()
                .ForMember(t => t.Protocolo, y => y.MapFrom(z => z))
                .ForMember(t => t.Email, y =>
                {
                    y.Condition(z => z.Comunicados.Any() || z.AutosDeInfracao.Any());
                    y.MapFrom(z => z.Comunicados.Any() ? z.Comunicados.Last().Email : z.AutosDeInfracao.Last().Email);
                })
                .ForMember(t => t.Nome, y =>
                {
                    y.Condition(z => z.Comunicados.Any() || z.AutosDeInfracao.Any());
                    y.MapFrom(z => z.Comunicados.Any() ? z.Comunicados.Last().Nome : z.AutosDeInfracao.Last().NomeAutuado);
                })
                .ForMember(t => t.CpfCnpj, y =>
                {
                    y.Condition(z => z.Comunicados.Any() || z.AutosDeInfracao.Any());
                    y.MapFrom(z => z.Comunicados.Any() ? z.Comunicados.Last().CpfCnpj : z.AutosDeInfracao.Last().CpfCnpj);
                })
                .ForMember(t => t.FichaVisitaID, y =>
                {
                    y.Condition(z => z.Comunicados.Any() || z.AutosDeInfracao.Any());
                    y.MapFrom(z => z.Comunicados.Any() ? z.Comunicados.Last().FichaVisitaID : z.AutosDeInfracao.Last().ComunicadoFiscalizacao.FichaVisitaID);
                });
            CreateMap<ApresentarDefesaRecursoViewModel, DefesaRecurso>();
            CreateMap<ArtRrtDefesaRecurso, ArtRrtDefesaRecursoViewModel>()
                .ForMember(t => t.TipoArtValorID, y =>
            {
                y.PreCondition(z => z.ArtID.HasValue);
                y.MapFrom(z => z.Art.TipoArtValorID);
            });
            CreateMap<ArtRrtDefesaRecursoViewModel, ArtRrtDefesaRecurso>();
            CreateMap<AnalisarDefesaComunicadoFiscalizacaoViewModel, AnalisarDefesaComunicadoFiscalizacao>();
            CreateMap<ConsultaDenunciaFiscalizacaoViewModel, ConsultaDenunciaFiscalizacao>();
            CreateMap<DenunciaFiscalizacao, DenunciaFiscalizacaoViewModel>();
            CreateMap<DenunciaFiscalizacaoViewModel, DenunciaFiscalizacao>();
            CreateMap<PesquisaMotivoFiscalizacaoViewModel, MotivoFiscalizacao>();
            CreateMap<MotivoFiscalizacaoViewModel, MotivoFiscalizacao>();
            CreateMap<MotivoFiscalizacao, MotivoFiscalizacaoViewModel>();
            CreateMap<DistribuirDenunciaFiscalizacaoViewModel, DenunciaFiscalizacao>();
            CreateMap<AnalisarViewModel, DenunciaFiscalizacao>()
                .ForMember(x => x.Deferiu, y =>
                {
                    y.Condition(z => z.Decisao != null);
                    y.MapFrom(z => z.Decisao.Value == ESituacaoAnaliseDenuncia.DEFERIR);
                });
            CreateMap<ConsultaPublicaDenunciaFiscalizacaoViewModel, ConsultaDenunciaFiscalizacao>();
            CreateMap<ApontarDenunciaFiscalizacaoViewModel, ApontarDenunciaFiscalizacao>();
            CreateMap<ConsultaAutoInfracaoViewModel, ConsultaAutoInfracao>();
            CreateMap<ConsultaPublicaAutoInfracaoViewModel, ConsultaAutoInfracao>()
                 .ForMember(x => x.CpfCnpj, y =>
                 {
                     y.Condition(z => !string.IsNullOrEmpty(z.CpfCnpj));
                     y.MapFrom(z => z.CpfCnpj.RemoveMascara());
                 });
            CreateMap<ConsultaPostagemAutoInfracaoViewModel, ConsultaPostagemAutoInfracao>();
            CreateMap<ReceberARViewModel, ReceberAR>()
                  .ForMember(x => x.RecebeuAR, y =>
                  {
                      y.Condition(z => z.RecebeuAR.HasValue);
                      y.MapFrom(z => z.RecebeuAR == EBoleano.SIM ? true : (z.RecebeuAR == EBoleano.NÃO ? false : (bool?)null));
                  })
                .ForMember(x => x.Anexo, y =>
                {
                    y.Condition(z => z.Anexo != null && z.RecebeuAR == EBoleano.SIM);
                    y.MapFrom(z => Mapper.Map<Anexo>(z.Anexo));
                });
            CreateMap<ImpressaoRelatorioPostagemViewModel, ConsultaRelatorioPostagem>();
            CreateMap<GerarBoletoViewModel, ConsultaAutoInfracaoViewModel>();
            CreateMap<AutoInfracao, SubstituirAutoInfracaoViewModel>()
                .ForMember(x => x.NumeroProtocolo, vm => vm.MapFrom(x => x.Protocolo.ProtocoloFormatado));
            CreateMap<AutoInfracao, AlterarSituacaoAutoViewModel>()
                .ForMember(x => x.NumeroProtocolo, vm => vm.MapFrom(x => x.Protocolo.ProtocoloFormatado));
            CreateMap<AutoInfracao, AreaAutoInfracaoViewModel>()
               .ForMember(x => x.NumeroProtocolo, vm => vm.MapFrom(x => x.Protocolo.ProtocoloFormatado))
               .ForMember(x => x.AreaSelecionada, vm => vm.MapFrom(x => x.AreasModalidade.Select(a => a.AreaID).ToList()));
            CreateMap<ConsultaComunicadoFiscalizacaoViewModel, ConsultaComunicadoFiscalizacao>();
            CreateMap<ConsultaEnderecoMapsViewModel, ConsultaEnderecoMaps>();
            CreateMap<ConsultaEnderecoMaps, ConsultaEnderecoMapsViewModel>();

            //Ficha Domino para VM
            CreateMap<ArtRrtAtividadeResponsavelFichaVisita, VisualizarArtRrtAtividadeResponsavelFichaVisitaViewModel>();
            CreateMap<IrregularidadeAtividadeResponsavelFichaVisita, VisualizarIrregularidadeAtividadeResponsavelFichaVisitaViewModel>();
            CreateMap<AtividadeResponsavelFichaVisita, VisualizarAtividadeResponsavelViewModel>()
                .ForMember(p => p.ArtsRrtsAtividadeResponsavelFichaVisita, o =>
                {
                    o.PreCondition(x => x.ArtsRrtsAtividadeResponsavelFichaVisita != null);
                    {
                        o.MapFrom(u => Mapper.Map<IEnumerable<VisualizarArtRrtAtividadeResponsavelFichaVisitaViewModel>>(u.ArtsRrtsAtividadeResponsavelFichaVisita));
                    }
                })
                .ForMember(p => p.AreasModalidade, o =>
                {
                    o.PreCondition(x => x.AreasModalidade != null);
                    {
                        o.MapFrom(u => Mapper.Map<IEnumerable<AreaViewModel>>(u.AreasModalidade));
                    }
                })
                .ForMember(p => p.IrregularidadesFiscalizadas, o =>
                {
                    o.PreCondition(x => x.IrregularidadesFiscalizadas != null);
                    {
                        o.MapFrom(u => Mapper.Map<IEnumerable<VisualizarIrregularidadeAtividadeResponsavelFichaVisitaViewModel>>(u.IrregularidadesFiscalizadas));
                    }
                });
            CreateMap<ResponsavelFichaVisita, VisualizarResponsavelFichaVisitaViewModel>()
                .ForMember(p => p.ArquivoPdfAssinadoID, o =>
                {
                    o.PreCondition(x => x.SumarioAnexoPdfAssinadoID.HasValue && x.SumarioAnexoPdfAssinado != null);
                    {
                        o.MapFrom(u => u.SumarioAnexoPdfAssinado.ArquivoID);
                    }
                })
                .ForMember(p => p.Atividades, o =>
                {
                    o.PreCondition(x => x.Atividades != null);
                    {
                        o.MapFrom(u => Mapper.Map<IEnumerable<VisualizarAtividadeResponsavelViewModel>>(u.Atividades));
                    }
                });
            CreateMap<FichaVisita, VisualizarFichaVisitaViewModel>()
                .ForMember(p => p.FiscalNome, o =>
                {
                    o.PreCondition(x => x.FiscalPessoaID.HasValue);
                    {
                        o.MapFrom(u => u.Fiscal.Nome);
                    }
                })
                .ForMember(p => p.ArtNumero, o =>
                {
                    o.PreCondition(x => x.ArtID.HasValue);
                    {
                        o.MapFrom(u => u.Art.Numero);
                    }
                })
                .ForMember(p => p.UsuarioCadastroNome, o => o.MapFrom(u => u.UsuarioCadastro.PessoaFisica.Nome))
                .ForMember(p => p.EnderecosContratante, o =>
                {
                    o.PreCondition(x => x.EnderecosContratante != null);
                    {
                        o.MapFrom(u => Mapper.Map<IEnumerable<VisualizarEnderecoFiscalizacaoViewModel>>(u.EnderecosContratante));
                    }
                })
                .ForMember(p => p.EnderecosObraServico, o =>
                {
                    o.PreCondition(x => x.EnderecosObraServico != null);
                    {
                        o.MapFrom(u => Mapper.Map<IEnumerable<VisualizarEnderecoFiscalizacaoViewModel>>(u.EnderecosObraServico));
                    }
                })
                .ForMember(p => p.TelefonesContratante, o =>
                {
                    o.PreCondition(x => x.TelefonesContratante != null);
                    {
                        o.MapFrom(u => Mapper.Map<IEnumerable<TelefoneFichaViewModel>>(u.TelefonesContratante));
                    }
                })
                .ForMember(p => p.TelefonesProprietario, o =>
                {
                    o.PreCondition(x => x.TelefonesProprietario != null);
                    {
                        o.MapFrom(u => Mapper.Map<IEnumerable<TelefoneFichaViewModel>>(u.TelefonesProprietario));
                    }
                })
                .ForMember(p => p.Responsaveis, o =>
                {
                    o.PreCondition(x => x.Responsaveis != null);
                    {
                        o.MapFrom(u => Mapper.Map<IEnumerable<VisualizarResponsavelFichaVisitaViewModel>>(u.Responsaveis));
                    }
                });
            //fim

            CreateMap<FichaVisitaMobileLogTransmissao, FichaVisitaMobileLogTransmissaoViewModel>();
            CreateMap<FichaVisitaMobileLogTransmissaoViewModel, FichaVisitaMobileLogTransmissao>();
            CreateMap<IrregularidadeFiscalizadaViewModel, IrregularidadeFiscalizada>();
            CreateMap<IrregularidadeFiscalizada, IrregularidadeFiscalizadaViewModel>();
            CreateMap<PenalidadeViewModel, Penalidade>();
            CreateMap<Penalidade, PenalidadeViewModel>();
            CreateMap<InfracaoViewModel, Infracao>();
            CreateMap<Infracao, InfracaoViewModel>();
            CreateMap<AutoInfracaoViewModel, AutoInfracao>();
            CreateMap<AutoInfracao, AutoInfracaoViewModel>();
            CreateMap<DefesaRecurso, DefesaRecursoViewModel>();
            CreateMap<IrregularidadeAtividadeResponsavelFichaVisita, IrregularidadeAtividadeResponsavelFichaVisitaViewModel>();
            CreateMap<DefesaAutoInfracao, DefesaAutoInfracaoViewModel>();
            CreateMap<ComunicadoFiscalizacao, ComunicadoFiscalizacaoViewModel>();
            CreateMap<AtividadeResponsavelFichaVisita, AtividadeResponsavelFichaVisitaViewModel>();
            CreateMap<ResponsavelFichaVisita, ResponsavelFichaVisitaViewModel>();
            CreateMap<FichaVisita, ResultadoFichaParaGerarAutoViewModel>()
                .ForMember(p => p.NomeFiscal, o =>
                {
                    o.PreCondition(x => x.FiscalPessoaID.HasValue);
                    {
                        o.MapFrom(u => u.Fiscal.Nome);
                    }
                }).ForMember(p => p.LocalObraServicoMotivoFiscalizacaoDescricao, o =>
                {
                    o.PreCondition(x => x.LocalObraServicoMotivoFiscalizacao != null);
                    {
                        o.MapFrom(u => u.LocalObraServicoMotivoFiscalizacao.Descricao);
                    }
                });

            CreateMap<FichaVisita, ResultadoFichaParaAssinaturaViewModel>()
                .ForMember(p => p.Responsaveis, o =>
                {
                    o.PreCondition(x => x.Responsaveis.Any(t => !t.SumarioAnexoPdfAssinadoID.HasValue));
                    {
                        o.MapFrom(u => u.Responsaveis.Where(x => !x.SumarioAnexoPdfAssinadoID.HasValue));
                    }
                })
                .ForMember(p => p.NomeFiscal, o =>
                {
                    o.PreCondition(x => x.FiscalPessoaID.HasValue);
                    {
                        o.MapFrom(u => u.Fiscal.Nome);
                    }
                }).ForMember(p => p.LocalObraServicoMotivoFiscalizacaoDescricao, o =>
                {
                    o.PreCondition(x => x.LocalObraServicoMotivoFiscalizacao != null);
                    {
                        o.MapFrom(u => u.LocalObraServicoMotivoFiscalizacao.Descricao);
                    }
                });

            CreateMap<GerarAutoInfracaoViewModel, GerarComunicadoAutoPoco>()
                .ForMember(x => x.EnderecosComunicado, vm => vm.MapFrom(t => t.EnderecosAuto));
            CreateMap<EnderecoFiscalizacao, EnderecoViewModel>()
                .ForMember(t => t.UnidadeFederativaEnderecoID, vm => vm.MapFrom(x => x.Municipio.UnidadeFederativaID))
                .ForMember(t => t.UnidadeFederativaNome, vm => vm.MapFrom(x => x.Municipio.UnidadeFederativa.UF))
                .ForMember(t => t.MunicipioNome, vm => vm.MapFrom(x => x.Municipio.Nome))
                .ForMember(t => t.MunicipioEnderecoID, vm => vm.MapFrom(x => x.MunicipioID))
                .ForMember(t => t.CoordenadaGeografica, vm => vm.MapFrom(x => Mapper.Map<CoordenadaViewModel>(x.CoordenadaGeografica)));
            CreateMap<AutoInfracao, ResultadoConsultaAIAguardandoAssinaturaViewModel>()
                .ForMember(t => t.NumeroProtocolo, vm => vm.MapFrom(x => x.Protocolo.ProtocoloFormatado));

            CreateMap<AutoInfracao, ResultadoConsultaAIViewModel>()
               .ForMember(t => t.NomeFiscal, vm => vm.MapFrom(x => x.Fiscal.Nome))
               .ForMember(t => t.FichaVisitaID, vm => vm.MapFrom(x => x.IrregularidadeAtividadeResponsavelFichaVisita.AtividadeResponsavelFichaVisita.ResponsavelFichaVisita.FichaVisitaID))
               .ForMember(t => t.NomeIrregularidadeFiscalizada, vm => vm.MapFrom(x => x.IrregularidadeAtividadeResponsavelFichaVisita.IrregularidadeFiscalizada.Nome))
               .ForMember(t => t.LocalObraServicoMotivoFiscalizacao, vm => vm.MapFrom(x => x.IrregularidadeAtividadeResponsavelFichaVisita.AtividadeResponsavelFichaVisita.ResponsavelFichaVisita.FichaVisita.LocalObraServicoMotivoFiscalizacao.Descricao))
               .ForMember(t => t.NumeroProtocolo, vm => vm.MapFrom(x => x.Protocolo.ProtocoloFormatado));

            CreateMap<EnderecoFiscalizacao, ResultadoConsultaEnderecoFichaVisitaViewModel>()
                .ForMember(x => x.EnderecoFormatado, y => y.MapFrom(z => $"{z.Logradouro}, {z.Numero} - {z.Bairro} {(z.Municipio != null ? z.Municipio.Nome : string.Empty)} - {z.Cep.FormatarCep()}"));
            CreateMap<ResponsavelFichaVisita, ResultadoConsultaResponsavelFichaVisitaViewModel>()
                .ForMember(x => x.IrregularidadeFiscalizada, y => y.MapFrom(z => z.ObterIrregulariadaFiscalizada()))
                .ForMember(x => x.ResponsavelFormatado, y => y.MapFrom(z => $"{z.CpfCnpj.FormatarIeCpfCnpj()} - {z.Nome}"));
            CreateMap<FichaVisita, ResultadoConsultaFichaVisitaViewModel>()
                .ForMember(x => x.MotivoSituacao, y =>
                {
                    y.PreCondition(z => z.MotivoSituacao != null);
                    y.MapFrom(z => z.MotivoSituacao.Descricao);
                })
                .ForMember(x => x.PodeArquivar, y => y.MapFrom(z => z.PodeArquivar()))
                .ForMember(x => x.ProprietarioFormatado, y => y.MapFrom(z => $"{z.CpfCnpjProprietario.FormatarIeCpfCnpj()}{(!string.IsNullOrEmpty(z.CpfCnpjProprietario) && !string.IsNullOrEmpty(z.NomeProprietario) ? " - " : string.Empty)}{z.NomeProprietario}"))
                .ForMember(x => x.ContratanteFormatado, y => y.MapFrom(z => $"{z.CpfCnpjContratante.FormatarIeCpfCnpj()}{(!string.IsNullOrEmpty(z.CpfCnpjContratante) && !string.IsNullOrEmpty(z.NomeContratante) ? " - " : string.Empty)}{z.NomeContratante}"))
                .ForMember(x => x.DescricaoLocalObraServicoMotivoFiscalizacao, y =>
                {
                    y.PreCondition(z => z.LocalObraServicoMotivoFiscalizacao != null);
                    y.MapFrom(z => z.LocalObraServicoMotivoFiscalizacao.Descricao);
                })
                .ForMember(x => x.Info, y => y.MapFrom(z => $"{(z.Art != null ? $"FV iniciada à partir da ART Nº {z.Art.Numero}" : string.Empty)}{(z.FichaVisitaPai != null ? $"FV iniciada à partir da FV Nº {z.FichaVisitaPaiID}" : string.Empty)}"));


            CreateMap<AutoInfracaoInstrucao, VisualizarAutoInfracaoInstrucaoViewModel>();

            CreateMap<HistoricoAutoInfracao, VisualizarHistoricoAutoInfracaoViewModel>()
                .ForMember(x => x.MotivoFiscalizacao, y =>
                {
                    y.PreCondition(z => z.AutoInfracao.MotivoFiscalizacao != null);
                    y.MapFrom(z => z.AutoInfracao.MotivoFiscalizacao.Descricao);
                }).ForMember(x => x.JustificativaArquivamento, y =>
                {
                    y.PreCondition(z => z.AutoInfracao.JustificativaArquivamento != null);
                    y.MapFrom(z => z.AutoInfracao.JustificativaArquivamento);
                }).ForMember(x => x.NossoNumeroImpressao, y =>
                {
                    y.PreCondition(z => z.AutoInfracao.TituloFinanceiro != null && z.AutoInfracao.TituloFinanceiro.ObterBoletoBoletoDaPrimeiraParcela() != null);
                    y.MapFrom(z => z.AutoInfracao.TituloFinanceiro.ObterBoletoBoletoDaPrimeiraParcela().NossoNumeroImpressao);
                }).ForMember(x => x.SituacaoBletoValorID, y =>
                {
                    y.PreCondition(z => z.AutoInfracao.TituloFinanceiro != null && z.AutoInfracao.TituloFinanceiro.ObterBoletoBoletoDaPrimeiraParcela() != null);
                    y.MapFrom(z => z.AutoInfracao.TituloFinanceiro.ObterBoletoBoletoDaPrimeiraParcela().SituacaoValorID);
                });

            CreateMap<AutoInfracao, VisualizarAutoInfracaoViewModel>()
                .ForMember(x => x.PodeInstruir, y => y.MapFrom(z => z.PodeInstruir()))
                .ForMember(x => x.NomeProprietario, y => y.MapFrom(z => z.IrregularidadeAtividadeResponsavelFichaVisita.AtividadeResponsavelFichaVisita.ResponsavelFichaVisita.FichaVisita.NomeProprietario))
                .ForMember(x => x.DataVisita, y => y.MapFrom(z => z.IrregularidadeAtividadeResponsavelFichaVisita.AtividadeResponsavelFichaVisita.ResponsavelFichaVisita.FichaVisita.DataVisita))
                .ForMember(x => x.FichaVisitaID, y => y.MapFrom(z => z.ObterFichaVisitaID()))
                .ForMember(x => x.Valor, y => y.MapFrom(z => z.CriterioCobranca.Valor))
                .ForMember(x => x.Penalidade, y =>
                {
                    y.PreCondition(z => z.IrregularidadeAtividadeResponsavelFichaVisita.IrregularidadeFiscalizada.Penalidade != null);
                    y.MapFrom(z => z.IrregularidadeAtividadeResponsavelFichaVisita.IrregularidadeFiscalizada.Penalidade.Nome);
                })
                .ForMember(x => x.Infracao, y =>
                {
                    y.PreCondition(z => z.IrregularidadeAtividadeResponsavelFichaVisita.IrregularidadeFiscalizada.Infracao != null);
                    y.MapFrom(z => z.IrregularidadeAtividadeResponsavelFichaVisita.IrregularidadeFiscalizada.Infracao.Nome);
                })
                .ForMember(x => x.AtividadeFiscalizada, y =>
                {
                    y.PreCondition(z => z.IrregularidadeAtividadeResponsavelFichaVisita.AtividadeResponsavelFichaVisita.AtividadeFiscalizada != null);
                    y.MapFrom(z => z.IrregularidadeAtividadeResponsavelFichaVisita.AtividadeResponsavelFichaVisita.AtividadeFiscalizada.Descricao);
                })
                .ForMember(x => x.IrregularidadeFiscalizada, y =>
                {
                    y.PreCondition(z => z.IrregularidadeAtividadeResponsavelFichaVisita.IrregularidadeFiscalizada != null);
                    y.MapFrom(z => z.IrregularidadeAtividadeResponsavelFichaVisita.IrregularidadeFiscalizada.Descricao);
                })
                .ForMember(x => x.NumeroProtocoloFormatado, y =>
                    {
                        y.PreCondition(z => z.Protocolo != null);
                        y.MapFrom(z => z.Protocolo.ProtocoloFormatado);
                    })
                .ForMember(x => x.NumeroProtocolo, y =>
                {
                    y.PreCondition(z => z.Protocolo != null);
                    y.MapFrom(z => z.Protocolo.NumeroProtocolo);
                });

            CreateMap<ComplementarDefesaInstrucaoAIViewModel, AutoInfracaoComplementacao>();

            CreateMap<AutoInfracaoComplementacao, VisualizarAutoInfracaoComplementacaoViewModel>();
        }
    }
}