namespace Wcf.Automapper
{
    using Application.ViewModel.Administracao;
    using Application.ViewModel.Cadastro.Componentes;
    using Application.ViewModel.Financeiro;
    using Application.ViewModel.Fiscalizacao.Cadastro.Atividade;
    using Application.ViewModel.Fiscalizacao.Cadastro.Fase;
    using Application.ViewModel.Fiscalizacao.Cadastro.MotivoFiscalizacao;
    using Application.ViewModel.Fiscalizacao.Endereco;
    using Application.ViewModel.Fiscalizacao.FichaVisita;
    using Application.ViewModel.Fiscalizacao.FichaVisita.Visualizar;
    using AutoMapper;
    using Commons.Util;
    using DataContract.Fiscalizacao.Cadastro;
    using DataContract.Fiscalizacao.Ficha;
    using Domain.Logic.Entities.Administracao;
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.Entities.Fiscalizacao;
    using Domain.Logic.Entities.Fiscalizacao.FichaVisita;
    using System;
    using System.Collections.Generic;

    internal class FiscalizacaoMapper : Profile
    {
        public FiscalizacaoMapper()
        {
            // vm Ficha para domoinio
            CreateMap<VisualizarArtRrtAtividadeResponsavelFichaVisitaViewModel, ArtRrtAtividadeResponsavelFichaVisita>();
            CreateMap<VisualizarIrregularidadeAtividadeResponsavelFichaVisitaViewModel, IrregularidadeAtividadeResponsavelFichaVisita>();
            CreateMap<AreaViewModel, Area>();
            CreateMap<VisualizarAtividadeResponsavelViewModel, AtividadeResponsavelFichaVisita>()
                .ForMember(p => p.AtividadeFiscalizadaID, o =>
                {
                    o.PreCondition(x => x.AtividadeFiscalizadaID.HasValue && x.AtividadeFiscalizadaID > 0);
                    {
                        o.MapFrom(u => u.AtividadeFiscalizadaID);
                    }
                })
                .ForMember(p => p.FaseExecucaoFiscalizacaoID, o =>
                {
                    o.PreCondition(x => x.FaseExecucaoFiscalizacaoID.HasValue && x.FaseExecucaoFiscalizacaoID > 0);
                    {
                        o.MapFrom(u => u.FaseExecucaoFiscalizacaoID);
                    }
                })
                .ForMember(p => p.TipoExecucaoValorID, o =>
                {
                    o.PreCondition(x => x.TipoExecucaoValorID.HasValue && x.TipoExecucaoValorID > 0);
                    {
                        o.MapFrom(u => u.TipoExecucaoValorID);
                    }
                });
            CreateMap<VisualizarEnderecoFiscalizacaoViewModel, EnderecoFiscalizacao>()
                .ForMember(p => p.MunicipioID, o =>
                {
                    o.PreCondition(x => x.MunicipioID.HasValue && x.MunicipioID > 0);
                    {
                        o.MapFrom(u => u.MunicipioID);
                    }
                });
            CreateMap<TelefoneFichaViewModel, Telefone>()
                .ForMember(x => x.DDD, y => y.MapFrom(z => z.DDD.HasValue ? z.DDD.Value.Descricao().Trim() : String.Empty));
            CreateMap<VisualizarResponsavelFichaVisitaViewModel, ResponsavelFichaVisita>();
            CreateMap<VisualizarAtividadeResponsavelViewModel, AtividadeResponsavelFichaVisita>()
                .ForMember(p => p.ArtsRrtsAtividadeResponsavelFichaVisita, o =>
                {
                    o.PreCondition(x => x.ArtsRrtsAtividadeResponsavelFichaVisita != null);
                    {
                        o.MapFrom(u => Mapper.Map<IEnumerable<ArtRrtAtividadeResponsavelFichaVisita>>(u.ArtsRrtsAtividadeResponsavelFichaVisita));
                    }
                })
                .ForMember(p => p.AreasModalidade, o =>
                {
                    o.PreCondition(x => x.AreasModalidade != null);
                    {
                        o.MapFrom(u => Mapper.Map<IEnumerable<Area>>(u.AreasModalidade));
                    }
                })
                .ForMember(p => p.IrregularidadesFiscalizadas, o =>
                {
                    o.PreCondition(x => x.IrregularidadesFiscalizadas != null);
                    {
                        o.MapFrom(u => Mapper.Map<IEnumerable<IrregularidadeAtividadeResponsavelFichaVisita>>(u.IrregularidadesFiscalizadas));
                    }
                });
            CreateMap<VisualizarResponsavelFichaVisitaViewModel, ResponsavelFichaVisita>()
                .ForMember(p => p.Atividades, o =>
                {
                    o.PreCondition(x => x.Atividades != null);
                    {
                        o.MapFrom(u => Mapper.Map<IEnumerable<AtividadeResponsavelFichaVisita>>(u.Atividades));
                    }
                });
            CreateMap<VisualizarFichaVisitaViewModel, FichaVisita>()
                .ForMember(p => p.EnderecosContratante, o =>
                {
                    o.PreCondition(x => x.EnderecosContratante != null);
                    {
                        o.MapFrom(u => Mapper.Map<IEnumerable<EnderecoFiscalizacao>>(u.EnderecosContratante));
                    }
                })
                .ForMember(p => p.EnderecosObraServico, o =>
                {
                    o.PreCondition(x => x.EnderecosObraServico != null);
                    {
                        o.MapFrom(u => Mapper.Map<IEnumerable<EnderecoFiscalizacao>>(u.EnderecosObraServico));
                    }
                })
                .ForMember(p => p.TelefonesContratante, o =>
                {
                    o.PreCondition(x => x.TelefonesContratante != null);
                    {
                        o.MapFrom(u => Mapper.Map<IEnumerable<Telefone>>(u.TelefonesContratante));
                    }
                })
                .ForMember(p => p.TelefonesProprietario, o =>
                {
                    o.PreCondition(x => x.TelefonesProprietario != null);
                    {
                        o.MapFrom(u => Mapper.Map<IEnumerable<Telefone>>(u.TelefonesProprietario));
                    }
                })
                .ForMember(p => p.Responsaveis, o =>
                {
                    o.PreCondition(x => x.Responsaveis != null);
                    {
                        o.MapFrom(u => Mapper.Map<IEnumerable<ResponsavelFichaVisita>>(u.Responsaveis));
                    }
                });
            //fim

            CreateMap<Domain.Logic.Entities.Fiscalizacao.Cadastro.MotivoFiscalizacao, MotivoFiscalizacaoViewModel>();
            CreateMap<MotivoFiscalizacaoViewModel, MotivoFiscalizacao>();
            CreateMap<Domain.Logic.Entities.Fiscalizacao.Cadastro.AtividadeFiscalizada, AtividadeFiscalizadaViewModel>();
            CreateMap<AtividadeFiscalizadaViewModel, AtividadeFiscalizada>();
            CreateMap<Domain.Logic.Entities.Fiscalizacao.Cadastro.FaseExecucaoFiscalizacao, FaixaCriterioCobrancaViewModel>();
            CreateMap<FaseExecucaoFiscalizacaoViewModel, FaseExecucaoFiscalizacao>();
            CreateMap<ArtRrtAtividadeResponsavelFichaVisitaMobile, VisualizarArtRrtAtividadeResponsavelFichaVisitaViewModel>();
            CreateMap<IrregularidadeAtividadeResponsavelFichaVisitaMobile, VisualizarIrregularidadeAtividadeResponsavelFichaVisitaViewModel>();
            CreateMap<ModalidadeAtividadeResponsavelFichaVisitaMobile, AreaViewModel>()
                .ForMember(x => x.AreaID, y => y.MapFrom(u => u.Modalidade));
            CreateMap<AtividadeResponsavelFichaVisitaMobile, VisualizarAtividadeResponsavelViewModel>()
                .ForMember(p => p.ArtsRrtsAtividadeResponsavelFichaVisita, o =>
                {
                    o.PreCondition(x => x.ArtsRrtsAtividadeResponsavelFichaVisita != null);
                    {
                        o.MapFrom(u => u.ArtsRrtsAtividadeResponsavelFichaVisita);
                    }
                })
                .ForMember(p => p.AreasModalidade, o =>
                {
                    o.PreCondition(x => x.AreasModalidade != null);
                    {
                        o.MapFrom(u => u.AreasModalidade);
                    }
                })
                .ForMember(p => p.IrregularidadesFiscalizadas, o =>
                {
                    o.PreCondition(x => x.IrregularidadesFiscalizadas != null);
                    {
                        o.MapFrom(u => u.IrregularidadesFiscalizadas);
                    }
                });
            CreateMap<ResponsavelFichaVisitaMobile, VisualizarResponsavelFichaVisitaViewModel>()
                .ForMember(p => p.Atividades, o =>
                {
                    o.PreCondition(x => x.Atividades != null);
                    {
                        o.MapFrom(u => u.Atividades);
                    }
                });
            CreateMap<FichaVisitaMobile, VisualizarFichaVisitaViewModel>()
                .ForMember(x => x.DataCadastroMobile, y => y.MapFrom(u => u.DataCadastro))
                .ForMember(x => x.NumeroFichaVisitaMobile, y => y.MapFrom(u => u.IdentificacaoFichaVisita))
                .ForMember(x => x.PessoaContratanteID, y => y.MapFrom(u => u.ContratantePessoaID))
                .ForMember(x => x.NomeContratante, y => y.MapFrom(u => u.ContratanteNome))
                .ForMember(x => x.CpfCnpjContratante, y => y.MapFrom(u => u.ContratanteCpfCnpj))
                .ForMember(x => x.EmailContratante, y => y.MapFrom(u => u.ContratanteEmail))
                .ForMember(x => x.CaixaPostalContratante, u => u.MapFrom(t => t.ContratanteNCxPostal))
                .ForMember(x => x.CepCaixaPostalContratante, u => u.MapFrom(t => t.ContratanteCEPCxPostal))
                .ForMember(x => x.CaixaPostalProprietario, u => u.MapFrom(t => t.ProprietarioNCxPostal))
                .ForMember(x => x.CepCaixaPostalProprietario, u => u.MapFrom(t => t.ProprietarioCEPCxPostal))
                .ForMember(p => p.EnderecosContratante, o =>
                {
                    o.PreCondition(x => x.ContratanteEnderecoMunicipioID > 0);
                    {
                        o.MapFrom(x => new List<VisualizarEnderecoFiscalizacaoViewModel>
                        {
                            new VisualizarEnderecoFiscalizacaoViewModel
                            {
                                Cep = x.ContratanteEnderecoCep,
                                Numero = x.ContratanteEnderecoNumero,
                                Logradouro = x.ContratanteEnderecoLogradouro,
                                Bairro = x.ContratanteEnderecoBairro,
                                Complemento = x.ContratanteEnderecoComplemento,
                                MunicipioID = x.ContratanteEnderecoMunicipioID,
                            }
                        });
                    }
                }).ForMember(p => p.TelefonesContratante, o =>
                {
                    o.PreCondition(x => x.ContratanteTipoTelefoneValorID > 0);
                    {
                        o.MapFrom(x => new List<TelefoneFichaViewModel>

                        {
                            new TelefoneFichaViewModel
                            {
                                DDD = x.ContratanteDDD,
                                Numero = x.ContratanteTelefoneNumero,
                                TipoTelefoneValorID = x.ContratanteTipoTelefoneValorID,
                                Contato = x.ContratanteContatoTelefone
                            }
                        });
                    }
                })
                .ForMember(x => x.PessoaProprietarioID, y => y.MapFrom(u => u.ProprietarioPessoaID))
                .ForMember(x => x.NomeProprietario, y => y.MapFrom(u => u.ProprietarioNome))
                .ForMember(x => x.CpfCnpjProprietario, y => y.MapFrom(u => u.ProprietarioCpfCnpj))
                .ForMember(x => x.Email, y => y.MapFrom(u => u.ProprietarioEmail))
                .ForMember(p => p.EnderecosProprietario, o =>
                {
                    o.PreCondition(x =>
                        x.ProprietarioEnderecoMunicipioID > 0);
                    {
                        o.MapFrom(x => new List<VisualizarEnderecoFiscalizacaoViewModel>

                        {
                            new VisualizarEnderecoFiscalizacaoViewModel
                            {
                                Cep = x.ProprietarioEnderecoCep,
                                Numero = x.ProprietarioEnderecoNumero,
                                Logradouro = x.ProprietarioEnderecoLogradouro,
                                Bairro = x.ProprietarioEnderecoBairro,
                                Complemento = x.ProprietarioEnderecoComplemento,
                                MunicipioID = x.ProprietarioEnderecoMunicipioID
                            }
                        });
                    }
                }).ForMember(p => p.TelefonesProprietario, o =>
                {
                    o.PreCondition(x => x.ProprietarioTipoTelefoneValorID > 0);
                    {
                        o.MapFrom(x => new List<TelefoneFichaViewModel>

                        {
                            new TelefoneFichaViewModel
                            {
                                DDD = x.ProprietarioDDD,
                                Numero = x.ProprietarioTelefoneNumero,
                                TipoTelefoneValorID = x.ProprietarioTipoTelefoneValorID,
                                Contato = x.ProprietarioContatoTelefone
                            }
                        });
                    }
                })
                .ForMember(x => x.TipoLocalMotivoFiscalizacaoID, y => y.MapFrom(u => u.MotivoFiscalizacaoIDObraServico))
                .ForMember(p => p.EnderecosObraServico, o =>
                {
                    o.PreCondition(x => x.MunicipioIDObraServico > 0);
                    {
                        o.MapFrom(x => new List<VisualizarEnderecoFiscalizacaoViewModel>

                        {
                            new VisualizarEnderecoFiscalizacaoViewModel
                            {
                                Cep = x.CepObraServico,
                                Numero = x.NumeroEnderecoObraServico,
                                Logradouro = x.LogradouroObraServico,
                                Bairro = x.BairroObraServico,
                                MunicipioID = x.MunicipioIDObraServico,
                                Coordenada = new CoordenadaViewModel
                                {
                                    LatitudeDecimal = x.LatitudeObraServico,
                                    LongitudeDecimal = x.LongitudeObraServico
                                }
                            }
                        });
                    }
                })
                .ForMember(x => x.DataCadastroMobile, y => y.MapFrom(u => u.DataCadastro))
                .ForMember(x => x.UsuarioCadastroID, y => y.MapFrom(u => u.UsuarioID));
            CreateMap<FichaVisitaMobileV2, VisualizarFichaVisitaViewModel>()
                .ForMember(x => x.DataCadastroMobile, y => y.MapFrom(u => Convert.ToDateTime(u.DataCadastro)))
                .ForMember(x => x.DataVisita, y => y.MapFrom(u => Convert.ToDateTime(u.DataVisita)))
                .ForMember(x => x.NumeroFichaVisitaMobile, y => y.MapFrom(u => u.IdentificacaoFichaVisita))
                .ForMember(x => x.PessoaContratanteID, y => y.MapFrom(u => u.ContratantePessoaID))
                .ForMember(x => x.NomeContratante, y => y.MapFrom(u => u.ContratanteNome))
                .ForMember(x => x.CpfCnpjContratante, y => y.MapFrom(u => u.ContratanteCpfCnpj))
                .ForMember(x => x.EmailContratante, y => y.MapFrom(u => u.ContratanteEmail))
                .ForMember(x => x.CaixaPostalContratante, u => u.MapFrom(t => t.ContratanteNCxPostal))
                .ForMember(x => x.CepCaixaPostalContratante, u => u.MapFrom(t => t.ContratanteCEPCxPostal))
                .ForMember(x => x.CaixaPostalProprietario, u => u.MapFrom(t => t.ProprietarioNCxPostal))
                .ForMember(x => x.CepCaixaPostalProprietario, u => u.MapFrom(t => t.ProprietarioCEPCxPostal))
                .ForMember(p => p.EnderecosContratante, o =>
                {
                    o.PreCondition(x => x.ContratanteEnderecoMunicipioID > 0);
                    {
                        o.MapFrom(x => new List<VisualizarEnderecoFiscalizacaoViewModel>
                        {
                            new VisualizarEnderecoFiscalizacaoViewModel
                            {
                                Cep = x.ContratanteEnderecoCep,
                                Numero = x.ContratanteEnderecoNumero,
                                Logradouro = x.ContratanteEnderecoLogradouro,
                                Bairro = x.ContratanteEnderecoBairro,
                                Complemento = x.ContratanteEnderecoComplemento,
                                MunicipioID = x.ContratanteEnderecoMunicipioID,
                            }
                        });
                    }
                }).ForMember(p => p.TelefonesContratante, o =>
                {
                    o.PreCondition(x => x.ContratanteTipoTelefoneValorID > 0);
                    {
                        o.MapFrom(x => new List<TelefoneFichaViewModel>

                        {
                            new TelefoneFichaViewModel
                            {
                                DDD = x.ContratanteDDD,
                                Numero = x.ContratanteTelefoneNumero,
                                TipoTelefoneValorID = x.ContratanteTipoTelefoneValorID,
                                Contato = x.ContratanteContatoTelefone
                            }
                        });
                    }
                })
                .ForMember(x => x.PessoaProprietarioID, y => y.MapFrom(u => u.ProprietarioPessoaID))
                .ForMember(x => x.NomeProprietario, y => y.MapFrom(u => u.ProprietarioNome))
                .ForMember(x => x.CpfCnpjProprietario, y => y.MapFrom(u => u.ProprietarioCpfCnpj))
                .ForMember(x => x.Email, y => y.MapFrom(u => u.ProprietarioEmail))
                .ForMember(p => p.EnderecosProprietario, o =>
                {
                    o.PreCondition(x =>
                        x.ProprietarioEnderecoMunicipioID > 0);
                    {
                        o.MapFrom(x => new List<VisualizarEnderecoFiscalizacaoViewModel>

                        {
                            new VisualizarEnderecoFiscalizacaoViewModel
                            {
                                Cep = x.ProprietarioEnderecoCep,
                                Numero = x.ProprietarioEnderecoNumero,
                                Logradouro = x.ProprietarioEnderecoLogradouro,
                                Bairro = x.ProprietarioEnderecoBairro,
                                Complemento = x.ProprietarioEnderecoComplemento,
                                MunicipioID = x.ProprietarioEnderecoMunicipioID
                            }
                        });
                    }
                }).ForMember(p => p.TelefonesProprietario, o =>
                {
                    o.PreCondition(x => x.ProprietarioTipoTelefoneValorID > 0);
                    {
                        o.MapFrom(x => new List<TelefoneFichaViewModel>

                        {
                            new TelefoneFichaViewModel
                            {
                                DDD = x.ProprietarioDDD,
                                Numero = x.ProprietarioTelefoneNumero,
                                TipoTelefoneValorID = x.ProprietarioTipoTelefoneValorID,
                                Contato = x.ProprietarioContatoTelefone
                            }
                        });
                    }
                })
                .ForMember(x => x.TipoLocalMotivoFiscalizacaoID, y => y.MapFrom(u => u.MotivoFiscalizacaoIDObraServico))
                .ForMember(p => p.EnderecosObraServico, o =>
                {
                    o.PreCondition(x => x.MunicipioIDObraServico > 0);
                    {
                        o.MapFrom(x => new List<VisualizarEnderecoFiscalizacaoViewModel>

                        {
                            new VisualizarEnderecoFiscalizacaoViewModel
                            {
                                Cep = x.CepObraServico,
                                Numero = x.NumeroEnderecoObraServico,
                                Logradouro = x.LogradouroObraServico,
                                Bairro = x.BairroObraServico,
                                MunicipioID = x.MunicipioIDObraServico,
                                Coordenada = new CoordenadaViewModel
                                {
                                    LatitudeDecimal = x.LatitudeObraServico,
                                    LongitudeDecimal = x.LongitudeObraServico
                                }
                            }
                        });
                    }
                })
                .ForMember(x => x.DataCadastroMobile, y => y.MapFrom(u => u.DataCadastro))
                .ForMember(x => x.UsuarioCadastroID, y => y.MapFrom(u => u.UsuarioID));
            CreateMap<FichaVisitaMobileLogTransmissaoMobile, FichaVisitaMobileLogTransmissao>();
            CreateMap<FichaVisitaMobileLogTransmissao, FichaVisitaMobileLogTransmissaoMobile>();
            CreateMap<FichaVisitaMobileLogTransmissao, FichaVisitaMobileLogTransmissaoViewModel>();
            CreateMap<FichaVisitaMobileLogTransmissaoViewModel, FichaVisitaMobileLogTransmissao>();
        }
    }
}