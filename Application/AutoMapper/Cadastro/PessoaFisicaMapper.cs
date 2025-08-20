namespace Application.AutoMapper.Cadastro
{
    using Domain.Logic.ConstantTypes;
    using global::AutoMapper;
    using Commons.Util;
    using Domain.Logic.Entities.Administracao;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.Entities.Cadastro.PF;
    using System.Collections.Generic;
    using System.Linq;
    using ViewModel.Cadastro.Componentes.Endereco;
    using ViewModel.Cadastro.Componentes.Telefone;
    using ViewModel.Cadastro.Pessoa;
    using ViewModel.Cadastro.Pessoa.Simplificada.PF;
    using Application.ViewModel.Cadastro.Pessoa.Fisica;
    using Application.ViewModel.Cadastro.Pessoa.Fisica.Visualizar;
    public partial class CadastroMapper
    {
        public void MapearPessoaFisica()
        {

            CreateMap<PessoaFisica, PessoaFiscalizacaoViewModel>();

            CreateMap<PessoaFisica, AniversarianteViewModel>()
                .ForMember(p => p.AvatarArquivoID, o =>
                {
                    o.PreCondition(x => x.Usuarios.Any());
                    o.MapFrom(x => x.Usuarios.First().AvatarArquivoID);
                });

            CreateMap<PesquisaPessoaFisicaViewModel, PessoaFisica>();
            CreateMap<PessoaFisica,ResultadoPesquisaPessoaFisicaViewModel>();

            CreateMap<PessoaFisicaViewModel, PessoaFisica>()
                .ForMember(x => x.CpfCnpj, vw => vw.MapFrom(y => y.CpfCnpj.RemoveMascara()))
                .ForMember(x => x.UFRG, vw => vw.MapFrom(y => y.EUFRG))
                .ForMember(v => v.Telefones, opt =>
                {
                    opt.PreCondition(x => x.TelefoneViewModel.Telefones.Any());
                    opt.MapFrom(s => s.TelefoneViewModel.Telefones);
                })
                .ForMember(v => v.Enderecos, opt =>
                {
                    opt.PreCondition(x => x.EnderecoViewModel.Enderecos.Any());
                    opt.MapFrom(s => s.EnderecoViewModel.Enderecos);
                });
            CreateMap<PessoaFisica, PessoaFisicaViewModel>()
                .ForMember(x => x.EUFRG, vw => vw.MapFrom(y => y.UFRG))
                .ForMember(x => x.UFNaturalidadeID, y => y.MapFrom(z => z.MunicipioNaturalidade != null ? (EUF)z.MunicipioNaturalidade.UnidadeFederativaID : (EUF?)null))
                .ForMember(x => x.NomeMunicipioNaturalidade, y => y.MapFrom(z => z.MunicipioNaturalidade != null ? z.MunicipioNaturalidade.Nome : string.Empty))
                .ForMember(x => x.NomeOrgaoEmissor, y => y.MapFrom(z => z.OrgaoEmissor != null ? z.OrgaoEmissor.Nome : string.Empty))
                .ForMember(p => p.TelefoneViewModel, o =>
                {
                    o.PreCondition(x => x.TelefonesValidos.Any());
                    o.MapFrom(x => new TelefoneViewModel { Telefones = x.TelefonesValidos.ToList() });
                })
                .ForMember(p => p.EnderecoViewModel, o =>
                {
                    o.PreCondition(x => x.EnderecosValidos.Any());
                    o.MapFrom(x => new EnderecoViewModel { Enderecos = x.EnderecosValidos.ToList() });
                })
                .ForMember(x => x.ContasBancarias, y => y.MapFrom(z => z.ContasBancariasAtivas));
            CreateMap<PessoaFisicaRegistroViewModel, PessoaFisica>()
                .ForMember(x => x.CpfCnpj, vw => vw.MapFrom(y => y.CpfCnpj.RemoveMascara()))
                .ForMember(x => x.UFRG, vw => vw.MapFrom(y => y.EUFRG))
                .ForMember(v => v.Enderecos, opt =>
                {
                    opt.Condition(x => x.EnderecoViewModel.Enderecos.Any());
                    opt.MapFrom(s => s.EnderecoViewModel.Enderecos);
                });

            CreateMap<PessoaFisicaRegistroViewModel, PessoaFisicaViewModel>();
            CreateMap<PessoaFisicaViewModel, PessoaFisicaRegistroViewModel>();

            CreateMap<PessoaFisica, PessoaFisicaRegistroViewModel>()
                .ForMember(x => x.EUFRG, vw => vw.MapFrom(y => y.UFRG))
                .ForMember(x => x.UFNaturalidadeID, y => y.MapFrom(z => z.MunicipioNaturalidade != null ? (EUF)z.MunicipioNaturalidade.UnidadeFederativaID : (EUF?)null))
                .ForMember(p => p.TelefoneViewModel, o =>
                {
                    o.PreCondition(x => x.TelefonesValidos.Any());
                    o.MapFrom(x => new TelefoneViewModel { Telefones = x.TelefonesValidos.ToList() });
                })
                .ForMember(p => p.EnderecoViewModel, o =>
                {
                    o.PreCondition(x => x.EnderecosValidos.Any());
                    o.MapFrom(x => new EnderecoViewModel { Enderecos = x.EnderecosValidos.ToList() });
                });
            CreateMap<PessoaFisicaSimplificadaViewModel, PessoaFisica>()
                .ForMember(x => x.CpfCnpj, y => y.MapFrom(z => z.Cpf.RemoveMascara()))
                .ForMember(x => x.Enderecos, y =>
                {
                    y.Condition(z => z.Endereco != null || z.Enderecos.Any());
                    y.MapFrom(z => z.Endereco != null ? new List<Endereco> { Mapper.Map<Endereco>(z.Endereco) } : Mapper.Map<List<Endereco>>(z.Enderecos));
                })
                .ForMember(x => x.Telefones, y =>
                {
                    y.Condition(z => z.Telefone != null || z.Telefones.Any());
                    y.MapFrom(z => z.Telefone != null ? new List<Telefone> { Mapper.Map<Telefone>(z.Telefone) } : Mapper.Map<List<Telefone>>(z.Telefones));
                });

            CreateMap<PessoaFisicaSimplificadaGovBrViewModel, PessoaFisica>()
                .ForMember(x => x.CpfCnpj, y => y.MapFrom(z => z.Cpf.RemoveMascara()))
                .ForMember(x => x.Enderecos, y =>
                {
                    y.Condition(z => z.Endereco != null || z.Enderecos.Any());
                    y.MapFrom(z => z.Endereco != null ? new List<Endereco> { Mapper.Map<Endereco>(z.Endereco) } : Mapper.Map<List<Endereco>>(z.Enderecos));
                })
                .ForMember(x => x.Telefones, y =>
                {
                    y.Condition(z => z.Telefone != null || z.Telefones.Any());
                    y.MapFrom(z => z.Telefone != null ? new List<Telefone> { Mapper.Map<Telefone>(z.Telefone) } : Mapper.Map<List<Telefone>>(z.Telefones));
                });

            CreateMap<PessoaFisica, PessoaFisicaSimplificadaViewModel>()
                .ForMember(x => x.PossuiUsuario, y => y.MapFrom(z => z.PossuiUsuarioGrupoAcessoPerfilAtivo()))
                .ForMember(x => x.Enderecos, y => y.MapFrom(z => z.EnderecosValidos))
                .ForMember(x => x.Telefones, y => y.MapFrom(z => z.TelefonesValidos));
            CreateMap<PessoaFisica, VisualizarPessoaFisicaViewModel>()
                .ForMember(v => v.AtualizacoesCadastraisAtivas, opt =>
                {
                    opt.PreCondition(x => x.AtualizacoesCadastraisComSituacao(ESituacaoAtualizacaoCadastral.ATIVO).Any());
                    opt.MapFrom(s => s.AtualizacoesCadastraisComSituacao(ESituacaoAtualizacaoCadastral.ATIVO).ToList());
                })
                .ForMember(x => x.EUFRG, vw => vw.MapFrom(y => y.UFRG))
                .ForMember(x => x.UFNaturalidadeID, y => y.MapFrom(z => z.MunicipioNaturalidade != null ? (EUF)z.MunicipioNaturalidade.UnidadeFederativaID : (EUF?)null))
                .ForMember(x => x.NomeMunicipioNaturalidade, y => y.MapFrom(z => z.MunicipioNaturalidade != null ? z.MunicipioNaturalidade.Nome : string.Empty))
                .ForMember(x => x.UFEleitoralID, y => y.MapFrom(z => z.MunicipioEleitoral != null ? (EUF)z.MunicipioEleitoral.UnidadeFederativaID : (EUF?)null))
                .ForMember(x => x.NomeMunicipioEleitoral, y => y.MapFrom(z => z.MunicipioEleitoral != null ? z.MunicipioEleitoral.Nome : string.Empty))
                .ForMember(x => x.NomeOrgaoEmissor, y => y.MapFrom(z => z.OrgaoEmissor != null ? z.OrgaoEmissor.Nome : string.Empty))
                .ForMember(x => x.Enderecos, y => y.MapFrom(z => z.EnderecosValidos))
                .ForMember(x => x.Telefones, y => y.MapFrom(z => z.TelefonesValidos))
                .ForMember(x => x.ContasBancarias, y => y.MapFrom(z => z.ContasBancariasAtivas))
                .ForMember(x => x.ChavesPix, y => y.MapFrom(z => z.ChavesPixAtivas))
                .ForMember(x => x.Solicitacoes, y => y.MapFrom(z => z.SolicitacoesComProtocolo))
                .ForMember(x => x.ProcessosAtendimento, y => y.MapFrom(z => z.SolicitacoesComProcesso.Select(s => s.Processo)))
                .ForMember(x => x.DividasAtiva, y => y.MapFrom(z => z.DividasAtivaValidas));
            CreateMap<PessoaArea, VisualizarPessoaAreaViewModel>();

            CreateMap<AtualizacaoCadastralPessoaFisicaViewModel, PessoaFisica>()
                .ForMember(x => x.CpfCnpj, vw => vw.MapFrom(y => y.CpfCnpj.RemoveMascara()))
                .ForMember(v => v.Telefones, opt =>
                {
                    opt.PreCondition(x => x.TelefoneViewModel.Telefones.Any());
                    opt.MapFrom(s => s.TelefoneViewModel.Telefones);
                })
                .ForMember(v => v.Enderecos, opt =>
                {
                    opt.Condition(x => x.EnderecoViewModel.Enderecos.Any());
                    opt.MapFrom(s => s.EnderecoViewModel.Enderecos);
                });
            CreateMap<PessoaFisica, AtualizacaoCadastralPessoaFisicaViewModel>()
                .ForMember(p => p.TelefoneViewModel, o =>
                {
                    o.PreCondition(x => x.TelefonesValidos.Any());
                    o.MapFrom(x => new TelefoneViewModel {Telefones = x.TelefonesValidos.ToList()});
                })
                .ForMember(p => p.EnderecoViewModel, o =>
                {
                    o.PreCondition(x => x.EnderecosValidos.Any());
                    o.MapFrom(x => new EnderecoViewModel {Enderecos = x.EnderecosValidos.ToList()});
                });

            CreateMap<PessoaAtualizacaoCadastral, VisualizarPessoaAtualizacaoCadastralViewModel>()
                .ForMember(x => x.Descricao, y => y.MapFrom(z => z.Calendario.Descricao))
                .ForMember(x => x.DataInicio, y => y.MapFrom(z => z.Calendario.DataInicio))
                .ForMember(x => x.DataFim, y => y.MapFrom(z => z.Calendario.DataFim))
                .ForMember(p => p.Enderecos, o =>
                {
                    o.PreCondition(x => x.Enderecos.Any());
                    o.MapFrom(x => x.Enderecos.Select(a=>a.ToString()));
                })
                .ForMember(p => p.Telefones, o =>
                {
                    o.PreCondition(x => x.Telefones.Any());
                    o.MapFrom(x => x.Telefones.Select(a => a.ToString()));
                });
        }
    }
}