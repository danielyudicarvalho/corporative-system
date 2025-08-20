namespace Application.AutoMapper
{
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Art;
    using Domain.Logic.ConstantTypes.Atendimento;
    using Domain.Logic.Entities.Atendimento;
    using Domain.Logic.Entities.Atendimento.Certidao.PF;
    using Domain.Logic.Entities.Atendimento.Certidao.PJ;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.Entities.Cadastro.PF;
    using Domain.Logic.Entities.Cadastro.PF.Profissional;
    using Domain.Logic.Entities.Cadastro.PJ;
    using Domain.Logic.Entities.Cadastro.PJ.Empresa;
    using Domain.Logic.Entities.DepartamentoAssessoriaTecnica;
    using Domain.Logic.Entities.Galera;
    using Domain.Logic.Entities.Poco.Atendimento;
    using global::AutoMapper;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using ViewModel.Atendimento.Certidao;
    using ViewModel.Atendimento.Certidao.PF;
    using ViewModel.Atendimento.Certidao.PJ;
    using ViewModel.Atendimento.MontagemProcesso;
    using ViewModel.Atendimento.Solicitacao;
    using ViewModel.Atendimento.Solicitacao.PF;
    using ViewModel.Atendimento.Solicitacao.PF.CarteiraProfissional;
    using ViewModel.Atendimento.Solicitacao.PJ;
    using ViewModel.Cadastro.ProfissionalSistema;
    public class AtendimentoMapper : Profile
    {
        public AtendimentoMapper()
        {
            CreateMap<UsuarioLogado, SolicitanteViewModel>()
                .ForMember(x => x.CpfCnpj, u => u.MapFrom(j => j.CPF));
            CreateMap<PessoaFisica, SolicitanteViewModel>();
            CreateMap<UsuarioLogado, SolicitacaoPFViewModel>()
                .ForMember(x => x.CpfCnpj, u => u.MapFrom(j => j.CPF));
            CreateMap<PessoaFisica, SolicitacaoPFViewModel>();
            CreateMap<PessoaFisica, RegistroSolicitacaoViewModel>();
            CreateMap<RegistroSolicitacaoViewModel, SolicitacaoItemRegistro>()
                .ForMember(x => x.SolicitacaoID, y => y.MapFrom(i => i.Solicitacao.SolicitacaoID));
            CreateMap<PessoaFisica, SelecaoTituloViewModel>();
            CreateMap<SelecaoTituloViewModel, Solicitacao>()
                .ForMember(x => x.Registros, opt =>
                {
                    opt.Condition(x => x.TitulosProfissional != null);
                    opt.MapFrom(x => (from y in x.TitulosProfissional
                                      select new SolicitacaoItemRegistro { TituloProfissionalID = y }).ToList());
                });
            CreateMap<ConsultaSolicitacaoViewModel, ConsultaSolicitacao>();
            CreateMap<ReenviarAnexoViewModel, Solicitacao>()
                .ForMember(x => x.SolicitacaoID, u => u.MapFrom(y => y.Solicitacao.SolicitacaoID));
            CreateMap<UsuarioLogado, ConsultaSolicitacaoViewModel>()
                .ForMember(x => x.Cpf, u => u.MapFrom(j => j.CPF));
            CreateMap<SolicitacaoPFViewModel, Solicitacao>()
                .ForMember(t => t.SolicitacaoID, op =>
                {
                    op.Condition(t => t.Solicitacao != null);
                    op.MapFrom(x => x.Solicitacao.SolicitacaoID);
                }).ForMember(t => t.Arts, op =>
                {
                    op.Condition(t => t.NumeroArt != null);
                    op.MapFrom(x => new List<SolicitacaoItemArt> { new SolicitacaoItemArt { NumeroArt = x.NumeroArt } });
                });
            CreateMap<Pessoa, ViewModel.Atendimento.Solicitacao.PJ.AnexoSolicitacaoViewModel>();
            CreateMap<PessoaJuridica, ViewModel.Atendimento.Solicitacao.PJ.AnexoSolicitacaoViewModel>();
            CreateMap<PessoaFisica, ViewModel.Atendimento.Solicitacao.PF.AnexoSolicitacaoViewModel>();
            CreateMap<Pessoa, FinalizarSolicitacaoViewModel>();

            CreateMap<FinalizarSolicitacaoViewModel, Solicitacao>()
                .ForMember(x => x.SolicitacaoMotivo, opt =>
                {
                    opt.Condition(x => !string.IsNullOrWhiteSpace(x.Motivo));
                    opt.MapFrom(x => new SolicitacaoMotivo { Motivo = x.Motivo });
                })

                .ForMember(t => t.SolicitacaoID, vm => vm.MapFrom(s => s.Solicitacao.SolicitacaoID));


            CreateMap<SolicitacaoServicoPJViewModel, SolicitacaoPessoaJuridica>();
            CreateMap<SolicitacaoPessoaJuridica, SolicitacaoServicoPJViewModel>();
            CreateMap<SolicitacaoServicoPJViewModel, Solicitacao>()
                .ForMember(x => x.SolicitacaoMotivo, opt =>
                {
                    opt.Condition(x => !string.IsNullOrWhiteSpace(x.Motivo));
                    opt.MapFrom(x => new SolicitacaoMotivo { Motivo = x.Motivo });
                });
            CreateMap<Solicitacao, SolicitacaoServicoPJViewModel>()
                .ForMember(c => c.NumeroEmpregados, opt =>
                {
                    opt.Condition(x => x.SolicitacaoPessoaJuridica != null);
                    opt.MapFrom(s => s.SolicitacaoPessoaJuridica.NumeroEmpregados);
                });
            CreateMap<SolicitacaoPessoaJuridicaItem, ProfissionalSolicitacaoServicoPJViewModel>()
                .ForMember(ps => ps.ProlaboreRemuneracao, vm => vm.MapFrom(sp => (sp.ProlaboreRemuneracao ?? 0).ToString("N2")))
                .ForMember(ps => ps.FormaContratacaoEmpresaEspecialValorID, vm =>
                {
                    vm.Condition(x => x.FormaContratacaoValorID.HasValue);
                    vm.MapFrom(sp => (EFormaContratacaoEmpresaEspecial)sp.FormaContratacaoValorID);
                })
                .ForMember(ps => ps.VincularSolicitacaoExcepcionalidade, vm => vm.MapFrom(sp => sp.SolicitacaoExcepcionalidadeID.HasValue));
            CreateMap<ProfissionalSolicitacaoServicoPJViewModel, SolicitacaoPessoaJuridicaItem>()
                .ForMember(ps => ps.ProlaboreRemuneracao, vm => vm.MapFrom(sp => Convert.ToDecimal(sp.ProlaboreRemuneracao)))
                .ForMember(ps => ps.FormaContratacaoValorID, vm =>
                {
                    vm.PreCondition(x => x.FormaContratacaoValorID.HasValue || x.FormaContratacaoEmpresaEspecialValorID.HasValue);
                    vm.MapFrom(sp => sp.FormaContratacaoValorID.HasValue ? sp.FormaContratacaoValorID : (EFormaContratacao)sp.FormaContratacaoEmpresaEspecialValorID);
                });
            CreateMap<SolicitacaoViewModel, Solicitacao>();
            CreateMap<Solicitacao, SolicitacaoViewModel>()
                .ForMember(t => t.NumeroProtocolo, op =>
                {
                    op.Condition(s => s.Protocolo != null);
                    op.MapFrom(s => s.Protocolo.NumeroProtocolo);
                })
                .ForMember(vm => vm.SolicitantePJ, p => p.MapFrom(x => x.Pessoa as PessoaJuridica))
                .ForMember(vm => vm.SolicitantePF, p => p.MapFrom(x => x.Pessoa as PessoaFisica))
                .ForMember(vm => vm.Solicitacao, p => p.MapFrom(x => x));
            CreateMap<ConferenciaViewModel, SolicitacaoItem>()
                .ForMember(t => t.AnexoValido, vm => vm.MapFrom(s => s.Valida));
            CreateMap<SolicitacaoItem, ConferenciaViewModel>()
                .ForMember(t => t.Valida, vm => vm.MapFrom(s => s.AnexoValido));
            CreateMap<Pessoa, SolicitantePJViewModel>()
                .ForMember(vm => vm.Cnpj, p => p.MapFrom(x => x.CpfCnpj));
            CreateMap<ArtPosterioriViewModel, SolicitacaoItemArt>();
            CreateMap<SolicitacaoItemArt, ArtPosterioriViewModel>();
            CreateMap<Solicitacao, SolicitacaoPFViewModel>()
                .ForMember(t => t.Itens, x => x.MapFrom(t => t.Arts))
                .ForMember(t => t.Solicitacao, x => x.MapFrom(t => t))
                .ForMember(t => t.Nome, x => x.MapFrom(t => t.Pessoa.Nome))
                .ForMember(t => t.Email, x => x.MapFrom(t => t.Pessoa.Email))
                .ForMember(t => t.CpfCnpj, x => x.MapFrom(t => t.Pessoa.CpfCnpj))
                .ForMember(t => t.NumeroArt, x =>
                {
                    x.PreCondition(t => t.Arts.Any());
                    x.MapFrom(t => t.Arts.First().NumeroArt);
                });
            CreateMap<SolicitacaoPFRegistroAPosterioriViewModel, Solicitacao>()
                  .ForMember(t => t.Arts, x => x.MapFrom(t => new List<SolicitacaoItemArt> { new SolicitacaoItemArt { ArtID = t.ArtID } }));

            #region Manutenção Montagem de Processo
            CreateMap<PesquisaMontagemProcessoViewModel, ConsultaSolicitacaoProcesso>();
            CreateMap<ProcessoPessoaFisica, MontagemPessoaFisicaViewModel>()
                .ForMember(t => t.ServicoID, x => x.MapFrom(t => t.Solicitacao.ServicoID))
                .ForMember(t => t.Titulos, op =>
                {
                    op.Condition(s => s.TitulosAtivos.Any());
                    op.MapFrom(s => from t in s.TitulosAtivos select Mapper.Map<TituloProcessoPessoaFisicaViewModel>(t));
                })
                .ForMember(t => t.Arts, op =>
                {
                    op.Condition(s => s.Arts.Any());
                    op.MapFrom(s => from a in s.Arts select Mapper.Map<ArtProcessoPessoaFisicaViewModel>(a));
                })
                .ForMember(t => t.ResponsabilidadesTecnicasExclusao, op =>
                {
                    op.Condition(s => s.ResponsabilidadesTecnicasExclusaoAtivas.Any());
                    op.MapFrom(s => Mapper.Map<List<ProcessoPFExclusaoResponsabilidadeViewModel>>(s.ResponsabilidadesTecnicasExclusaoAtivas));
                })
                .ForMember(t => t.NumeroRegistro, p => p.MapFrom(x => x.NumeroRegistro))
                .ForMember(t => t.UFRegistroID, p => p.MapFrom(x => x.UFRegistroID));
            CreateMap<MontagemPessoaFisicaViewModel, ProcessoPessoaFisica>()
                .ForMember(t => t.Titulos, op =>
                {
                    op.Condition(s => s.Titulos.Any());
                    op.MapFrom(s => from t in s.Titulos select Mapper.Map<TituloProcessoPessoaFisica>(t));
                })
                .ForMember(t => t.Arts, op =>
                {
                    op.Condition(s => s.Arts.Any());
                    op.MapFrom(s => from t in s.Arts select Mapper.Map<ArtProcessoPessoaFisica>(t));
                })
                .ForMember(t => t.ResponsabilidadesTecnicasExclusao, op =>
                {
                    op.Condition(s => s.ResponsabilidadesTecnicasExclusao.Any());
                    op.MapFrom(s => Mapper.Map<List<ProcessoPFExclusaoResponsabilidade>>(s.ResponsabilidadesTecnicasExclusao));
                })
                .ForMember(t => t.RegistroNacionalProfissional, p => p.MapFrom(x => x.RegistroNacionalProfissional))
                .ForMember(t => t.NumeroRegistro, p => p.MapFrom(x => x.NumeroRegistro))
                .ForMember(t => t.UFRegistroID, p => p.MapFrom(x => x.UFRegistroID));
            CreateMap<ProcessoPessoaJuridica, MontagemPessoaJuridicaViewModel>()
                  .ForMember(t => t.NumeroRegistro, p => p.MapFrom(x => x.NumeroRegistro))
                  .ForMember(t => t.UFRegistroID, p => p.MapFrom(x => x.UFRegistroID))
                  .ForMember(t => t.ResponsaveisTecnicoProcessoPessoaJuridica, p => p.MapFrom(x => x.ResponsaveisTecnicoProcessoPessoaJuridica));
            CreateMap<MontagemPessoaJuridicaViewModel, ProcessoPessoaJuridica>()
                  .ForMember(t => t.NumeroRegistro, p => p.MapFrom(x => x.NumeroRegistro))
                  .ForMember(t => t.UFRegistroID, p => p.MapFrom(x => x.UFRegistroID))
                  .ForMember(t => t.ResponsaveisTecnicoProcessoPessoaJuridica, op =>
                  {
                      op.Condition(s => s.ResponsaveisTecnicoProcessoPessoaJuridica.Any());
                      op.MapFrom(s => from t in s.ResponsaveisTecnicoProcessoPessoaJuridica select Mapper.Map<ResponsavelTecnicoProcessoPessoaJuridica>(t));
                  });
            CreateMap<TituloProcessoPessoaFisica, TituloProcessoPessoaFisicaViewModel>()
                  .ForMember(t => t.SolicitacaoItemRegistro, p => p.MapFrom(x => x.SolicitacaoItemRegistro))
                  .ForMember(t => t.InstituicaoDescricao, op =>
                  {
                      op.Condition(s => s.InstituicaoCurso != null);
                      op.MapFrom(s => s.InstituicaoCurso.InstituicaoCampus.Instituicao.Nome);
                  })
                  .ForMember(t => t.CampusDescricao, op =>
                  {
                      op.Condition(s => s.InstituicaoCurso != null);
                      op.MapFrom(s => s.InstituicaoCurso.InstituicaoCampus.Nome);
                  })
                  .ForMember(t => t.CursoDescricao, op =>
                  {
                      op.Condition(s => s.InstituicaoCurso != null);
                      op.MapFrom(s => s.InstituicaoCurso.Curso.Nome);
                  })
                  .ForMember(t => t.MunicipioDescricao, op =>
                  {
                      op.Condition(s => s.InstituicaoCurso != null);
                      op.MapFrom(s => s.InstituicaoCurso.InstituicaoCampus.Municipio.Nome + "/" + s.InstituicaoCurso.InstituicaoCampus.Municipio.UnidadeFederativa.UF);
                  })
                  .ForMember(t => t.TituloProfissionalDescricao, op =>
                  {
                      op.Condition(s => s.TituloProfissional != null);
                      op.MapFrom(s => s.TituloProfissional.TituloMasculino);
                  })
                  .ForMember(t => t.ModalidadeEnsinoDescricao, op =>
                  {
                      op.Condition(s => s.ModalidadeEnsinoValorID.HasValue);
                      op.MapFrom(s => s.ModalidadeEnsinoValorID.Descricao());
                  });
            CreateMap<TituloProcessoPessoaFisicaViewModel, TituloProcessoPessoaFisica>();
            CreateMap<ArtProcessoPessoaFisicaViewModel, ArtProcessoPessoaFisica>();
            CreateMap<ArtProcessoPessoaFisica, ArtProcessoPessoaFisicaViewModel>();
            CreateMap<ResponsavelTecnicoProcessoPessoaJuridicaViewModel, ResponsavelTecnicoProcessoPessoaJuridica>()
                .ForMember(ps => ps.ProlaboreRemuneracao, vm => vm.MapFrom(sp => Convert.ToDecimal(sp.ProlaboreRemuneracao)));
            CreateMap<ResponsavelTecnicoProcessoPessoaJuridica, ResponsavelTecnicoProcessoPessoaJuridicaViewModel>()
                .ForMember(ps => ps.ProlaboreRemuneracao, vm => vm.MapFrom(sp => (sp.ProlaboreRemuneracao ?? 0).ToString("N2")));
            CreateMap<InstanciasViewModel, Domain.Logic.Entities.Atendimento.Processo>()
                  .ForMember(p => p.AreasResponsaveis, o =>
                  {
                      o.Condition(x => x.AreasResponsaveisProcesso != null && x.AreasResponsaveisProcesso.Any());
                      o.MapFrom(x => x.AreasResponsaveisProcesso);
                  });
            CreateMap<TituloProcessoPessoaFisica, ModalInformacoesComplementaresTituloViewModel>()
                .ForMember(x => x.TituloProfissionalID, vw => vw.MapFrom(y => y.TituloProfissionalID))
                .ForMember(x => x.TituloProfissional, vw => vw.MapFrom(y => y.TituloProfissional))
                .ForMember(x => x.InstituicaoCursoID, vw => vw.MapFrom(y => y.InstituicaoCursoID))
                .ForMember(p => p.InstituicaoCampusID, o =>
                {
                    o.Condition(x => x.InstituicaoCursoID.HasValue);
                    o.MapFrom(x => x.InstituicaoCurso.InstituicaoCampusID);
                })
                .ForMember(p => p.CursoID, o =>
                {
                    o.Condition(x => x.InstituicaoCursoID.HasValue);
                    o.MapFrom(x => x.InstituicaoCurso.CursoID);
                })
                .ForMember(x => x.TipoRegistroPessoaFisicaValorID, vw => vw.MapFrom(y => y.TipoRegistroPessoaFisicaValorID))
                .ForMember(x => x.DataFim, vw => vw.MapFrom(y => y.DataFim))
                .ForMember(x => x.DataColacaoConclusao, vw => vw.MapFrom(y => y.DataColacaoConclusao))
                .ForMember(x => x.Atribuicao, vw => vw.MapFrom(y => y.Atribuicao))
                .ForMember(x => x.Restricao, vw => vw.MapFrom(y => y.Restricao))
                .ForMember(x => x.ServicoID, vw => vw.MapFrom(y => y.ProcessoPessoaFisica.Solicitacao.ServicoID));
            CreateMap<ModalInformacoesComplementaresTituloViewModel, TituloProcessoPessoaFisica>();
            CreateMap<ResponsavelTecnicoProcessoPessoaJuridica, ModalInformacoesComplementaresResponsavelTecnicoViewModel>()
                .ForMember(ps => ps.ProlaboreRemuneracao, vm => vm.MapFrom(sp => (sp.ProlaboreRemuneracao ?? 0).ToString("N2")))
                .ForMember(ps => ps.FormaContratacaoEmpresaEspecialValorID, vm => vm.MapFrom(sp => (EFormaContratacaoEmpresaEspecial)sp.FormaContratacaoValorID))
                .ForMember(ps => ps.VincularSolicitacaoExcepcionalidade, vm => vm.MapFrom(sp => sp.SolicitacaoExcepcionalidadeID.HasValue))
                .ForMember(x => x.TipoEmpresaValorID, vw => vw.MapFrom(y => (y.ProcessoPessoaJuridica.Solicitacao.Pessoa as PessoaJuridica).TipoEmpresaValorID))
                .ForMember(x => x.PessoaID, vw => vw.MapFrom(y => y.ProcessoPessoaJuridica.Solicitacao.PessoaID))
                .ForMember(x => x.ServicoID, vw => vw.MapFrom(y => y.ProcessoPessoaJuridica.Solicitacao.ServicoID));
            CreateMap<ModalInformacoesComplementaresResponsavelTecnicoViewModel, ResponsavelTecnicoProcessoPessoaJuridica>()
                .ForMember(ps => ps.ProlaboreRemuneracao, vm => vm.MapFrom(sp => Convert.ToDecimal(sp.ProlaboreRemuneracao)))
                .ForMember(ps => ps.FormaContratacaoValorID, vm => vm.MapFrom(sp => sp.FormaContratacaoValorID.HasValue ? sp.FormaContratacaoValorID : (EFormaContratacao)sp.FormaContratacaoEmpresaEspecialValorID)); ;
            #endregion
            CreateMap<UsuarioLogado, ConsultaCertidaoPFViewModel>()
                .ForMember(t => t.CpfCnpj, vm => vm.MapFrom(s => s.CPF))
                .ForMember(t => t.ProfissionalPessoaID, vm => vm.MapFrom(s => s.PessoaID));
            CreateMap<ConsultaCertidaoPFViewModel, ProfissionalSistema>();
            CreateMap<ConsultaCertidaoPFViewModel, CertidaoPessoaFisica>()
                .ForMember(t => t.DataCadastro, vm => vm.MapFrom(s => s.DataInicio))
                .ForMember(t => t.DataValidade, vm => vm.MapFrom(s => s.DataFinal))
                .ForMember(vm => vm.ProfissionalSistema, p => p.MapFrom(x => Mapper.Map<ProfissionalSistema>(x)));
            CreateMap<UsuarioLogado, NovaCertidaoPFViewModel>()
                .ForMember(t => t.CpfCnpj, vm => vm.MapFrom(s => s.CPF))
                .ForMember(t => t.EhProfissional, vm => vm.MapFrom(u => !string.IsNullOrEmpty(u.RegistroProfissional)));
            CreateMap<ProfissionalSistemaViewModel, NovaCertidaoPFViewModel>();
            CreateMap<NovaCertidaoPFViewModel, CertidaoPessoaFisica>()
                .ForMember(t => t.ProfissionalPessoaID, vm => vm.MapFrom(s => s.PessoaID))
                .ForMember(t => t.TipoCertidaoPFValorID, vm => vm.MapFrom(s => (ETipoCertidaoPF)s.TipoCertidaoPFValorID))
                .ForMember(x => x.Cats, y =>
                {
                    y.PreCondition(z => z.TipoCertidaoPFValorID == ETipoCertidaoPFConsulta.Acervo_Técnico_sem_registro);
                    y.MapFrom(z => z.AtrtsSelecionadas.Select(x => new CertidaoAcervoTecnico { ArtID = x.ArtID,OrigemArtValorID = x.OrigemArtValorID}));
                });
            CreateMap<EmpresaSistema, ConsultaCertidaoPJViewModel>()
                .ForMember(t => t.EmpresaPessoaID, vm => vm.MapFrom(s => s.PessoaID));
            CreateMap<ConsultaCertidaoPJViewModel, EmpresaSistema>();
            CreateMap<ConsultaCertidaoPJViewModel, CertidaoPessoaJuridica>()
                .ForMember(t => t.DataCadastro, vm => vm.MapFrom(s => s.DataInicio))
                .ForMember(t => t.DataValidade, vm => vm.MapFrom(s => s.DataFinal))
                .ForMember(vm => vm.EmpresaSistema, p => p.MapFrom(x => Mapper.Map<EmpresaSistema>(x)));
            CreateMap<EmpresaSistema, NovaCertidaoPJViewModel>()
                .ForMember(t => t.Cnpj, vm => vm.MapFrom(s => s.CpfCnpj));
            CreateMap<ConsultaPublicaCertidaoViewModel, CertidaoPessoaJuridica>()
                .ForMember(t => t.Numero, vm => vm.MapFrom(s => s.CodigoControleCertidao));
            CreateMap<ConsultaPublicaCertidaoViewModel, CertidaoPessoaFisica>()
                .ForMember(t => t.Numero, vm => vm.MapFrom(s => s.CodigoControleCertidao));
            //CreateMap<ConsultaCarteiraProfissionalSistemaViewModel, ConsultaCarteiraProfissionalSistema>()
            //    .ForMember(x => x.Situacao, opt =>
            //    {
            //        opt.Condition(x => !string.IsNullOrWhiteSpace(x.Situacao));
            //        opt.MapFrom(x => x.Situacao.Split(',').Select(y => (ETipoCarteiraProfissional)y.StrToInt32()));
            //    });

            CreateMap<CarteiraProfissionalSistema, VisualizarCarteiraProfissionalSistemaViewModel>();
            CreateMap<CarteiraProfissionalSistema, CarteiraProfissionalSistemaViewModel>();
            CreateMap<CarteiraProfissionalSistemaViewModel, CarteiraProfissionalSistema>();
            CreateMap<SolicitacaoItem, SolicitacaoItemViewModel>();
            CreateMap<SolicitacaoItemViewModel, SolicitacaoItem>();
            CreateMap<CertidaoPessoaFisica, ResultadoConsultaCertidaoPessoaFisicaViewModel>()
                .ForMember(x => x.CpfProfissional, y => y.MapFrom(z => z.ProfissionalSistema.CpfCnpj))
                .ForMember(x => x.NomeProfissional, y => y.MapFrom(z => z.ProfissionalSistema.Nome))
                .ForMember(x => x.Numero, y => y.MapFrom(z => z.Numero.ToString()))
                .ForMember(x => x.PermiteImpressaoRegistroDesatualizada, y => y.MapFrom(z => z.PermiteImpressaoRegistroDesatualizada()))
                .ForMember(x => x.PodeSubstituir, y => y.MapFrom(z => z.PodeSubstituir()))
                .ForMember(x => x.PodeEnviarEmailCat, y => y.MapFrom(z => z.PodeEnviarEmailCat()))
                .ForMember(x => x.NumeroProtocoloFormatado, y =>
                {
                    y.PreCondition(z => z.ProcessoID.HasValue);
                    y.MapFrom(z => z.Processo.Solicitacao.Protocolo.ProtocoloFormatado);
                })
                .ForMember(x => x.ArquivoID, y =>
                {
                    y.PreCondition(z => z.SumarioAnexoID.HasValue);
                    y.MapFrom(z => z.Sumario.ArquivoID);
                })
                .ForMember(x => x.CertidaoPessoaFisicaSubstitutaID, y =>
                {
                    y.PreCondition(z => z.CertidoesSubstitutas.Any());
                    y.MapFrom(z => z.CertidoesSubstitutas.Last().CertidaoPessoaFisicaID);
                })
                .ForMember(x => x.TituloFinanceiroFoiPago, y =>
                {
                    y.PreCondition(z => z.ProcessoID.HasValue && z.Processo.Solicitacao.Titulos.Any(t => t.SituacaoValorID == ESituacaoTitulo.ATIVO));
                    y.MapFrom(z => z.Processo.Solicitacao.Titulos.Where(t => t.SituacaoValorID == ESituacaoTitulo.ATIVO).All(x => x.Saldo <= 0));
                });

            CreateMap<CertidaoPessoaFisica, CertidaoPessoaFisicaViewModel>()
                .ForMember(x => x.ArquivoID, y =>
                {
                    y.PreCondition(z => z.SumarioAnexoID.HasValue);
                    y.MapFrom(z => z.Sumario.ArquivoID);
                });
            CreateMap<CertidaoAcervoTecnico, CertidaoAcervoTecnicoViewModel>();


            CreateMap<ArtSistemaLegado,NovaCertidaoCatArtViewModel>()
                .ForMember(x => x.Numero, y => y.MapFrom(z => z.ObterNumeroParaEmissaoDeCAT()))
                .ForMember(x => x.Contratante, y => y.MapFrom(z => z.TipoArtValorID == ETipoArt.MULTIPLA_MENSAL ? "Multiplos" : $"{z.CpfCnpjContratante.FormatarIeCpfCnpj()} - {z.Contratante}"))
                .ForMember(x => x.Endereco, y => y.MapFrom(z => z.LogradouroObra + ", " + z.BairroObra + " - " + z.CepObra));

            CreateMap<Domain.Logic.Entities.Art.Art, NovaCertidaoCatArtViewModel>()
                .ForMember(x => x.Contratante, y => y.MapFrom(z => z.TipoArtValorID == ETipoArt.MULTIPLA_MENSAL ? "Multiplos" : string.Join(", ", z.Contratantes.Select(c => $"{c.CpfCnpjContratante.FormatarIeCpfCnpj()} - {c.NomeContratante}"))))
                .ForMember(x => x.Endereco, y => y.MapFrom(z => z.TipoArtValorID == ETipoArt.MULTIPLA_MENSAL ? "Multiplos" : string.Join(" - ", z.Contratantes.Select(end => $"{end.EnderecoArt.Logradouro} {end.EnderecoArt.Numero}, {end.EnderecoArt.Bairro} {end.EnderecoArt.Municipio.Nome} / {end.EnderecoArt.Municipio.UnidadeFederativa.UF}"))));
            CreateMap<CertidaoComRegistroAtestadoPFViewModel, CertidaoPessoaFisica>();
            CreateMap<CertidaoPessoaFisica, CertidaoComRegistroAtestadoPFViewModel>()
                .ForMember(x => x.CpfCnpj, y => y.MapFrom(z => z.ProfissionalSistema.CpfCnpj))
                .ForMember(x => x.PessoaID, y => y.MapFrom(z => z.ProfissionalPessoaID))
                .ForMember(x => x.Email, y => y.MapFrom(z => z.ProfissionalSistema.Email))
                .ForMember(x => x.NumeroProtocoloFormatado, y =>
                {
                    y.MapFrom(z => z.ProcessoID.HasValue);
                    y.MapFrom(z => z.Processo.Solicitacao.Protocolo.ProtocoloFormatado);
                });


            CreateMap<CertidaoPessoaFisica, InformarDocumentoAtestadoCATViewModel>()
                .ForMember(x => x.PessoaID, y => y.MapFrom(z => z.ProfissionalPessoaID))
                .ForMember(x => x.Email, y => y.MapFrom(z => z.ProfissionalSistema.Email))
                .ForMember(x => x.NumeroProtocoloFormatado, y =>
                {
                    y.PreCondition(z => z.ProcessoID.HasValue);
                    y.MapFrom(z => z.Processo.Solicitacao.Protocolo.ProtocoloFormatado);
                })
                .ForMember(x => x.ProcessoAdministrativoID, y =>
                {
                    y.PreCondition(z => z.ProcessoID.HasValue);
                    y.MapFrom(z => z.Processo.ProcessoAdministrativoID);
                })
                .ForMember(x => x.DocumentosValidosParaGeracao, y =>
                {
                    y.PreCondition(z => z.Processo.ProcessoAdministrativoID.HasValue);
                    y.MapFrom(z => z.Processo.ProcessoAdministrativo.ObterDocumentosValidosParaMergePDF());
                });

            CreateMap<CertidaoPessoaFisica, ImprimirCertidaoComRegistroAtestadoViewModel>()
                .ForMember(x => x.PessoaID, y => y.MapFrom(z => z.ProfissionalPessoaID))
                .ForMember(x => x.Email, y => y.MapFrom(z => z.ProfissionalSistema.Email))
                .ForMember(x => x.NumeroProtocoloFormatado, y =>
                {
                    y.PreCondition(z => z.ProcessoID.HasValue);
                    y.MapFrom(z => z.Processo.Solicitacao.Protocolo.ProtocoloFormatado);
                }).ForMember(x => x.ArquivoID, y =>
                {
                    y.PreCondition(z => z.SumarioAnexoID.HasValue);
                    y.MapFrom(z => z.Sumario.ArquivoID);
                });


            CreateMap<CertidaoPessoaJuridica, ResultadoConsultaCertidaoPJViewModel>()
                .ForMember(x => x.Cnpj, y => y.MapFrom(z => z.EmpresaSistema.CpfCnpj))
                .ForMember(x => x.PodeImprimir, y => y.MapFrom(z => z.PodeImprimir()))
                .ForMember(x => x.PodeImprimirDesatualizadaOuVencida, y => y.MapFrom(z => z.PodeImprimirDesatualizadaOuVencida()))
                .ForMember(x => x.NumeroProtocolo, y =>
                {
                    y.PreCondition(z => z.ProcessoID.HasValue);
                    y.MapFrom(z => z.Processo.Solicitacao.Protocolo.ProtocoloFormatado);
                });
            CreateMap<CertidaoPessoaJuridicaAtividadeEconomica, CertidaoPessoaJuridicaAtividadeEconomicaViewModel>()
                .ForMember(x => x.Denominacao, y => y.MapFrom(z => z.Cnae.Denominacao));
            CreateMap<CertidaoPessoaJuridica, ResultadoConsultaPublicaCertidaoPJViewModel>()
                .ForMember(x => x.Cnpj, y => y.MapFrom(z => z.EmpresaSistema.CpfCnpj))
                .ForMember(x => x.NumeroProtocolo, y =>
                {
                    y.PreCondition(z => z.ProcessoID.HasValue);
                    y.MapFrom(z => z.Processo.Solicitacao.Protocolo.ProtocoloFormatado);
                })
                .ForMember(x => x.AtividadesEconomicas, y =>
                {
                    y.PreCondition(z => z.AtividadesEconomicas.Any());
                    y.MapFrom(z => z.AtividadesEconomicas);
                });
            CreateMap<CertidaoPessoaJuridica, ImprimirCertidaoPJViewModel>();
            CreateMap<SolicitacaoPFExclusaoResponsabilidade, ExclusaoResponsabilidadeTecnicaPFViewModel>()
                .ForMember(x => x.EmpresaPessoaID, y => y.MapFrom(z => z.EmpresaSistemaID))
                .ForMember(x => x.NumeroART, y => y.MapFrom(z => z.NumeroArt));
            CreateMap<Solicitacao, ExclusaoResponsabilidadeTecnicaPFViewModel>()
                .ForMember(x => x.CpfCnpj, y => y.MapFrom(z => z.Pessoa.CpfCnpj))
                .ForMember(x => x.Nome, y => y.MapFrom(z => z.Pessoa.Nome))
                .ForMember(x => x.Email, y => y.MapFrom(z => z.Pessoa.Email))
                .ForMember(x => x.ResponsabilidadeTecnicas, y => y.MapFrom(z => (z.Pessoa as ProfissionalSistema).EmpresasValidas.ToList()))
                .ForMember(x => x.ResponsabilidadeTecnicasExclusao, y => y.MapFrom(z => z.ResponsabilidadesTecnicasExclusaoAtivas));
            CreateMap<ProcessoPFExclusaoResponsabilidadeViewModel, ProcessoPFExclusaoResponsabilidade>();
            CreateMap<ProcessoPFExclusaoResponsabilidade, ProcessoPFExclusaoResponsabilidadeViewModel>();
            CreateMap<Domain.Logic.Entities.Atendimento.Processo, ResultadoConsultaCarteiraProfissionalSistemaViewModel>()
                .ForMember(x => x.PessoaID, y =>
                {
                    y.PreCondition(z => z.Solicitacao != null);
                    y.MapFrom(z => z.Solicitacao.PessoaID);
                })
                .ForMember(x => x.NumeroProtocoloFormatado, y =>
                {
                    y.PreCondition(z => z.Solicitacao?.Protocolo != null);
                    y.MapFrom(z => z.Solicitacao.Protocolo.ProtocoloFormatado);
                })
                .ForMember(x => x.ProfissionalSistema, y =>
                {
                    y.PreCondition(z => z.Solicitacao?.Pessoa != null);
                    y.MapFrom(z => $"{z.Solicitacao.Pessoa.CpfCnpj.FormatarCPF()} - {z.Solicitacao.Pessoa.Nome}");
                })
                .ForMember(x => x.Servico, y =>
                {
                    y.PreCondition(z => z.Solicitacao?.Servico != null);
                    y.MapFrom(z => z.Solicitacao.Servico.ToString());
                })
                .ForMember(x => x.DataCadastroProtocolo, y =>
                {
                    y.PreCondition(z => z.Solicitacao?.Protocolo != null);
                    y.MapFrom(z => z.Solicitacao.Protocolo.DataCadastro);
                })
                .ForMember(x => x.DataConfeccao, y =>
                {
                    y.PreCondition(z => z.CarteiraProfissionalSistema != null);
                    y.MapFrom(z => z.CarteiraProfissionalSistema.DataConfeccao);
                })
                .ForMember(x => x.DataEnvioInspetoria, y =>
                {
                    y.PreCondition(z => z.CarteiraProfissionalSistema != null);
                    y.MapFrom(z => z.CarteiraProfissionalSistema.DataEnvioInspetoria);
                })
                .ForMember(x => x.DataEntrega, y =>
                {
                    y.PreCondition(z => z.CarteiraProfissionalSistema != null);
                    y.MapFrom(z => z.CarteiraProfissionalSistema.DataEntrega);
                })
                .ForMember(x => x.DataDevolucao, y =>
                {
                    y.PreCondition(z => z.CarteiraProfissionalSistema != null);
                    y.MapFrom(z => z.CarteiraProfissionalSistema.DataDevolucao);
                })
                .ForMember(x => x.MunicipioInspetoria, y =>
                {
                    y.PreCondition(z => z.CarteiraProfissionalSistema?.MunicipioInspetoria != null);
                    y.MapFrom(z => z.CarteiraProfissionalSistema.MunicipioInspetoria.ToString());
                });
        }
    }
}