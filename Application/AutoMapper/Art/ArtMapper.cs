namespace Application.AutoMapper.Art
{
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Art;
    using Domain.Logic.ConstantTypes.Galera;
    using Domain.Logic.Entities.Art;
    using Domain.Logic.Entities.Art.Cub;
    using Domain.Logic.Entities.Art.Poco;
    using Domain.Logic.Entities.Art.Poco.Mobile;
    using Domain.Logic.Entities.Art.Tos;
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.Entities.Cadastro.PF.Profissional;
    using Domain.Logic.Entities.Galera;
    using global::AutoMapper;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using ViewModel.Art;
    using ViewModel.Art.ArtSubstituicao;
    using ViewModel.Art.Atividade;
    using ViewModel.Art.Cub;
    using ViewModel.Art.Emissao;
    using ViewModel.Art.Emissao.AtividadeTecnica;
    using ViewModel.Art.Multipla;
    using ViewModel.Art.TOS;
    using ViewModel.Art.TOS.DePara;
    using ViewModel.Art.Visualizar;
    using ViewModel.Autenticacao.Usuario;
    using ViewModel.Cadastro.Componentes;
    using ViewModel.Cadastro.Componentes.Endereco;
    using ViewModel.Cadastro.Convenio;
    using ViewModel.Cadastro.ProfissionalSistema;
    using ViewModel.Financeiro.TitulosReceber;

    public class ArtMapper : Profile
    {
        public ArtMapper()
        {
            CreateMap<BaseArtViewModel, Art>();
            CreateMap<Art, BaseArtViewModel>();
            CreateMap<Art, EmissaoArtMenuViewModel>();
            CreateMap<Art, PesquisaArtViewModel>();
            CreateMap<AprovacaoSubstituicaoArtLegadoViewModel, PesquisaArtViewModel>();
            CreateMap<PesquisaArtViewModel, EnderecoArt>();
            CreateMap<PesquisaArtViewModel, AtividadeTecnicaArt>();
            CreateMap<PesquisaArtViewModel, ContratanteArt>()
                .ForMember(vm => vm.EnderecoArt, evm => evm.MapFrom(x => Mapper.Map<PesquisaArtViewModel>(x)));
            CreateMap<PesquisaArtViewModel, Art>()
                .ForMember(vm => vm.Contratantes, u => u.MapFrom(j => new List<ContratanteArt> { Mapper.Map<ContratanteArt>(j) }))
                .ForMember(vm => vm.AtividadesTecnicas, u => u.MapFrom(j => new List<AtividadeTecnicaArt> { Mapper.Map<AtividadeTecnicaArt>(j) }));
            CreateMap<ConsultaPublicaArtViewModel, Art>();
            CreateMap<Endereco, EnderecoArt>();
            CreateMap<EnderecoArt, Endereco>();


            CreateMap<Endereco, EnderecoArtViewModel>()
                .ForMember(t => t.UnidadeFederativaID, vm =>
                {
                    vm.PreCondition(x => x.Municipio != null);
                    vm.MapFrom(x => x.Municipio.UnidadeFederativaID);
                })
                .ForMember(t => t.UnidadeFederativaNome, vm => vm.MapFrom(x => x.Municipio != null && x.Municipio.UnidadeFederativa != null ? x.Municipio.UnidadeFederativa.UF : string.Empty))
                .ForMember(t => t.MunicipioNome, vm => vm.MapFrom(x => x.Municipio != null ? x.Municipio.Nome : string.Empty))
                .ForMember(t => t.Coordenada, vm => vm.Ignore());

            CreateMap<EnderecoArt, EnderecoArtViewModel>()
                .ForMember(t => t.UnidadeFederativaID, vm =>
                {
                    vm.PreCondition(x => x.Municipio != null);
                    vm.MapFrom(x => x.Municipio.UnidadeFederativaID);
                })
                .ForMember(t => t.UnidadeFederativaNome, vm => vm.MapFrom(x => !string.IsNullOrWhiteSpace(x.Estado) ? x.Estado : x.Municipio != null && x.Municipio.UnidadeFederativa != null ? x.Municipio.UnidadeFederativa.UF : string.Empty))
                .ForMember(t => t.MunicipioNome, vm => vm.MapFrom(x => !string.IsNullOrWhiteSpace(x.Cidade) ? x.Cidade : x.Municipio != null ? x.Municipio.Nome : string.Empty))
                .ForMember(t => t.Coordenada, vm => vm.MapFrom(x => x.CoordenadaGeografica));
            CreateMap<EnderecoArtViewModel, EnderecoArt>()
                .ForMember(t => t.Cep, vm => vm.MapFrom(x => x.Cep.RemoveMascara()))
                .ForMember(t => t.Estado, vm => vm.MapFrom(x => !string.IsNullOrEmpty(x.UnidadeFederativaNome) ? x.UnidadeFederativaNome : x.Estado))
                .ForMember(t => t.Cidade, vm => vm.MapFrom(x => !string.IsNullOrEmpty(x.MunicipioNome) ? x.MunicipioNome : x.Cidade))
                .ForMember(t => t.CoordenadaGeografica, vm => vm.MapFrom(x => x.Coordenada))
                .ForMember(t => t.Municipio, vm => vm.MapFrom(x => (Municipio)null));
            CreateMap<EnderecoViewModel, EnderecoArtViewModel>()
                .ForMember(t => t.MunicipioID, vm => vm.MapFrom(x => x.MunicipioEnderecoID))
                .ForMember(t => t.UnidadeFederativaID, vm => vm.MapFrom(x => x.UnidadeFederativaEnderecoID));
            CreateMap<EnderecoViewModel, ContratanteArtViewModel>()
                .ForMember(vm => vm.EnderecoArt, evm => evm.MapFrom(x => Mapper.Map<EnderecoArtViewModel>(x)));
            CreateMap<Art, ContratanteArtViewModel>();
            CreateMap<ContratanteArtViewModel, Art>()
                .ForMember(x => x.CpfCnpjContratante, y => y.MapFrom(z => z.CpfCnpjContratante.RemoveMascara()));
            CreateMap<ContratanteArt, EnderecoArtViewModel>();
            CreateMap<EnderecoArt, ContratanteArtViewModel>();
            CreateMap<ContratanteArtViewModel, EnderecoArt>();
            CreateMap<ContratanteArtViewModel, ContratanteArt>()
                .ForMember(x => x.CpfCnpjContratante, y => y.MapFrom(z => z.CpfCnpjContratante.RemoveMascara()))
                .ForMember(t => t.EnderecoArt, vm => vm.MapFrom(v => Mapper.Map<EnderecoArt>(v.EnderecoArt)));
            CreateMap<ContratanteArt, ContratanteArtViewModel>()
                .ForMember(t => t.EnderecoArt, vm => vm.MapFrom(v => Mapper.Map<EnderecoArtViewModel>(v.EnderecoArt)))
                .ForMember(x => x.Numero, y =>
                {
                    y.PreCondition(z => z.Art != null);
                    y.MapFrom(z => z.Art.Numero);
                })
                .ForMember(x => x.TipoArtValorID, y =>
                {
                    y.PreCondition(z => z.Art != null);
                    y.MapFrom(z => z.Art.TipoArtValorID);
                })
                .ForMember(x => x.CpfCnpjContratante, y => y.MapFrom(z => z.CpfCnpjContratante.FormatarIeCpfCnpj()));
            CreateMap<EnderecoViewModel, CoordenadaGeografica>();
            CreateMap<EnderecoViewModel, EnderecoArt>()
                .ForMember(x => x.Cep, vw => vw.MapFrom(y => Funcoes.RemoveMascara(y.Cep)))
                .ForMember(x => x.MunicipioID, vw => vw.MapFrom(y => y.MunicipioEnderecoID))
                .ForMember(x => x.Cidade, vm => vm.MapFrom(y => y.MunicipioNome))
                .ForMember(x => x.Estado, vm => vm.MapFrom(y => y.UnidadeFederativaNome))
                .ForMember(x => x.CoordenadaGeografica, vm => vm.MapFrom(x => x.CoordenadaGeografica != null && (x.CoordenadaGeografica.CoordenadaGeograficaID > 0 ||
                    x.CoordenadaGeografica.LatitudeGrau.HasValue || x.CoordenadaGeografica.LatitudeMinuto.HasValue ||
                    x.CoordenadaGeografica.LatitudeSegundo.HasValue || x.CoordenadaGeografica.TipoPosicaoGeograficaLatitudeValorID.HasValue ||
                    x.CoordenadaGeografica.TipoPosicaoGeograficaLongitudeValorID.HasValue || x.CoordenadaGeografica.LongitudeGrau.HasValue ||
                    x.CoordenadaGeografica.LongitudeMinuto.HasValue || x.CoordenadaGeografica.LongitudeSegundo.HasValue) ? x.CoordenadaGeografica : null));
            CreateMap<EnderecoArt, EnderecoViewModel>()
                .ForMember(x => x.MunicipioEnderecoID, vw => vw.MapFrom(y => y.MunicipioID))
                .ForMember(x => x.MunicipioNome, vw => vw.MapFrom(y => y.Cidade))
                .ForMember(x => x.PaisNome, vw => vw.MapFrom(y => y.Pais.Nome))
                .ForMember(x => x.UnidadeFederativaEnderecoID, vw => vw.MapFrom(y => y.Municipio.UnidadeFederativaID))
                .ForMember(x => x.CoordenadaGeografica, vw => vw.MapFrom(y => y.CoordenadaGeografica))
                .ForMember(x => x.UnidadeFederativaNome, vw => vw.MapFrom(y => y.Estado));
            CreateMap<Art, CabecalhoArtViewModel>()
                .ForMember(t => t.NumeroRegistro, vm => vm.MapFrom(ps => ps.Profissional.NumeroRegistro))
                .ForMember(t => t.NumeroVisto, vm => vm.MapFrom(ps => ps.Profissional.NumeroVisto))
                .ForMember(t => t.RegistroNacionalProfissional, vm => vm.MapFrom(ps => ps.Profissional.RegistroNacionalProfissional))
                .ForMember(t => t.NomeProfissional, vm => vm.MapFrom(ps => ps.Profissional.Nome))
                .ForMember(t => t.Titulos, vm => vm.MapFrom(ps => string.Join(" - ", ps.Profissional.TitulosValidos.Select(t => t.DescricaoTitulo))))
                .ForMember(x => x.NumeroArt, y => y.MapFrom(z => z.Numero));
            CreateMap<ProfissionalSistemaViewModel, CabecalhoArtViewModel>()
                .ForMember(t => t.NomeProfissional, vm => vm.MapFrom(ps => ps.Nome))
                .ForMember(t => t.Titulos, vm => vm.MapFrom(ps => string.Join(" - ", ps.TitulosValidos.Select(t => t.DescricaoTitulo))));
            CreateMap<Art, SelecaoTituloArtViewModel>()
                .ForMember(t => t.TitulosProfissional, vm => vm.MapFrom(ps => ps.Profissional.Titulos.Where(x => x.DataFim == null || x.DataFim > DateTime.Today)))
                .ForMember(t => t.NumeroArt, vm => vm.MapFrom(ps => ps.Numero))
                .ForMember(t => t.NumeroRegistro, vm => vm.MapFrom(ps => ps.NumeroRegistroProfissional))
                .ForMember(t => t.NumeroVisto, vm => vm.MapFrom(ps => ps.NumeroVistoProfissional))
                .ForMember(t => t.RegistroNacionalProfissional, vm => vm.MapFrom(ps => ps.RnpProfissional));
            CreateMap<ProfissionalSistema, SelecaoTituloArtViewModel>()
                .ForMember(t => t.NomeProfissional, vm => vm.MapFrom(ps => ps.Nome))
                .ForMember(t => t.TitulosProfissional, vm => vm.MapFrom(ps => ps.Titulos.Where(x => x.DataFim == null || x.DataFim > DateTime.Today)));
            CreateMap<SelecaoTituloArtViewModel, Art>();
            CreateMap<Art, EmpresaContratadaArtViewModel>();
            CreateMap<EmpresaContratadaArtViewModel, Art>()
                .ForMember(x => x.CnpjEmpresaContratada, y => y.MapFrom(z => z.CnpjEmpresaContratada.RemoveMascara()));
            CreateMap<Art, NovaAtividadeTecnicaArtViewModel>()
                .ForMember(x => x.AtividadesTecnicasSemDeXPara, vm =>
                {
                    vm.PreCondition(x => x.ArtSubstituida != null && x.ArtSubstituida.ObterAtividadesTecnicasSemDeXParaOuCodigoCONFEA().Any());
                    vm.MapFrom(x => x.ArtSubstituida.ObterAtividadesTecnicasSemDeXParaOuCodigoCONFEA());
                });
            CreateMap<AtividadeTecnicaArt, AtividadeTecnicaArtViewModel>()
                .ForMember(x => x.SiglaUnidadeMedidaAtividadeArt, v =>
                {
                    v.PreCondition(x => x.UnidadeMedidaAtividadeArt != null);
                    v.MapFrom(t => t.UnidadeMedidaAtividadeArt.Sigla);
                })
                .ForMember(x => x.NovoAtividade, v =>
                {
                    v.PreCondition(x => x.AtividadeArt?.NovaAtividadeArt != null);
                    v.MapFrom(t => t.AtividadeArt.NovaAtividadeArt);
                })
                .ForMember(x => x.NovaUnidadeMedidaAtividadeArt, v =>
                {
                    v.PreCondition(x => x.UnidadeMedidaAtividadeArt?.NovaUnidadeAtividadeArt != null);
                    v.MapFrom(t => t.UnidadeMedidaAtividadeArt.NovaUnidadeAtividadeArt);
                })
                .ForMember(x => x.NovaDescricaoObraServico, v =>
                {
                    v.PreCondition(x => (x.TipoObraServicoArtID.HasValue || x.TipoObraServicoComplementoArtID.HasValue) && (x.TipoObraServicoArtComplemento?.ObterGrupoSubGrupoObraServicoComplementoAtividadeNova() != null || x.TipoObraServicoArt.ObterGrupoSubGrupoObraServicoComplementoAtividadeNova() != null));
                    v.MapFrom(t => t.TipoObraServicoArtComplemento != null && t.TipoObraServicoArtComplemento.ObterGrupoSubGrupoObraServicoComplementoAtividadeNova() != null ? t.TipoObraServicoArtComplemento.ObterGrupoSubGrupoObraServicoComplementoAtividadeNova() : t.TipoObraServicoArt.ObterGrupoSubGrupoObraServicoComplementoAtividadeNova());
                });
            CreateMap<AtividadeTecnicaArtViewModel, AtividadeTecnicaArt>()
                .ForMember(x => x.DeveCalcularCub, v => v.Ignore())
                .ForMember(x => x.UnidadeMedidaAtividadeArt, v => v.Ignore())
                .ForMember(x => x.NivelOperacaoArt, v => v.Ignore())
                .ForMember(x => x.DescricaoObraServico, v => v.Ignore());
            CreateMap<NovaAtividadeTecnicaArtViewModel, AtividadeTecnicaArt>()
                .ForMember(x => x.Art, vm => vm.MapFrom(u => new Art { TipoArtValorID = u.TipoArtValorID }));
            CreateMap<Art, ContratanteArtMultiplaViewModel>()
                .ForMember(x => x.NomeContratante, y => y.Ignore());
            CreateMap<CoordenadaGeografica, CoordenadaViewModel>();
            CreateMap<CoordenadaViewModel, CoordenadaGeografica>()
                .ForMember(x => x.TipoPosicaoGeograficaLatitudeValorID, vm =>
                {
                    vm.Condition(x => x.TipoPosicaoGeograficaLatitudeValorID != null);
                    vm.MapFrom(x => x.TipoPosicaoGeograficaLatitudeValorID);
                })
                .ForMember(x => x.LatitudeGrau, vm =>
                {
                    vm.Condition(x => x.LatitudeGrau != null);
                    vm.MapFrom(x => x.LatitudeGrau);
                })
                .ForMember(x => x.LatitudeMinuto, vm =>
                {
                    vm.Condition(x => x.LatitudeMinuto != null);
                    vm.MapFrom(x => x.LatitudeMinuto);
                })
                .ForMember(x => x.LatitudeSegundo, vm =>
                {
                    vm.Condition(x => x.LatitudeSegundo != null);
                    vm.MapFrom(x => x.LatitudeSegundo);
                })
                .ForMember(x => x.TipoPosicaoGeograficaLongitudeValorID, vm =>
                {
                    vm.Condition(x => x.TipoPosicaoGeograficaLongitudeValorID != null);
                    vm.MapFrom(x => x.TipoPosicaoGeograficaLongitudeValorID);
                })
                .ForMember(x => x.LongitudeGrau, vm =>
                {
                    vm.Condition(x => x.LongitudeGrau != null);
                    vm.MapFrom(x => x.LongitudeGrau);
                })
                .ForMember(x => x.LongitudeMinuto, vm =>
                {
                    vm.Condition(x => x.LongitudeMinuto != null);
                    vm.MapFrom(x => x.LongitudeMinuto);
                })
                .ForMember(x => x.LongitudeSegundo, vm =>
                {
                    vm.Condition(x => x.LongitudeSegundo != null);
                    vm.MapFrom(x => x.LongitudeSegundo);
                });
            CreateMap<EnderecoArtMultiplaViewModel, EnderecoArt>()
                .ForMember(x => x.PaisID, vm =>
                {
                    vm.Condition(x => x.PaisID.HasValue);
                    vm.MapFrom(x => x.PaisID);
                })
                .ForMember(x => x.CoordenadaGeografica, vm => vm.MapFrom(x => x.Coordenada != null && (x.Coordenada.CoordenadaGeograficaID > 0 ||
                    x.Coordenada.LatitudeGrau.HasValue || x.Coordenada.LatitudeMinuto.HasValue ||
                    x.Coordenada.LatitudeSegundo.HasValue || x.Coordenada.TipoPosicaoGeograficaLatitudeValorID.HasValue ||
                    x.Coordenada.TipoPosicaoGeograficaLongitudeValorID.HasValue || x.Coordenada.LongitudeGrau.HasValue ||
                    x.Coordenada.LongitudeMinuto.HasValue || x.Coordenada.LongitudeSegundo.HasValue) ? x.Coordenada : null));
            CreateMap<ContratanteArtMultiplaViewModel, ContratanteArt>()
                .ForMember(x => x.ObraServicoArtMultiplaMensal, y => y.MapFrom(z => Mapper.Map<ObraServicoArtMultiplaMensal>(z)))
                .ForMember(x => x.CpfCnpjContratante, vm => vm.MapFrom(v => v.CpfCnpjContratante.RemoveMascara()))
                .ForMember(t => t.EnderecoArt, vm => vm.MapFrom(v => Mapper.Map<EnderecoArt>(v.Endereco)));
            CreateMap<ContratanteArtMultiplaViewModel, ObraServicoArtMultiplaMensal>()
                .ForMember(x => x.ValorContrato, y => y.MapFrom(z => Convert.ToDecimal(z.ValorContrato)));
            CreateMap<EnderecoArt, EnderecoArtMultiplaViewModel>()
                .ForMember(x => x.Municipios, vm =>
                {
                    vm.Condition(x => x.Municipio != null);
                    vm.MapFrom(x => x.Municipio.UnidadeFederativa.Municipios);
                })
                .ForMember(x => x.Coordenada, vm =>
                {
                    vm.Condition(x => x.CoordenadaGeograficaID.HasValue);
                    vm.MapFrom(x => Mapper.Map<CoordenadaViewModel>(x.CoordenadaGeografica));
                })
                .ForMember(x => x.UnidadeFederativaID, vm =>
                {
                    vm.Condition(x => x.Municipio != null);
                    vm.MapFrom(x => x.Municipio.UnidadeFederativa.UnidadeFederativaID);
                });
            CreateMap<Endereco, EnderecoArtMultiplaViewModel>()
                .ForMember(x => x.Municipios, vm =>
                {
                    vm.Condition(x => x.Municipio != null);
                    vm.MapFrom(x => x.Municipio.UnidadeFederativa.Municipios);
                })
                .ForMember(x => x.UnidadeFederativaID, vm =>
                {
                    vm.Condition(x => x.Municipio != null);
                    vm.MapFrom(x => x.Municipio.UnidadeFederativa.UnidadeFederativaID);
                });
            CreateMap<ObraServicoArtMultiplaMensal, ContratanteArtMultiplaViewModel>()
                .ForMember(t => t.Endereco, vm => vm.MapFrom(v => Mapper.Map<EnderecoArtMultiplaViewModel>(v.ContratanteArt.EnderecoArt)))
                .ForMember(t => t.CpfCnpjContratante, vm => vm.MapFrom(v => v.ContratanteArt.CpfCnpjContratante))
                .ForMember(t => t.NomeContratante, vm => vm.MapFrom(v => v.ContratanteArt.NomeContratante))
                .ForMember(t => t.TipoContratanteValorID, vm => vm.MapFrom(v => v.ContratanteArt.TipoContratanteValorID))
                .ForMember(t => t.ArtID, vm => vm.MapFrom(v => v.ContratanteArt.ArtID))
                .ForMember(t => t.PaisID, vm => vm.MapFrom(v => v.ContratanteArt.EnderecoArt.PaisID))
                .ForMember(t => t.Cep, vm => vm.MapFrom(v => v.ContratanteArt.EnderecoArt.Cep));
            CreateMap<EnderecoViewModel, EnderecoArtMultiplaViewModel>()
                .ForMember(x => x.MunicipioID, vm => vm.MapFrom(v => v.MunicipioEnderecoID))
                .ForMember(x => x.UnidadeFederativaID, vm => vm.MapFrom(v => v.UnidadeFederativaEnderecoID));
            CreateMap<Art, QuantidadeArtMultiplaViewModel>()
                .ForMember(x => x.Atividades, y => y.MapFrom(z => z.AtividadesTecnicas));
            CreateMap<ContratanteArt, QuantidadeArtMultiplaViewModel>()
                .ForMember(x => x.Contratante, y => y.MapFrom(z => z))
                .ForMember(x => x.Atividades, y =>
                {
                    y.PreCondition(z => z.Art != null);
                    y.MapFrom(z => z.Art.AtividadesTecnicas);
                })
                .ForMember(x => x.QuantidadesAtividades, y =>
                {
                    y.PreCondition(z => z.Art?.AtividadesTecnicas != null);
                    y.MapFrom(z => z.Art.AtividadesTecnicas.Select(a => new ItemQuantidadeArtMultiplaViewModel { AtividadeTecnicaArtID = a.AtividadeTecnicaArtID, Quantidade = z.QuantidadeAtividades.Any(q => q.AtividadeTecnicaArtID == a.AtividadeTecnicaArtID) ? z.QuantidadeAtividades.First(q => q.AtividadeTecnicaArtID == a.AtividadeTecnicaArtID).Quantidade.ToString() : string.Empty }));
                });
            CreateMap<ItemQuantidadeArtMultiplaViewModel, ArtQuantidadeAtividadeContratante>()
                .ForMember(x => x.Quantidade, y => y.MapFrom(z => Convert.ToDecimal(z.Quantidade)));
            CreateMap<QuantidadeArtMultiplaViewModel, ContratanteArt>()
                .ForMember(x => x.ContratanteArtID, y =>
                {
                    y.PreCondition(z => z.Contratante != null);
                    y.MapFrom(z => z.Contratante.ContratanteArtID);
                })
                .ForMember(x => x.QuantidadeAtividades, y =>
                {
                    y.PreCondition(z => z.QuantidadesAtividadesValidas.Any());
                    y.MapFrom(z => z.QuantidadesAtividadesValidas);
                });
            CreateMap<ContratanteArt, ContratanteArtMultiplaViewModel>()
                .ForMember(x => x.TipoDocumentoValorID, y =>
                {
                    y.PreCondition(z => z.ObraServicoArtMultiplaMensal != null);
                    y.MapFrom(z => z.ObraServicoArtMultiplaMensal.TipoDocumentoValorID);
                })
                .ForMember(x => x.NumeroDocumento, y =>
                {
                    y.PreCondition(z => z.ObraServicoArtMultiplaMensal != null);
                    y.MapFrom(z => z.ObraServicoArtMultiplaMensal.NumeroDocumento);
                })
                .ForMember(x => x.DataInicio, y =>
                {
                    y.PreCondition(z => z.ObraServicoArtMultiplaMensal != null);
                    y.MapFrom(z => z.ObraServicoArtMultiplaMensal.DataInicio);
                })
                .ForMember(x => x.PrevisaoTermino, y =>
                {
                    y.PreCondition(z => z.ObraServicoArtMultiplaMensal != null);
                    y.MapFrom(z => z.ObraServicoArtMultiplaMensal.PrevisaoTermino);
                })
                .ForMember(x => x.ValorContrato, y =>
                {
                    y.PreCondition(z => z.ObraServicoArtMultiplaMensal != null);
                    y.MapFrom(z => z.ObraServicoArtMultiplaMensal.ValorContrato);
                })
                .ForMember(x => x.TipoAcaoInstitucionalValorID, y =>
                {
                    y.PreCondition(z => z.ObraServicoArtMultiplaMensal != null);
                    y.MapFrom(z => z.ObraServicoArtMultiplaMensal.TipoAcaoInstitucionalValorID);
                })
                .ForMember(x => x.NumeroConvenio, y =>
                {
                    y.PreCondition(z => z.ObraServicoArtMultiplaMensal != null);
                    y.MapFrom(z => z.ObraServicoArtMultiplaMensal.NumeroConvenio);
                })
                .ForMember(x => x.PaisID, y =>
                {
                    y.PreCondition(z => z.EnderecoArt != null);
                    y.MapFrom(z => z.EnderecoArt.PaisID);
                })
                .ForMember(x => x.Cep, y =>
                {
                    y.PreCondition(z => z.EnderecoArt != null);
                    y.MapFrom(z => z.EnderecoArt.Cep);
                })
                .ForMember(x => x.PaisID, y =>
                {
                    y.PreCondition(z => z.EnderecoArt != null);
                    y.MapFrom(z => z.EnderecoArt.PaisID);
                })
                .ForMember(t => t.Endereco, vm => vm.MapFrom(v => Mapper.Map<EnderecoArtMultiplaViewModel>(v.EnderecoArt)));
            CreateMap<DeclaracoesEntidadeClasseLeiViewModel, Art>()
                .ForMember(x => x.EntidadeClasseID, y => y.MapFrom(z => z.EntidadeClasseID == "NENHUMA" ? null : z.EntidadeClasseID));
            CreateMap<Art, DeclaracoesEntidadeClasseLeiViewModel>();
            CreateMap<Art, ImpressaoDocumentacaoViewModel>()
                .ForMember(vm => vm.Numero, o => o.MapFrom(obj => obj.Numero))
                .ForMember(vm => vm.TemSaldo, o => o.MapFrom(obj => obj.TituloFinanceiro.Saldo > 0))
                .ForMember(c => c.BoletoID, opt => opt.MapFrom(s => s.ObterBoletoIDParaImpressao()))
                .ForMember(c => c.Contratantes, opt =>

                {
                    opt.PreCondition(x => x.TipoArtValorID == ETipoArt.MULTIPLA_MENSAL);
                    opt.MapFrom(s => s.Contratantes);
                });

            CreateMap<PesquisaGrupoArtViewModel, GrupoArt>();
            CreateMap<GrupoArtViewModel, GrupoArt>();
            CreateMap<GrupoArt, GrupoArtViewModel>();
            CreateMap<Art, ArtSistemaLegado>()
                .ForMember(t => t.NumeroArt, vm => vm.MapFrom(v => v.Numero))
                .ForMember(t => t.TipoArt, vm => vm.MapFrom(v => v.TipoArtValorID == ETipoArt.CARGO__FUNÇÃO ? ETipoArtGalera.CARGO_FUNÇÃO : v.TipoArtValorID == ETipoArt.OBRA_SERVIÇO ? ETipoArtGalera.OBRA : 0))
                .ForMember(t => t.ModeloArt, vm =>
                {
                    vm.Condition(v => v.TipoArtValorID == ETipoArt.MULTIPLA_MENSAL);
                    vm.MapFrom(v => EModeloARTGalera.ART_MM);
                })
                .ForMember(t => t.Contratante, vm => vm.MapFrom(v => v.NomeContratante))
                .ForMember(t => t.CpfCnpjContratante, vm => vm.MapFrom(v => v.CpfCnpjContratante))
                .ForMember(t => t.Profissional, vm => vm.MapFrom(v => new ProfissionalSistemaLegado { CPF = v.CpfProfissional, Nome = v.NomeProfissional }));
            CreateMap<PesquisaTipoObraServicoArtViewModel, TipoObraServicoArt>();
            CreateMap<TipoObraServicoArtViewModel, TipoObraServicoArt>();
            CreateMap<TipoObraServicoArt, TipoObraServicoArtViewModel>();
            CreateMap<Art, ResultadoPesquisaART>()
                .ForMember(t => t.Contratante, vm => vm.MapFrom(v => v.NomeContratante))
                .ForMember(t => t.EnderecoObra, vm => vm.MapFrom(v => v.EnderecoDaObra().ToString()));
            CreateMap<ArtSistemaLegado, ResultadoPesquisaART>()
             .ForMember(t => t.Numero, vm => vm.MapFrom(v => v.NumeroArt))
             .ForMember(t => t.EnderecoObra, vm => vm.MapFrom(v => v.LogradouroObra + ", " + v.BairroObra + " - " + v.CepObra));
            CreateMap<EnderecoArt, EnderecoArtMobile>()
                .ForMember(x => x.Estado, vm =>
                {
                    vm.PreCondition(x => x.Municipio != null);
                    vm.MapFrom(x => x.Municipio.UnidadeFederativa.UF);
                });
            CreateMap<ContratanteArt, ContratanteArtMobile>()
                .ForMember(x => x.EnderecosObra, vm => vm.MapFrom(x => x.Art.TipoArtValorID == ETipoArt.OBRA_SERVIÇO ? Mapper.Map<List<EnderecoArtMobile>>(x.ObraServicoArt.Enderecos) : x.Art.TipoArtValorID == ETipoArt.CARGO__FUNÇÃO ? new List<EnderecoArtMobile>
                {
                    Mapper.Map<EnderecoArtMobile>(x.VinculoContratual.EnderecoArt)
                } : new List<EnderecoArtMobile>
                {
                    Mapper.Map<EnderecoArtMobile>(x.EnderecoArt)
                }));
            CreateMap<Art, ArtMobile>()
                .ForMember(t => t.UfRegistroID, vm => vm.MapFrom(v => v.Profissional.UFRegistroID))
                .ForMember(x => x.CnpjContratada, y =>
                {
                    y.PreCondition(z => z.EmpresaContratada != null || !string.IsNullOrWhiteSpace(z.CnpjEmpresaContratada));
                    y.MapFrom(z => z.CnpjEmpresaContratada ?? z.EmpresaContratada.CpfCnpj);
                })
                .ForMember(x => x.NomeContratada, y =>
                {
                    y.PreCondition(z => z.EmpresaContratada != null || !string.IsNullOrWhiteSpace(z.NomeEmpresaContratada));
                    y.MapFrom(z => z.NomeEmpresaContratada ?? z.EmpresaContratada.Nome);
                });
            CreateMap<CancelarArtViewModel, Art>();
            CreateMap<Art, CancelarArtViewModel>();
            CreateMap<CancelarArtViewModel, PesquisaArtViewModel>();

            // Visualizar
            CreateMap<GrupoArt, VisualizarGrupoArtViewModel>();
            CreateMap<TipoObraServicoArt, VisualizarTipoObraServicoArtViewModel>()
                .ForMember(x => x.DescricaoCompleta, w => w.MapFrom(x => x.ObterGrupoSubGrupoObraServicoComplementoAtividade()))
                .ForMember(x => x.GrupoArt, vm => vm.MapFrom(x => Mapper.Map<VisualizarGrupoArtViewModel>(x.GrupoArt)));
            CreateMap<AtividadeArt, AtividadeArtViewModel>()
                .ForMember(x => x.TiposArts, vm =>
                {
                    vm.PreCondition(x => x.TiposArt.Any());
                    vm.MapFrom(x => x.TiposArt.Select(a => (ETipoArt)a.ValorID).ToList());
                });
            CreateMap<UnidadeAdministrativa, UnidadeAdministrativaViewModel>();
            CreateMap<UnidadeAtividadeArt, UnidadeAtividadeArtViewModel>();
            CreateMap<ArtQuantidadeAtividadeContratante, VisualizarArtQuantidadeAtividadeContratanteViewModel>();

            CreateMap<Art, VisualizarArtVinculadaViewModel>();

            CreateMap<Art, VisualizarArtViewModel>()
                .ForMember(x => x.Contratantes, vm =>
                {
                    vm.PreCondition(x => x.Contratantes.Any());
                    vm.MapFrom(x => Mapper.Map<List<VisualizarContratanteArtViewModel>>(x.Contratantes));
                })
                .ForMember(x => x.AtividadesTecnicas, vm =>
                {
                    vm.PreCondition(x => x.AtividadesTecnicas.Any());
                    vm.MapFrom(x => Mapper.Map<List<VisualizarAtividadeTecnicaArtViewModel>>(x.AtividadesTecnicas));
                })
                .ForMember(x => x.NumeroArtSubstituta, vm =>
                {
                    vm.PreCondition(x => x.ArtsSubstitutas.Any());
                    vm.MapFrom(x => x.ObterNumeroArtSubstituta());
                })
                .ForMember(x => x.NumeroRestricao, vm =>
                {
                    vm.PreCondition(x => x.TituloFinanceiro?.RestricaoID != null);
                    vm.MapFrom(x => x.TituloFinanceiro.Restricao.NumeroDocumento);
                })

                //.ForMember(x => x.EmpresaContratada, vm =>
                //{
                //    vm.PreCondition(x => x.EmpresaContratada != null);
                //    vm.MapFrom(x => Mapper.Map<EmpresaSistemaViewModel>(x.EmpresaContratada));
                //})
                //.ForMember(x => x.Profissional, vm =>
                //{
                //    vm.PreCondition(x => x.Profissional != null);
                //    vm.MapFrom(x => Mapper.Map<ProfissionalSistemaViewModel>(x.Profissional));
                //})
                //.ForMember(x => x.EntidadeClasse, vm =>
                //{
                //    vm.PreCondition(x => x.EntidadeClasse != null);
                //    vm.MapFrom(x => Mapper.Map<PessoaJuridicaViewModel>(x.EntidadeClasse));
                //})
                .ForMember(x => x.TituloFinanceiro, vm =>
                {
                    vm.PreCondition(x => x.TituloFinanceiro != null);
                    vm.MapFrom(x => Mapper.Map<TituloViewModel>(x.TituloFinanceiro));
                })
                .ForMember(x => x.UsuarioCancelamento, vm =>
                {
                    vm.PreCondition(x => x.UsuarioCancelamento != null);
                    vm.MapFrom(x => Mapper.Map<UsuarioViewModel>(x.UsuarioCancelamento));
                })
                .ForMember(x => x.UsuarioAprovouDeferiuSubstituicao, vm =>
                {
                    vm.PreCondition(x => x.UsuarioAprovouDeferiuSubstituicao != null);
                    vm.MapFrom(x => Mapper.Map<UsuarioViewModel>(x.UsuarioAprovouDeferiuSubstituicao));
                });
            CreateMap<NivelOperacaoArt, NivelOperacaoArtViewModel>();
            CreateMap<AtividadeTecnicaArt, VisualizarAtividadeTecnicaArtViewModel>()
                .ForMember(x => x.UnidadeMedidaAtividadeArt, vm =>
                {
                    vm.PreCondition(x => x.UnidadeMedidaAtividadeArt != null);
                    vm.MapFrom(x => Mapper.Map<UnidadeAtividadeArtViewModel>(x.UnidadeMedidaAtividadeArt));
                })
                .ForMember(x => x.AtividadeArt, vm =>
                {
                    vm.PreCondition(x => x.AtividadeArt != null);
                    vm.MapFrom(x => Mapper.Map<AtividadeArtViewModel>(x.AtividadeArt));
                });
            CreateMap<ContratanteArt, VisualizarContratanteArtViewModel>()
                .ForMember(x => x.ObraServicoArt, vm =>
                {
                    vm.PreCondition(x => x.ObraServicoArt != null);
                    vm.MapFrom(x => Mapper.Map<VisualizarObraServicoArtViewModel>(x.ObraServicoArt));
                })
                .ForMember(x => x.ObraServicoArtMultiplaMensal, vm =>
                {
                    vm.PreCondition(x => x.ObraServicoArtMultiplaMensal != null);
                    vm.MapFrom(x => Mapper.Map<VisualizarObraServicoArtMultiplaMensalViewModel>(x.ObraServicoArtMultiplaMensal));
                })
                .ForMember(x => x.VinculoContratual, vm =>
                {
                    vm.PreCondition(x => x.VinculoContratual != null);
                    vm.MapFrom(x => Mapper.Map<VisualizarVinculoContratualViewModel>(x.VinculoContratual));
                }).ForMember(x => x.EnderecoArt, vm =>
                {
                    vm.PreCondition(x => x.EnderecoArt != null);
                    vm.MapFrom(x => Mapper.Map<EnderecoArtViewModel>(x.EnderecoArt));
                })
                .ForMember(x => x.QuantidadeAtividades, vm =>
                {
                    vm.PreCondition(x => x.QuantidadeAtividades.Any());
                    vm.MapFrom(x => Mapper.Map<List<VisualizarArtQuantidadeAtividadeContratanteViewModel>>(x.QuantidadeAtividades));
                });
            CreateMap<ObraServicoArtMultiplaMensal, VisualizarObraServicoArtMultiplaMensalViewModel>()
                .ForMember(x => x.Convenio, vm =>
                {
                    vm.PreCondition(x => x.Convenio != null);
                    vm.MapFrom(x => Mapper.Map<ConvenioViewModel>(x.Convenio));
                });
            CreateMap<ObraServicoArt, VisualizarObraServicoArtViewModel>()
                .ForMember(x => x.Enderecos, vm =>
                {
                    vm.PreCondition(x => x.Enderecos.Any());
                    vm.MapFrom(x => Mapper.Map<List<EnderecoArtViewModel>>(x.Enderecos));
                })
                .ForMember(x => x.Convenio, vm =>
                {
                    vm.PreCondition(x => x.Convenio != null);
                    vm.MapFrom(x => Mapper.Map<ConvenioViewModel>(x.Convenio));
                });
            CreateMap<TituloProfissionalArt, VisualizarTituloProfissionalArtViewModel>()
                .ForMember(x => x.DescricaoTitulo, vm =>
                {
                    vm.PreCondition(x => x.ProfissionalTitulo?.DescricaoTitulo != null);
                    vm.MapFrom(x => x.ProfissionalTitulo.DescricaoTitulo);
                });
            CreateMap<ArtMotivoIndeferimentoSubstituicaoViewModel, ArtMotivoIndeferimentoSubstituicao>();
            CreateMap<ArtMotivoIndeferimentoSubstituicao, ArtMotivoIndeferimentoSubstituicaoViewModel>();
            CreateMap<ArtSubstituicaoViewModel, ArtSubstituicao>();
            CreateMap<ArtSubstituicao, ArtSubstituicaoViewModel>();
            CreateMap<AnaliseArtSubstituicaoViewModel, ArtSubstituicao>()
                .ForMember(x => x.MotivosIndeferimento, y => y.MapFrom(z => z.MotivosIndeferimento.Select(m => new ArtMotivoIndeferimentoSubstituicao { ArtMotivoIndeferimentoSubstituicaoID = m })));
            CreateMap<ArtSubstituicao, AnaliseArtSubstituicaoViewModel>();
            CreateMap<EnderecoArt, ResultadoPesquisaEnderecoArtViewModel>()
                .ForMember(x => x.Cidade, y => y.MapFrom(z => z.Municipio != null ? z.Municipio.Nome : z.Cidade))
                .ForMember(x => x.Estado, y => y.MapFrom(z => z.Municipio != null ? z.Municipio.UnidadeFederativa.UF : z.Estado))
                .ForMember(x => x.CoordenadaGeografica, y =>
                {
                    y.Condition(z => z.CoordenadaGeografica != null);
                    y.MapFrom(z => z.CoordenadaGeografica.ToString());
                });
            CreateMap<AtividadeTecnicaArt, ResultadoPesquisaAtividadeTecnicaArtViewModel>()
                .ForMember(x => x.Quantidade, y => y.MapFrom(z => z.Quantidade ?? 0))
                .ForMember(x => x.AtividadeArtDescricao, y =>
                {
                    y.Condition(z => z.AtividadeArt != null);
                    y.MapFrom(z => z.AtividadeArt.Descricao);
                })
                .ForMember(x => x.UnidadeMedidaAtividadeArtDescricao, y =>
                {
                    y.Condition(z => z.UnidadeMedidaAtividadeArt != null);
                    y.MapFrom(z => z.UnidadeMedidaAtividadeArt.Descricao);
                });
            CreateMap<Art, ResultadoPesquisaARTViewModel>()
                .ForMember(x => x.QuantidadeArtComplementar, vw => vw.MapFrom(y => y.ComplementaresNaoSubstituidasValidas.Count()))
                .ForMember(x => x.QuantidadeArtVinculada, vw => vw.MapFrom(y => y.VinculadasValidas.Count()))
                .ForMember(x => x.CpfCnpjContratante, y => y.MapFrom(z => z.ObterCpfCnpjContratante()))
                .ForMember(x => x.NumeroSubstituta, vw => vw.MapFrom(y => y.ObterNumeroArtSubstituta()))
                .ForMember(x => x.NumeroArtSubstituida, vm => vm.MapFrom(x => x.ArtSubstituidaID.HasValue ? x.ArtSubstituida.Numero : x.NumeroArtSubstituida))
                .ForMember(x => x.Proprietario, vm =>
                {
                    vm.PreCondition(x => x.TipoArtValorID == ETipoArt.OBRA_SERVIÇO && x.Contratantes.Any(a=>a.ObraServicoArt != null));
                    vm.MapFrom(x => x.Contratantes.First().ObraServicoArt.CpfCnpjNomeProprietarioFormatado());
                })

                .ForMember(x => x.NumeroArtComplementar, vm =>
                {
                    vm.PreCondition(x => x.ArtComplementarID.HasValue);
                    vm.MapFrom(x => x.ArtComplementar.Numero);
                })
                .ForMember(x => x.NumeroArtVinculada, vm =>
                {
                    vm.PreCondition(x => x.ArtVinculadaID.HasValue);
                    vm.MapFrom(x => x.ArtVinculada.Numero);
                })
                .ForMember(x => x.TitulosStr, y => y.MapFrom(z => $"<ul>{string.Join(string.Empty, z.Titulos.Select(t => $"<li>{t.ProfissionalTitulo.DescricaoTitulo}</li>"))}</ul>"))
                .ForMember(x => x.Enderecos, y => y.MapFrom(z => Mapper.Map<List<ResultadoPesquisaEnderecoArtViewModel>>(z.EnderecosDaObra())))
                .ForMember(x => x.AtividadesTecnicas, y => y.MapFrom(z => Mapper.Map<List<ResultadoPesquisaAtividadeTecnicaArtViewModel>>(z.AtividadesTecnicas)));
            CreateMap<CubAtividadeTipoObraServicoArt, CubAtividadeTipoObraServicoArtViewModel>();
            CreateMap<CubAtividadeTipoObraServicoArtViewModel, CubAtividadeTipoObraServicoArt>();
            CreateMap<ArtSubstituicao, ResultadoPesquisaArtSubstituicaoViewModel>();
            CreateMap<TipoObraServicoArtHistorico, ResultadoConsultaDeParaTOSHistoricoViewModel>()
                .ForMember(x => x.NomeUsuarioCadastro, y => y.MapFrom(z => z.UsuarioCadastro != null ? z.UsuarioCadastro.Nome : string.Empty))
                .ForMember(x => x.NovaTOSCONFEA, y => y.MapFrom(z => z.NovoTipoObraServicoArt != null ? z.NovoTipoObraServicoArt.ObterGrupoSubGrupoObraServicoComplementoAtividade() : string.Empty));
            CreateMap<TipoObraServicoArt, ResultadoConsultaDeParaTOSViewModel>()
                .ForMember(x => x.TOSAntigaCONFEA, y => y.MapFrom(z => z.ObterGrupoSubGrupoObraServicoComplementoAtividade()))
                .ForMember(x => x.NovaTOSCONFEA, y => y.MapFrom(z => z.ObterGrupoSubGrupoObraServicoComplementoAtividadeNova()))
                .ForMember(x => x.Historicos, y => y.MapFrom(z => z.Historicos.Where(h => new[] { EAcaoTOS.Novo_De_x_Para, EAcaoTOS.Cancelamento_De_x_Para }.Contains(h.AcaoValorID))))
                .ForMember(x => x.PodeCancelarDePara, y => y.MapFrom(z => z.PodeCancelarDePara()));


            CreateMap<TipoObraServicoArt, ResultadoConsultaDeParaTOSProfissionalViewModel>()
                .ForMember(x => x.TOSAntigaCONFEA, y => y.MapFrom(z => z.ObterGrupoSubGrupoObraServicoComplementoAtividade()))
                .ForMember(x => x.NovaTOSCONFEA, y => y.MapFrom(z => z.ObterGrupoSubGrupoObraServicoComplementoAtividadeNova()));


            CreateMap<Art, ResultadoConsultaArtSolicitacaoViewModel>()
                .ForMember(x => x.Contratantes, vm =>
                {
                    vm.PreCondition(x => x.Contratantes.Any());
                    vm.MapFrom(x => x.Contratantes.Select(t => t.ToString()));
                });
        }
    }
}