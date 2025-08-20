namespace Wcf.Automapper.Cadastro
{
    using Application.ViewModel.Cadastro.ProfissionalSistema;
    using Application.ViewModel.Cadastro.ProfissionalSistema.Confea;
    using AutoMapper;
    using Commons.Util;
    using DataContract.ProfissionalSistema;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.Entities.Cadastro.PF.Profissional;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    public class ProfissionalSistemaMapper : Profile
    {
        public ProfissionalSistemaMapper()
        {
            CreateMap<ProfissionalTitulo, ProfissionalTituloVisualizacaoViewModel>();
            CreateMap<ProfissionalSistema, ProfissionalSimplificadoViewModel>()
                .ForMember(t => t.Cpf, vm => vm.MapFrom(x => x.CpfCnpj))
                .ForMember(p => p.TitulosValidos, o =>
                {
                    o.PreCondition(x => x.TitulosValidos.Any());
                    o.MapFrom(x => Mapper.Map<IEnumerable<ProfissionalTituloVisualizacaoViewModel>>(x.TitulosValidos));
                });
            CreateMap<ProfissionalSistema, ProfissionalParaEmissaoDeReceitaViewModel>()
                .ForMember(x => x.Cpf, y => y.MapFrom(z => z.CpfCnpj))
                .ForMember(x => x.RGOrgaoExpeditor, y => y.MapFrom(z => (z.OrgaoEmissor != null ? z.OrgaoEmissor.Sigla : string.Empty)))
                .ForMember(x => x.RGOrgaoExpeditorUF, y => y.MapFrom(z => z.UFRG))
                .ForMember(x => x.Nacionalidade, y => y.MapFrom(z => !z.EhValido ? null : !z.PaisNacionalidadeID.HasValue ? "Brasil" : z.PaisNacionalidadeID.Descricao()))
                .ForMember(x => x.UFCrea, y => y.MapFrom(z => z.UFRegistroID))
                .ForMember(x => x.RNP, y => y.MapFrom(z => z.RegistroNacionalProfissional))
                .ForMember(x => x.TitulosValidos, y => y.MapFrom(z => Mapper.Map<List<ProfissionalTituloParaEmissaoDeReceitaViewModel>>(z.TitulosValidos)))
                .ForMember(x => x.EnderecosAtivos, y => y.MapFrom(z => Mapper.Map<List<ProfissionalEnderecoParaEmissaoDeReceitaViewModel>>(z.EnderecosValidos)))
                .ForMember(x => x.Telefones, y => y.MapFrom(z => Mapper.Map<List<ProfissionalTelefoneParaEmissaoDeReceitaViewModel>>(z.Telefones)));
            CreateMap<ProfissionalTitulo, ProfissionalTituloParaEmissaoDeReceitaViewModel>()
                .ForMember(x => x.ProvisorioOuDefinitivo, y => y.MapFrom(z => z.EhProvisorio ? "Provisório" : "Definitivo"))
                .ForMember(x => x.DescricaoTitulo, y => y.MapFrom(z => z.TituloProfissional.TituloMasculino))
                .ForMember(x => x.CodigoConfea, y => y.MapFrom(z => z.TituloProfissional.Codigo))
                .ForMember(x => x.DataValidadeProvisorio, y => y.MapFrom(z => z.DataFim.DateToStr()))
                .ForMember(x => x.HabilitadoParaEmissaoReceituario, y => y.MapFrom(z => z.TituloProfissional.PodeEmitirRA));
            CreateMap<Endereco, ProfissionalEnderecoParaEmissaoDeReceitaViewModel>()
                .ForMember(x => x.Tipo, y => y.MapFrom(z => z.TipoEnderecoValorID.Descricao()))
                .ForMember(x => x.TipoEnderecoID, y => y.MapFrom(z => (int)z.TipoEnderecoValorID))
                .ForMember(x => x.Municipio, y => y.MapFrom(z => z.Municipio.Nome))
                .ForMember(x => x.MunicipioIBGE, y => y.MapFrom(z => z.Municipio.MunicipioIBGE));
            CreateMap<Telefone, ProfissionalTelefoneParaEmissaoDeReceitaViewModel>()
                .ForMember(x => x.Tipo, y => y.MapFrom(z => z.TipoTelefoneValorID.Descricao()))
                .ForMember(x => x.TipoTelefoneID, y => y.MapFrom(z => (int)z.TipoTelefoneValorID));
            CreateMap<ProfissionalParaEmissaoDeReceitaViewModel, RetornoProfissionalParaEmissaoDeReceita>()
                .ForMember(x => x.RGOrgaoExpeditorUF, y => y.MapFrom(z => z.RGOrgaoExpeditorUF.Descricao()))
                .ForMember(x => x.DataNascimento, y => y.MapFrom(z => z.DataNascimento.DateToStr()))
                .ForMember(x => x.UFCrea, y => y.MapFrom(z => z.UFCrea.Descricao()))
                .ForMember(x => x.TitulosValidos, y => y.MapFrom(z => Mapper.Map<List<RetornoProfissionalTituloParaEmissaoDeReceita>>(z.TitulosValidos)))
                .ForMember(x => x.EnderecosAtivos, y => y.MapFrom(z => Mapper.Map<List<RetornoProfissionalEnderecoParaEmissaoDeReceita>>(z.EnderecosAtivos)))
                .ForMember(x => x.Telefones, y => y.MapFrom(z => Mapper.Map<List<RetornoProfissionalTelefoneParaEmissaoDeReceita>>(z.Telefones)));
            CreateMap<ProfissionalTituloParaEmissaoDeReceitaViewModel, RetornoProfissionalTituloParaEmissaoDeReceita>();
            CreateMap<ProfissionalEnderecoParaEmissaoDeReceitaViewModel, RetornoProfissionalEnderecoParaEmissaoDeReceita>();
            CreateMap<ProfissionalTelefoneParaEmissaoDeReceitaViewModel, RetornoProfissionalTelefoneParaEmissaoDeReceita>();
            CreateMap<ProfissionalTituloVisualizacaoViewModel, ProfissionalTituloMobile>();
            CreateMap<ProfissionalSimplificadoViewModel, ProfissionalSistemaMobile>()
                .ForMember(t => t.UFRegistro, vm => vm.MapFrom(x => x.UFRegistroID.Descricao()))
                .ForMember(p => p.Titulos, o =>
                {
                    o.PreCondition(x => x.TitulosValidos.Any());
                    o.MapFrom(x => Mapper.Map<IEnumerable<ProfissionalTituloMobile>>(x.TitulosValidos));
                });
            CreateMap<ProfissionalSistemaSituacaoConfea, ProfissionalSistemaSituacaoConfeaViewModel>();
            CreateMap<ProfissionalSistemaSituacaoConfeaViewModel, ProfissionalSistemaSituacaoConfea>();
            CreateMap<ProfissionalSistemaSituacaoConfeaLogTransmissao, SituacaoConfeaLogTransmissaoViewModel>();
            CreateMap<SituacaoConfeaLogTransmissaoViewModel, ProfissionalSistemaSituacaoConfeaLogTransmissao>();
            CreateMap<ProfissionalSistema, ProfissionalTransmissaoConfeaViewModel>()
                .ForMember(t => t.SituacaoProfissionalConfeaID, vm => vm.MapFrom(x => x.ObterSituacaoConfeaBaseadaNaSituacaoEcrea()))
                .ForMember(t => t.Cpf, vm => vm.MapFrom(x => x.CpfCnpj))
                .ForMember(p => p.DataUltimoMovimentoProfissional, o =>
                {
                    o.PreCondition(x => x.Movimentos.Any());
                    o.MapFrom(x => x.Movimentos.Last().DataCadastro);
                });
            CreateMap<ProfissionalSistema, ProfissionalSistemaVistoTransmissaoConfeaViewModel>()
                .ForMember(x => x.ProfissionalSistemaID, y => y.MapFrom(z => z.PessoaID))
                .ForMember(x => x.DataVisto, y => y.MapFrom(z => z.DataRegistro ?? z.DataCadastro))
                .ForMember(x => x.Endereco, y =>
                {
                    y.PreCondition(z => z.PossuiEnderecoCorrespondenciaAtivo());
                    y.MapFrom(z => z.ObterEnderecoCorrespondencia());
                })
                .ForMember(x => x.Telefone, y =>
                {
                    y.PreCondition(z => z.TelefonesValidos.Any());
                    y.MapFrom(z => z.TelefonesValidos.FirstOrDefault(t => t.TipoTelefoneValorID == ETipoTelefone.CELULAR) ?? z.TelefonesValidos.First());
                });
        }
    }
}