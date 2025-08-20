namespace Application.AutoMapper
{
    using Commons.Util;
    using Domain.Logic.Entities.Cadastro.PF.Profissional;
    using Domain.Logic.Entities.Receituario;
    using Domain.Logic.Entities.Receituario.Credenciamento;
    using Domain.Logic.Entities.Receituario.Externa;
    using global::AutoMapper;
    using System.Collections.Generic;
    using System.Linq;
    using ViewModel.Receituario;
    using ViewModel.Receituario.BlocoReceitaAgronomica;
    using ViewModel.Receituario.Credencimamento;
    using ViewModel.Receituario.Credencimamento.Manutencao;
    using ViewModel.Receituario.Credencimamento.Visualizar;
    using ViewModel.Receituario.Credencimamento.VisualizarProfissional;
    using ViewModel.Receituario.Diagnostico;
    using ViewModel.Receituario.Externa;
    using ViewModel.Receituario.Externa.Manutencao;
    using ViewModel.Receituario.Externa.Visualizar;
    using ViewModel.Receituario.Manutencao;
    using ViewModel.Receituario.Produto;
    using ViewModel.Receituario.Visualizar;
    using static System.DateTime;
    public class ReceituarioMapper : Profile
    {
        public ReceituarioMapper()
        {
            CreateMap<PesquisaReceitaAgronomicaViewModel, ProfissionalSistema>()
                .ForMember(x => x.CpfCnpj, y => y.MapFrom(h => h.CpfProfissional.RemoveMascara()))
                .ForMember(x => x.Nome, y => y.MapFrom(h => h.NomeProfissional));
            CreateMap<PesquisaReceitaAgronomicaViewModel, ReceitaAgronomicaProdutor>();
            CreateMap<PesquisaReceitaAgronomicaViewModel, ReceitaAgronomica>()
                .ForMember(x => x.ReceitaAgronomicaProdutor, opt => opt.MapFrom(x => Mapper.Map<ReceitaAgronomicaProdutor>(x)))
                .ForMember(x => x.ProfissionalSistema, opt => opt.MapFrom(x => Mapper.Map<ProfissionalSistema>(x)))
                .ForMember(x => x.NumeroReceita, y => y.MapFrom(h => h.NumeroReceita.RemoveMascara()));

            CreateMap<ReceitaAgronomica, ProdutorReceitaAgronomicaViewModel>()
                .ForMember(p => p.Saldo, o =>
                {
                    o.PreCondition(x => x.ProfissionalSistema != null);
                    o.MapFrom(x =>  x.ProfissionalSistema.ObterSaldoAtualRA());
                })
                .ForMember(p => p.QuantidadeUtilizada, o =>
                {
                    o.PreCondition(x => x.ProfissionalSistema != null);
                    o.MapFrom(x => x.ProfissionalSistema.ObterQuantidadeUtilizadaRA());
                })
                .ForMember(p => p.Nome, o =>
                {
                    o.PreCondition(x => x.ReceitaAgronomicaProdutor != null);
                    o.MapFrom(x => x.ReceitaAgronomicaProdutor.Nome);
                })
                .ForMember(p => p.Propriedade, o =>
                {
                    o.PreCondition(x => x.ReceitaAgronomicaProdutor != null);
                    o.MapFrom(x => x.ReceitaAgronomicaProdutor.Propriedade);
                })
                .ForMember(p => p.CpfCnpj, o =>
                {
                    o.PreCondition(x => x.ReceitaAgronomicaProdutor != null);
                    o.MapFrom(x => x.ReceitaAgronomicaProdutor.CpfCnpj);
                })
                .ForMember(p => p.Localizacao, o =>
                {
                    o.PreCondition(x => x.ReceitaAgronomicaProdutor != null);
                    o.MapFrom(x => x.ReceitaAgronomicaProdutor.Localizacao);
                })
                .ForMember(p => p.MunicipioID, o =>
                {
                    o.PreCondition(x => x.ReceitaAgronomicaProdutor != null);
                    o.MapFrom(x => x.ReceitaAgronomicaProdutor.MunicipioID);
                })
                .ForMember(p => p.InscricaoEstadual, o =>
                {
                    o.PreCondition(x => x.ReceitaAgronomicaProdutor != null);
                    o.MapFrom(x => x.ReceitaAgronomicaProdutor.InscricaoEstadual);
                });

            CreateMap<ReceitaAgronomicaProdutor, ProdutorReceitaAgronomicaViewModel>()
                .ForMember(x => x.CodigoCulturaIagroID, y => y.MapFrom(h => h.ReceitaAgronomica.CodigoCulturaIagroID))
                .ForMember(x => x.CulturaIDIAGRO, y => y.MapFrom(h => h.ReceitaAgronomica.CulturaIDIAGRO))
                .ForMember(x => x.CulturaDescricao, y => y.MapFrom(h => h.ReceitaAgronomica.CulturaDescricao));
            CreateMap<ProdutorReceitaAgronomicaViewModel, ReceitaAgronomicaProdutor>()
                .ForMember(x => x.CpfCnpj, y => y.MapFrom(h => h.CpfCnpj.RemoveMascara()));
            CreateMap<ProdutorReceitaAgronomicaViewModel, ReceitaAgronomica>()
                .ForMember(x => x.ReceitaAgronomicaProdutor, opt => opt.MapFrom(x => Mapper.Map<ReceitaAgronomicaProdutor>(x)));
            CreateMap<RecomendacaoTecnicaViewModel, ReceitaAgronomicaRecomendacaoTecnica>()
                .ForMember(x => x.ReceitaAgronomicaID, y => y.MapFrom(h => h.ReceitaID));

            CreateMap<ReceitaAgronomica, RecomendacaoReceitaAgronomicaViewModel>()
                .ForMember(p => p.Saldo, o =>
                {
                    o.PreCondition(x => x.ProfissionalSistema != null);
                    o.MapFrom(x => x.ProfissionalSistema.ObterSaldoAtualRA());
                })
                .ForMember(p => p.QuantidadeUtilizada, o =>
                {
                    o.PreCondition(x => x.ProfissionalSistema != null);
                    o.MapFrom(x => x.ProfissionalSistema.ObterQuantidadeUtilizadaRA());
                })
                .ForMember(p => p.CpfCnpj, o =>
                {
                    o.Condition(x => x.ReceitaAgronomicaProdutor != null);
                    o.MapFrom(x => x.ReceitaAgronomicaProdutor.CpfCnpj);
                })
                .ForMember(p => p.Nome, o =>
                {
                    o.Condition(x => x.ReceitaAgronomicaProdutor != null);
                    o.MapFrom(x => x.ReceitaAgronomicaProdutor.Nome);
                });


            CreateMap<RecomendacaoReceitaAgronomicaViewModel, ReceitaAgronomica>();
            CreateMap<PesquisaDiagnosticoViewModel, Diagnostico>();
            CreateMap<Diagnostico, PesquisaDiagnosticoViewModel>();
            CreateMap<DiagnosticoViewModel, Diagnostico>();
            CreateMap<Diagnostico, DiagnosticoViewModel>();
            CreateMap<PesquisaProdutoComercialViewModel, ProdutoComercial>();
            CreateMap<ProdutoComercial, PesquisaProdutoComercialViewModel>();
            CreateMap<ProdutoComercialViewModel, ProdutoComercial>()
                .ForMember(x => x.Nome, y => y.MapFrom(h => h.Nome.ToUpper()))
                .ForMember(p => p.ClasseAgronomicas, o =>
                {
                    o.Condition(x => x.CodigosClasseIagroID != null);
                    o.MapFrom(x => (from y in x.CodigosClasseIagroID select new ClasseAgronomica { CodigoClasseIagroID = y }).ToList());
                })
                .ForMember(p => p.Unidades, o =>
                {
                    o.Condition(x => x.UnidadesMedidaID != null);
                    o.MapFrom(x => (from y in x.UnidadesMedidaID select new UnidadeMedidaAgrotoxico { CodigoUnidadeMedidaIagroID = y }).ToList());
                });
            CreateMap<ProdutoComercial, ProdutoComercialViewModel>()
                .ForMember(x => x.UnidadesMedidaID, vw => vw.MapFrom(y => y.Unidades.Select(t => t.CodigoUnidadeMedidaIagroID).ToList()))
                .ForMember(x => x.CodigosClasseIagroID, vw => vw.MapFrom(y => y.ClasseAgronomicas.Select(t => t.CodigoClasseIagroID).ToList()))
                .ForMember(x => x.Unidades, vm => vm.Ignore());
            CreateMap<ProdutoCulturaDiagnosticoViewModel, ProdutoCulturaDiagnostico>();
            CreateMap<BlocoReceitaAgronomica, InserirBlocoReceitaAgronomicaViewModel>()
                .ForMember(x => x.ProfissionalSistemaID, mp => mp.MapFrom(y => y.ProfissionalID));
            CreateMap<InserirBlocoReceitaAgronomicaViewModel, BlocoReceitaAgronomica>()
                .ForMember(x => x.ProfissionalID, mp => mp.MapFrom(y => y.ProfissionalSistemaID));
            CreateMap<CancelarReceitaAgronomicaViewModel, ReceitaAgronomica>();
            CreateMap<ReceitaAgronomica, CancelarReceitaAgronomicaViewModel>();
            CreateMap<CancelarReceitaAgronomicaViewModel, PesquisaReceitaAgronomicaViewModel>();
            CreateMap<ReceitaAgronomicaRecomendacaoTecnica, VisualizarReceitaAgronomicaRecomendacaoTecnicaViewModel>()
                .ForMember(x => x.DiagnosticoDescricao, mp => mp.MapFrom(y => y.CodigoDiagnosticoIagroID.HasValue ? y.Diagnostico.Nome : y.DiagnosticoDescricao))
                .ForMember(x => x.ProdutoDescricao, mp => mp.MapFrom(y => y.CodigoProdutoIagroID.HasValue ? y.ProdutoComercial.Nome : y.ProdutoDescricao))
                .ForMember(x => x.ClasseAgronomicaDescricao, mp => mp.MapFrom(y => y.CodigoClasseIagroID.HasValue ? y.ClasseAgronomica.Nome : y.ClasseAgronomicaDescricao))
                .ForMember(x => x.ClasseToxicologicaDescricao, mp => mp.MapFrom(y => y.CodigoClasseToxicologicaIagroID.HasValue ? y.ClasseToxicologica.Nome : y.ClasseToxicologicaDescricao))
                .ForMember(x => x.ModalidadeDescricao, mp => mp.MapFrom(y => y.ModalidadeAplicacaoID.HasValue ? y.ModalidadeAplicacao.Descricao : y.ModalidadeDescricao));
            CreateMap<ReceitaAgronomica, VisualizarReceitaAgronomicaViewModel>()
                .ForMember(p => p.Saldo, o =>
                {
                    o.PreCondition(x => x.ProfissionalSistema != null);
                    o.MapFrom(x => x.ProfissionalSistema.ObterSaldoAtualRA());
                })
                .ForMember(p => p.QuantidadeUtilizada, o =>
                {
                    o.PreCondition(x => x.ProfissionalSistema != null);
                    o.MapFrom(x => x.ProfissionalSistema.ObterQuantidadeUtilizadaRA());
                })
                .ForMember(x => x.NumeroArt, y =>
                {
                    y.PreCondition(z => z.Art != null);
                    y.MapFrom(z => z.Art.NumeroArtFormatado);
                })
                .ForMember(x => x.NumeroRegistro, mp => mp.MapFrom(y => y.ProfissionalSistema.NumeroRegistro))
                .ForMember(x => x.NumeroVisto, mp => mp.MapFrom(y => y.ProfissionalSistema.NumeroVisto))
                .ForMember(x => x.RegistroNacionalProfissional, mp => mp.MapFrom(y => y.ProfissionalSistema.RegistroNacionalProfissional))
                .ForMember(x => x.UFRegistroID, mp => mp.MapFrom(y => y.ProfissionalSistema.UFRegistroID))
                .ForMember(x => x.NomeProfissional, mp => mp.MapFrom(y => y.ProfissionalSistema.Nome))
                .ForMember(x => x.CpfProfissional, mp => mp.MapFrom(y => y.ProfissionalSistema.Cpf))
                .ForMember(x => x.NomeProdutor, mp => mp.MapFrom(y => y.ReceitaAgronomicaProdutor.Nome))
                .ForMember(x => x.CpfCnpjProdutor, mp => mp.MapFrom(y => y.ReceitaAgronomicaProdutor.CpfCnpj))
                .ForMember(x => x.Propriedade, mp => mp.MapFrom(y => y.ReceitaAgronomicaProdutor.Propriedade))
                .ForMember(x => x.Localizacao, mp => mp.MapFrom(y => y.ReceitaAgronomicaProdutor.Localizacao))
                .ForMember(x => x.MunicipioProdutor, mp => mp.MapFrom(y => y.ReceitaAgronomicaProdutor.Municipio.Nome))
                .ForMember(x => x.InscricaoEstadual, mp => mp.MapFrom(y => y.ReceitaAgronomicaProdutor.InscricaoEstadual))
                .ForMember(x => x.CulturaDescricao, mp => mp.MapFrom(y => y.CodigoCulturaIagroID.HasValue ? y.Cultura.Nome : y.CulturaDescricao))
                
                .ForMember(x => x.RecomendacoesTecnicas, mp => mp.MapFrom(y => Mapper.Map<List<VisualizarReceitaAgronomicaRecomendacaoTecnicaViewModel>>(y.RecomendacoesTecnicas)));
            CreateMap<ReceitaAgroCredenciamento, ResultadoConsultaReceitaAgroCredenciamentoViewModel>()
                .ForMember(x => x.Nome, y =>
                {
                    y.Condition(z => z.UsuarioWbs.Pessoa != null);
                    y.MapFrom(z => z.UsuarioWbs.Pessoa.Nome);
                })
                .ForMember(x => x.CpfCnpj, y => y.MapFrom(z => z.UsuarioWbs.CpfCnpj));
            CreateMap<ReceitaAgroCredenciamento, VisualizarReceitaAgroCredenciamentoViewModel>()
                .ForMember(x => x.CpfCnpj, y =>
                {
                    y.Condition(z => z.UsuarioWbs != null);
                    y.MapFrom(z => z.UsuarioWbs.CpfCnpj);
                })
                .ForMember(x => x.ChaveAcesso, y =>
                {
                    y.Condition(z => z.UsuarioWbs != null);
                    y.MapFrom(z => z.UsuarioWbs.ChaveAcesso.ToString().ToUpper());
                })
                .ForMember(x => x.Nome, y =>
                {
                    y.Condition(z => z.UsuarioWbs?.Pessoa != null);
                    y.MapFrom(z => z.UsuarioWbs.Pessoa.Nome);
                })
                .ForMember(x => x.UsuarioCadastroNome, y =>
                {
                    y.Condition(z => z.UsuarioCadastro != null);
                    y.MapFrom(z => z.UsuarioCadastro.Nome);
                })
                .ForMember(x => x.UsuarioAtualizacaoNome, y =>
                {
                    y.Condition(z => z.UsuarioAtualizacao != null);
                    y.MapFrom(z => z.UsuarioAtualizacao.Nome);
                });
            CreateMap<ReceitaAgroCredenciamentoProfissional, VisualizarReceitaAgroCredenciamentoProfissionalViewModel>()
                .ForMember(x => x.ProfissionalSistemaNome, y => y.MapFrom(z => z.ProfissionalSistema.Nome))
                .ForMember(x => x.UsuarioCadastroNome, y => y.MapFrom(z => z.UsuarioCadastro.Nome))
                .ForMember(x => x.UsuarioCancelamentoNome, y =>
                {
                    y.Condition(z => z.UsuarioCancelamento != null);
                    y.MapFrom(z => z.UsuarioCancelamento.Nome);
                });
            CreateMap<VincularProfissionalReceitaAgroCredenciamentoViewModel, ReceitaAgroCredenciamentoProfissional>();
            CreateMap<ReceitaAgroCredenciamentoProfissional, VisualizarCredenciamentoProfissionalViewModel>()
                .ForMember(x => x.NomeInteressado, y => y.MapFrom(z => z.ReceitaAgroCredenciamento.UsuarioWbs.Pessoa.Nome))
                .ForMember(x => x.CnpjInteressado, y => y.MapFrom(z => z.ReceitaAgroCredenciamento.UsuarioWbs.Pessoa.CpfCnpj))
                .ForMember(x => x.UsuarioCadastroNome, y => y.MapFrom(z => z.UsuarioCadastro.Nome))
                .ForMember(x => x.UsuarioCancelamentoNome, y =>
                {
                    y.Condition(z => z.UsuarioCancelamento != null);
                    y.MapFrom(z => z.UsuarioCancelamento.Nome);
                });
            CreateMap<ReceitaAgroExternaRecebimentoViewModel, ReceitaAgroExterna>()
                .ForMember(x => x.DataEmissao, y =>
                {
                    y.Condition(z => z.DataEmissao.IsDateTime());
                    y.MapFrom(z => z.DataEmissao.StrToDateTimeNull() ?? MinValue);
                });
            CreateMap<ReceitaAgroExternaRecomendacaoTecnicaRecebimentoViewModel, ReceitaAgroExternaRecomendacaoTecnica>();
            CreateMap<Mensagem, RetornoReceitaAgroExternaMensagemViewModel>()
                .ForMember(x => x.Codigo, y => y.MapFrom(z => z.CodigoMensagem))
                .ForMember(x => x.Mensagem, y => y.MapFrom(z => z.Texto));
            CreateMap<ReceitaAgroExterna, RetornoReceitaAgroExternaViewModel>()
                .ForMember(x => x.Situacao, y => y.MapFrom(z => z.EhValido ? z.SituacaoValorID.Descricao() : string.Empty))
                .ForMember(x => x.Status, y => y.MapFrom(z => z.EhValido ? ETipoMensagem.SUCESSO.Descricao() : ETipoMensagem.ERRO_DE_VALIDAÇÃO.Descricao()))
                .ForMember(x => x.Mensagens, y =>
                {
                    y.Condition(z => !z.EhValido);
                    y.MapFrom(z => Mapper.Map<List<RetornoReceitaAgroExternaMensagemViewModel>>(z.ObterMensagens()));
                });
            CreateMap<ReceitaAgroExternaRecomendacaoTecnicaRecebimentoViewModel, ReceitaAgroExternaRecomendacaoTecnicaRecebimentoViewModel>();
            CreateMap<ReceitaAgroExternaRecebimentoViewModel, ReceitaAgroExternaRecebimentoViewModel>();
            CreateMap<ReceitaAgroExterna, ResultadoConsultaReceitaAgroExternaViewModel>()
                .ForMember(x => x.PodeReprocessar, y => y.MapFrom(z => z.PodeReprocessar()))
                .ForMember(x => x.NomeInteressado, y =>
                {
                    y.Condition(z => z.ProfissionalCredenciado.ReceitaAgroCredenciamento.UsuarioWbs.Pessoa != null);
                    y.MapFrom(z => z.ProfissionalCredenciado.ReceitaAgroCredenciamento.UsuarioWbs.Pessoa.Nome);
                })
                .ForMember(x => x.CpfCnpjInteressado, y =>
                {
                    y.Condition(z => z.ProfissionalCredenciado.ReceitaAgroCredenciamento.UsuarioWbs != null);
                    y.MapFrom(z => z.ProfissionalCredenciado.ReceitaAgroCredenciamento.UsuarioWbs.CpfCnpj);
                });
            CreateMap<ReceitaAgroExternaSituacaoMensagem, VisualizarReceitaAgroExternaSituacaoMensagemViewModel>()
                .ForMember(x => x.Mensagem, mp => mp.MapFrom(y => y.MensagemValidacao.Mensagem))
                .ForMember(x => x.GrupoMensagemValorID,
                    mp => mp.MapFrom(y => y.MensagemValidacao.GrupoMensagemValorID));
            CreateMap<ReceitaAgroExternaRecomendacaoTecnica, VisualizarReceitaAgroExternaRecomendacaoTecnicaViewModel>();
            CreateMap<ReceitaAgroExternaSituacao, VisualizarReceitaAgroExternaSituacaoViewModel>();
            CreateMap<ReceitaAgroExterna, VisualizarReceitaAgroExternaViewModel>()
                .ForMember(x => x.NomeInteressado, y =>
                {
                    y.Condition(z => z.ProfissionalCredenciado.ReceitaAgroCredenciamento.UsuarioWbs.Pessoa != null);
                    y.MapFrom(z => z.ProfissionalCredenciado.ReceitaAgroCredenciamento.UsuarioWbs.Pessoa.Nome);
                })
                .ForMember(x => x.CpfCnpjInteressado, y =>
                {
                    y.Condition(z => z.ProfissionalCredenciado.ReceitaAgroCredenciamento.UsuarioWbs != null);
                    y.MapFrom(z => z.ProfissionalCredenciado.ReceitaAgroCredenciamento.UsuarioWbs.CpfCnpj);
                })
                .ForMember(x => x.Situacoes, y => y.MapFrom(z => Mapper.Map<List<VisualizarReceitaAgroExternaSituacaoViewModel>>(z.SituacoesReceita)));
            CreateMap<VisualizarReceitaAgroExternaRecomendacaoTecnicaViewModel, ReceitaAgroExternaRecomendacaoTecnica>();
            CreateMap<VisualizarReceitaAgroExternaViewModel, ReceitaAgroExterna>();
            CreateMap<ReceitaAgronomica, ResultadoPesquisaReceitaViewModel>()
                .ForMember(x => x.NumeroArt, y =>
                {
                    y.PreCondition(z => z.Art != null);
                    y.MapFrom(z => z.Art.NumeroArtFormatado);
                })
                .ForMember(x => x.CulturaDescricao, y => y.MapFrom(z => z.CodigoCulturaIagroID.HasValue ? z.Cultura.Nome : z.CulturaDescricao))
                .ForMember(x => x.Produtor, y => y.MapFrom(z => z.ReceitaAgronomicaProdutor))
                .ForMember(x => x.PermiteCancelamento, y => y.MapFrom(z => z.PermiteCancelamento()))
                .ForMember(x => x.PermiteEdicao, y => y.MapFrom(z => z.PermiteEdicao()))
                .ForMember(x => x.PermiteExclusao, y => y.MapFrom(z => z.PermiteExclusao()))
                .ForMember(x => x.ProfissionalSistema, y => y.MapFrom(z => z.ObterDescricaoProfissional()));
            CreateMap<BlocoReceitaAgronomica, ResultadoConsultaBlocoReceitaAgronomicaViewModel>()
                .ForMember(x => x.Numeros, y => y.MapFrom(z => z.Numeros.Select(numero => numero.NumeroReceitaFormatado)));
            CreateMap<NumeroBlocoReceitaAgronomica, ResultadoConsultaNumeroBlocoReceitaAgronomicaViewModel>()
                .ForMember(x => x.NomeProfissional, y =>
                {
                    y.PreCondition(z => z.BlocoReceitaAgronomica != null);
                    y.MapFrom(z => z.BlocoReceitaAgronomica.NomeProfissional);
                })
                .ForMember(x => x.NumeroRegistroVisto, y =>
                {
                    y.PreCondition(z => z.BlocoReceitaAgronomica != null);
                    y.MapFrom(z => z.BlocoReceitaAgronomica.NumeroRegistroVisto);
                })
                .ForMember(x => x.NumeroArt, y =>
                {
                    y.PreCondition(z => z.BlocoReceitaAgronomica != null);
                    y.MapFrom(z => z.BlocoReceitaAgronomica.NumeroArt);
                })
                .ForMember(x => x.PeriodoEmissao, y =>
                {
                    y.PreCondition(z => z.BlocoReceitaAgronomica != null);
                    y.MapFrom(z => z.BlocoReceitaAgronomica.PeriodoEmissao);
                })
                .ForMember(x => x.SituacaoValorID, y =>
                {
                    y.PreCondition(z => z.BlocoReceitaAgronomica != null);
                    y.MapFrom(z => z.BlocoReceitaAgronomica.SituacaoValorID);
                });
            CreateMap<BlocoReceitaAgronomica, VisualizarBlocoReceitaAgronomicaViewModel>()
                .ForMember(x => x.Numeros, y => y.MapFrom(z => z.Numeros.Select(numero => numero.NumeroReceitaFormatado)));
        }
    }
}