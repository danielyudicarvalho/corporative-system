namespace Application.AutoMapper.SistemaLegado
{
    using Commons.Util;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.ConstantTypes.Galera;
    using Domain.Logic.Entities.Galera;
    using global::AutoMapper;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;
    using ViewModel.Art;
    using ViewModel.SistemaLegado;
    using ViewModel.SistemaLegado.Art;
    using ViewModel.SistemaLegado.Art.Manutencao;
    using ViewModel.SistemaLegado.Art.Visualizar;
    using static System.DateTime;

    public class ArtLegadoMapper : Profile
    {
        public ArtLegadoMapper()
        {
            CreateMap<ArtSistemaLegado, ArtLegadoViewModel>();
            CreateMap<ArtSistemaLegado, ResultadoConsultaArtSolicitacaoViewModel>()
                .ForMember(x => x.Numero, vm => vm.MapFrom(x => x.NumeroArt))
                .ForMember(x => x.NumeroArtFormatado, vm => vm.MapFrom(x => x.NumeroArt))
                .ForMember(x=>x.NomeProfissional, vm => vm.MapFrom(t=>t.ObterRegistroNomeProfissional()))
                .ForMember(x => x.Contratantes, vm => vm.MapFrom(x => new List<string> { $"{x.CpfCnpjContratante.FormatarIeCpfCnpj()} - {x.Contratante}" }));

            CreateMap<ArtSistemaLegado, ResultadoConsultaArtSistemaLegadoViewModel>()
                .ForMember(x => x.SituacaoAtual, y => y.MapFrom(z => (ESituacaoArtGalera)z.SituacaoAtual))
                .ForMember(x => x.CpfProfissional, y =>
                {
                    y.PreCondition(z => z.Profissional != null);
                    y.MapFrom(z => z.Profissional.CPF);
                })
                .ForMember(x => x.NomeProfissional, y =>
                {
                    y.PreCondition(z => z.Profissional != null);
                    y.MapFrom(z => z.Profissional.Nome);
                })
                .ForMember(x => x.NumeroRegistroVistoProfissional, y =>
                {
                    y.PreCondition(z => z.Profissional != null);
                    y.MapFrom(z => z.Profissional.NumeroRegistro ?? z.Profissional.NumeroVisto);
                })
                .ForMember(x => x.CnpjEmpresaContratada, y =>
                {
                    y.PreCondition(z => z.EmpresaContratada != null);
                    y.MapFrom(z => z.EmpresaContratada.CNPJ.RemoveMascara());
                })
                .ForMember(x => x.RazaoSocialEmpresaContratada, y =>
                {
                    y.PreCondition(z => z.EmpresaContratada != null);
                    y.MapFrom(z => z.EmpresaContratada.RazaoSocial);
                });
            CreateMap<ArtSistemaLegado, VisualizarArtSistemaLegadoViewModel>()
                .ForMember(x => x.SituacaoAtual, y => y.MapFrom(z => (ESituacaoArtGalera)z.SituacaoAtual))
                .ForMember(x => x.Sistema, y => y.MapFrom(z => z.SistemaID))
                .ForMember(x => x.EmpresaSistemaContratada, y => y.MapFrom(z => z.EmpresaContratada))
                .ForMember(x => x.TituloProfissionalSistema, y => y.MapFrom(z => $"{z.TituloProfissionalSistema} - {z.Titulo}"))
                .ForMember(x => x.CidadeContratante, y => y.MapFrom(z => z.MunicipioContratante))
                .ForMember(x => x.CidadeEnderecoObra, y => y.MapFrom(z => z.MunicipioEnderecoObra))
                .ForMember(x => x.Entidade, y => y.MapFrom(z => z.EntidadeClasse))
                .ForMember(x => x.CpfProfissional, y =>
                {
                    y.PreCondition(z => z.Profissional != null);
                    y.MapFrom(z => z.Profissional.CPF);
                })
                .ForMember(x => x.NomeProfissional, y =>
                {
                    y.PreCondition(z => z.Profissional != null);
                    y.MapFrom(z => z.Profissional.Nome);
                })
                .ForMember(x => x.NumeroRegistroVistoProfissional, y =>
                {
                    y.PreCondition(z => z.Profissional != null);
                    y.MapFrom(z => $"{z.Profissional.NumeroRegistro}{z.Profissional.TipoProfissional}{(!string.IsNullOrWhiteSpace(z.Profissional.NumeroVisto) && z.Profissional.NumeroVisto != "0" ? $"-{z.Profissional.NumeroVisto}" : string.Empty)}");
                })
                .ForMember(x => x.DataSituacao, y =>
                {
                    y.PreCondition(z => z.DataSituacao != MinValue);
                    y.MapFrom(z => z.DataSituacao);
                })
                .ForMember(x => x.DataBaixa, y =>
                {
                    y.PreCondition(z => z.DataBaixa != MinValue);
                    y.MapFrom(z => z.DataBaixa);
                })
                .ForMember(x => x.DataCadastro, y =>
                {
                    y.PreCondition(z => z.DataCadastro != MinValue);
                    y.MapFrom(z => z.DataCadastro);
                })
                .ForMember(x => x.DataART, y =>
                {
                    y.PreCondition(z => z.DataART != MinValue);
                    y.MapFrom(z => z.DataART);
                })
                .ForMember(x => x.DataPagamento, y =>
                {
                    y.PreCondition(z => z.DataPagamento != MinValue);
                    y.MapFrom(z => z.DataPagamento);
                });
            CreateMap<ArtAtividadeSistemaLegado, VisualizarAtividadeArtSistemaLegadoViewModel>()
                .ForMember(x => x.DescricaoNivel, y =>
                {
                    y.PreCondition(z => z.NivelArt != null);
                    y.MapFrom(z => z.NivelArt.Nivel);
                })
                .ForMember(x => x.DescricaoAtividade, y =>
                {
                    y.PreCondition(z => z.AtividadeArt != null);
                    y.MapFrom(z => z.AtividadeArt.Descricao);
                })
                .ForMember(x => x.Classificacao, y =>
                {
                    y.PreCondition(z => z.Classificacao != null || z.ClassificacaoArtWeb != null);
                    y.MapFrom(z => z.ClassificacaoArtWeb != null ? z.ClassificacaoArtWeb.Descricao : z.Classificacao.Descricao);
                })
                .ForMember(x => x.DescricaoUnidade, y =>
                {
                    y.PreCondition(z => z.UnidadeMedida != null);
                    y.MapFrom(z => z.UnidadeMedida.Descricao);
                });
            CreateMap<ArtSistemaLegado, EditarInserirArtSistemaLegadoViewModel>()
                .ForMember(x => x.SituacaoAtual, y => y.MapFrom(z => (ESituacaoArtGalera)z.SituacaoAtual))
                .ForMember(x => x.Sistema, y => y.MapFrom(z => z.SistemaID))
                .ForMember(x => x.UfContratante, y =>
                {
                    y.PreCondition(z => z.MunicipioContratante != null);
                    y.MapFrom(z => (EUF)Funcoes.InterpretarNomeEnum(typeof(EUF), z.MunicipioContratante.Uf.ToUpper(), true));
                })
                .ForMember(x => x.UfEnderecoObra, y =>
                {
                    y.PreCondition(z => z.MunicipioEnderecoObra != null);
                    y.MapFrom(z => (EUF)Funcoes.InterpretarNomeEnum(typeof(EUF), z.MunicipioEnderecoObra.Uf.ToUpper(), true));
                })
                .ForMember(x => x.Titulos, y =>
                {
                    y.PreCondition(z => z.Profissional != null);
                    y.MapFrom(z => z.Profissional.Titulos.OrderBy(t => t.Titulo.Descricao).ToList().Select(t => new SelectListItem { Value = t.Titulo.Codigo.ToString(), Text = $"{t.Titulo.Codigo} - {t.Titulo.Descricao}" }).ToList());
                })
                .ForMember(x => x.NomeProfissionalSistema, y =>
                {
                    y.PreCondition(z => z.Profissional != null);
                    y.MapFrom(z => $"{z.Profissional.NumeroRegistro ?? z.Profissional.NumeroVisto}{z.Profissional.TipoProfissional} - {z.Profissional.Nome}");
                })
                .ForMember(x => x.NomeRazaoSocialEmpresaSistema, y =>
                {
                    y.PreCondition(z => z.EmpresaContratada != null);
                    y.MapFrom(z => $"{z.EmpresaContratada.NumeroRegistro ?? z.EmpresaContratada.NumeroVisto} - {z.EmpresaContratada.RazaoSocial ?? z.EmpresaContratada.NomeFantasia}");
                })
                .ForMember(x => x.DataSituacao, y =>
                {
                    y.PreCondition(z => z.DataSituacao != MinValue);
                    y.MapFrom(z => z.DataSituacao);
                })
                .ForMember(x => x.DataBaixa, y =>
                {
                    y.PreCondition(z => z.DataBaixa != MinValue);
                    y.MapFrom(z => z.DataBaixa);
                })
                .ForMember(x => x.DataART, y =>
                {
                    y.PreCondition(z => z.DataART != MinValue);
                    y.MapFrom(z => z.DataART);
                })
                .ForMember(x => x.DataPagamento, y =>
                {
                    y.PreCondition(z => z.DataPagamento != MinValue);
                    y.MapFrom(z => z.DataPagamento);
                })
                .ForMember(x => x.CpfProfissionalSistema, y =>
                {
                    y.PreCondition(z => z.Profissional != null);
                    y.MapFrom(z => z.Profissional.CPF);
                })
                .ForMember(x => x.CnpjEmpresaContratada, y =>
                {
                    y.PreCondition(z => z.EmpresaContratada != null);
                    y.MapFrom(z => z.EmpresaContratada.CNPJ);
                });
            CreateMap<ArtAtividadeSistemaLegado, EditarInserirArtAtividadeTecnicaSistemaLegadoViewModel>()
                .ForMember(x => x.DescricaoNivel, y =>
                {
                    y.PreCondition(z => z.NivelArt != null);
                    y.MapFrom(z => z.NivelArt.Nivel);
                })
                .ForMember(x => x.DescricaoAtividade, y =>
                {
                    y.PreCondition(z => z.AtividadeArt != null);
                    y.MapFrom(z => z.AtividadeArt.Descricao);
                })
                .ForMember(x => x.Classificacao, y =>
                {
                    y.PreCondition(z => z.Classificacao != null || z.ClassificacaoArtWeb != null);
                    y.MapFrom(z => z.ClassificacaoArtWeb != null ? z.ClassificacaoArtWeb.Descricao : z.Classificacao.Descricao);
                })
                .ForMember(x => x.DescricaoUnidade, y =>
                {
                    y.PreCondition(z => z.UnidadeMedida != null);
                    y.MapFrom(z => z.UnidadeMedida.Descricao);
                });
            CreateMap<EditarInserirArtAtividadeTecnicaSistemaLegadoViewModel, ArtAtividadeSistemaLegado>()
                .ForMember(x => x.Classificacao, y => y.Ignore());
            CreateMap<EditarInserirArtSistemaLegadoViewModel, ArtSistemaLegado>()
                .ForMember(x => x.SituacaoAtual, y => y.MapFrom(z => (byte)z.SituacaoAtual.ToInt16()))
                .ForMember(x => x.Sistema, y => y.MapFrom(z => z.SistemaStr))
                .ForMember(x => x.ValorPago, y => y.MapFrom(z => Convert.ToDecimal(z.ValorPago)))
                .ForMember(x => x.ValorContrato, y => y.MapFrom(z => Convert.ToDecimal(z.ValorContrato)));
        }
    }
}