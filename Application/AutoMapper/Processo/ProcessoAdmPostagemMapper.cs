namespace Application.AutoMapper.Processo
{
    using Commons.Util;
    using Domain.Logic.Entities.Cadastro.Arquivo;
    using Domain.Logic.Entities.Cadastro.Postagem;
    using Domain.Logic.Entities.Postagem;
    using Domain.Logic.Entities.Processo.Administrativo;
    using Domain.Logic.Entities.Processo.Administrativo.Documento;
    using Domain.Logic.Entities.Processo.Administrativo.Postagem;
    using global::AutoMapper;
    using System.Collections.Generic;
    using System.Linq;
    using ViewModel.Cadastro.Componentes.Endereco;
    using ViewModel.Cadastro.Postagem;
    using ViewModel.Processo.Administrativo.Postagem;
    using ViewModel.Processo.Administrativo.Postagem.AR;
    using ViewModel.Processo.Administrativo.Postagem.Consulta;
    using ViewModel.Processo.Administrativo.Postagem.Relatorio;
    using ViewModel.Processo.Administrativo.Postagem.Vincular;
    using static System.DateTime;

    public class ProcessoAdmPostagemMapper : Profile
    {
        public ProcessoAdmPostagemMapper()
        {
            CreateMap<ProcessoAdmPostagem, ResultadoConsultaProcessoAdmPostagemViewModel>()
                .ForMember(x => x.NumeroProtocolo, y => y.MapFrom(z => z.ProcessoAdministrativo.NumeroProtocoloFormatado))
                .ForMember(x => x.SituacaoProcesso, y => y.MapFrom(z => z.ProcessoAdministrativo.SituacaoValorID))
                .ForMember(x => x.Area, y => y.MapFrom(z => z.AreaCadastro.Descricao))
                .ForMember(x => x.SituacaoPostagemPermiteInformarNumeroAR, y => y.MapFrom(z => z.SituacaoAtualPermiteInformarNumeroAR()))
                .ForMember(x => x.TituloDocumento, y =>
                {
                    y.PreCondition(z => z.ProcessoAdmDocumento != null);
                    y.MapFrom(z => z.ProcessoAdmDocumento.Titulo);
                })
                .ForMember(x => x.UsuarioCadastroDocumento, y =>
                {
                    y.PreCondition(z => z.ProcessoAdmDocumento != null);
                    y.MapFrom(z => z.ProcessoAdmDocumento.UsuarioCadastro.ToString());
                })
                .ForMember(x => x.AreaAtualProcessoAdm, y =>
                {
                    y.PreCondition(z => z.ProcessoAdministrativo.AreaAtual != null);
                    y.MapFrom(z => z.ProcessoAdministrativo.AreaAtual.ToString());
                })
                .ForMember(x => x.NumeroAR, y =>
                {
                    y.PreCondition(z => z.UltimoControlePostagem != null);
                    y.MapFrom(z => z.UltimoControlePostagem.NumeroAR);
                })
                .ForMember(x => x.MunicipioNome, y =>
                {
                    y.PreCondition(z => z.UltimoControlePostagem != null);
                    y.MapFrom(z => z.UltimoControlePostagem.Municipio.Descricao);
                })
                .ForMember(x => x.DataPostagem, y =>
                {
                    y.PreCondition(z => z.UltimoControlePostagem != null);
                    y.MapFrom(z => z.UltimoControlePostagem.DataPostagem);
                })
                .ForMember(x => x.DataDevolucao, y =>
                {
                    y.PreCondition(z => z.UltimoControlePostagem != null);
                    y.MapFrom(z => z.UltimoControlePostagem.DataDevolucao);
                })
                .ForMember(p => p.MotivosDevolucao, o =>
                {
                    o.PreCondition(x => x.UltimoControlePostagem != null && x.UltimoControlePostagem.MotivosDevolucaoAR.Any());
                    o.MapFrom(x => x.UltimoControlePostagem.MotivosDevolucaoAR.Select(m => m.Descricao).ToList());
                })
                .ForMember(x => x.NomeInteressado, y => y.MapFrom(z => z.Pessoa.Nome))
                .ForMember(x => x.CpfCnpjInteressado, y => y.MapFrom(z => z.Pessoa.CpfCnpj));
            CreateMap<ProcessoAdmInteressado, ResultadoPesquisaVincularControlePostagemInteressadoViewModel>()
                .ForMember(x => x.PossuiVinculoControlePostagem, y => y.MapFrom(z => !z.ProcessoAdministrativo.ProcessosAutoInfracao.Any() ? z.ProcessoAdministrativo.PossuiVinculoControlePostagemAtivo(z.CpfCnpj)
                : z.ProcessoAdministrativo.ProcessosAutoInfracao.Last().PossuiVinculoControlePostagemAtivo(z.CpfCnpj)));
            CreateMap<ProcessoAdministrativo, ResultadoPesquisaVincularControlePostagemViewModel>()
                .ForMember(x => x.Interessados, y => y.MapFrom(z => Mapper.Map<List<ResultadoPesquisaVincularControlePostagemInteressadoViewModel>>(z.InteressadosAtivos)));
            CreateMap<ProcessoAdmInteressado, VincularControlePostagemViewModel>()
                .ForMember(x => x.Endereco, y =>
                {
                    y.Condition(z => z.ProcessoAdministrativo.ProcessosAutoInfracao.Any() || z.Pessoa != null && z.Pessoa.PossuiEnderecoCorrespondenciaAtivo());
                    y.MapFrom(z => z.ProcessoAdministrativo.ProcessosAutoInfracao.Any() ? Mapper.Map<EnderecoViewModel>(z.ProcessoAdministrativo.ProcessosAutoInfracao.Last().Endereco) : Mapper.Map<EnderecoViewModel>(z.Pessoa.ObterEnderecoCorrespondencia()));
                });
            CreateMap<ProcessoAdmPostagem, InformarPublicacaoDiarioOficialViewModel>()
                .ForMember(x => x.NumeroProtocoloFormatado, y =>
                {
                    y.PreCondition(z => z.ProcessoAdministrativo != null);
                    y.MapFrom(z => z.ProcessoAdministrativo.NumeroProtocoloFormatado);
                })
                .ForMember(x => x.CpfCnpjInteressado, y =>
                {
                    y.PreCondition(z => z.Pessoa != null);
                    y.MapFrom(z => z.Pessoa.CpfCnpj);
                })
                .ForMember(x => x.NomeInteressado, y =>
                {
                    y.PreCondition(z => z.Pessoa != null);
                    y.MapFrom(z => z.Pessoa.Nome);
                });
            CreateMap<InformarPublicacaoDiarioOficialViewModel, ProcessoAdmPostagem>()
                .ForMember(x => x.ProcessoAdmDocumentoDiarioOficial, y => y.MapFrom(z => new ProcessoAdmDocumento { Anexo = Mapper.Map<Anexo>(z.Anexo) }));
            CreateMap<ProcessoAdmPostagem, InformarNumeroARProcessoAdmViewModel>()
                .ForMember(x => x.NumeroProtocoloFormatado, y =>
                {
                    y.PreCondition(z => z.ProcessoAdministrativo != null);
                    y.MapFrom(z => z.ProcessoAdministrativo.NumeroProtocoloFormatado);
                })
                .ForMember(p => p.Enderecos, o =>
                {
                    o.Condition(x => x.Pessoa != null && x.Pessoa.EnderecosValidos.Any());
                    o.MapFrom(x => Mapper.Map<List<VisualizarEnderecoViewModel>>(x.Pessoa.EnderecosValidos));
                })
                .ForMember(x => x.CpfCnpj, y =>
                {
                    y.PreCondition(z => z.Pessoa != null);
                    y.MapFrom(z => z.Pessoa.CpfCnpj);
                })
                .ForMember(x => x.Nome, y =>
                {
                    y.PreCondition(z => z.Pessoa != null);
                    y.MapFrom(z => z.Pessoa.Nome);
                });
            CreateMap<InformarNumeroARProcessoAdmViewModel, ControlePostagem>()
                .ForMember(x => x.NumeroAR, y => y.MapFrom(z => z.NumeroAR.RemoveMascara().RemoveEspacoVazio()))
                .ForMember(x => x.Cep, y =>
                {
                    y.PreCondition(z => z.Endereco != null);
                    y.MapFrom(z => z.Endereco.Cep.RemoveMascara());
                })
                .ForMember(x => x.Logradouro, y =>
                {
                    y.PreCondition(z => z.Endereco != null && !z.Endereco.EhCaixaPostal);
                    y.MapFrom(z => z.Endereco.Logradouro);
                })
                .ForMember(x => x.Bairro, y =>
                {
                    y.PreCondition(z => z.Endereco != null && !z.Endereco.EhCaixaPostal);
                    y.MapFrom(z => z.Endereco.Bairro);
                })
                .ForMember(x => x.Numero, y =>
                {
                    y.PreCondition(z => z.Endereco != null && !z.Endereco.EhCaixaPostal);
                    y.MapFrom(z => z.Endereco.Numero);
                })
                .ForMember(x => x.Complemento, y =>
                {
                    y.PreCondition(z => z.Endereco != null && !z.Endereco.EhCaixaPostal);
                    y.MapFrom(z => z.Endereco.Complemento);
                })
                .ForMember(x => x.CaixaPostal, y =>
                {
                    y.PreCondition(z => z.Endereco != null);
                    y.MapFrom(z => z.Endereco.CaixaPostal);
                })
                .ForMember(x => x.MunicipioID, y =>
                {
                    y.PreCondition(z => z.Endereco != null);
                    y.MapFrom(z => z.Endereco.MunicipioEnderecoID);
                });
            CreateMap<ProcessoAdmPostagem, ResulatadoConsultaGerarRelatorioPostagemProcessoAdmViewModel>()
                .ForMember(x => x.NumeroProtocoloFormatado, y => y.MapFrom(z => z.ProcessoAdministrativo.NumeroProtocoloFormatado))
                .ForMember(x => x.NumeroAR, y =>
                {
                    y.PreCondition(z => z.UltimoControlePostagem != null);
                    y.MapFrom(z => z.UltimoControlePostagem.NumeroARComMascara);
                })
                .ForMember(x => x.TituloDocumento, y =>
                {
                    y.PreCondition(z => z.ProcessoAdmDocumento != null);
                    y.MapFrom(z => z.ProcessoAdmDocumento.Titulo);
                })
                .ForMember(x => x.UsuarioCadastroDocumento, y =>
                {
                    y.PreCondition(z => z.ProcessoAdmDocumento != null);
                    y.MapFrom(z => z.ProcessoAdmDocumento.UsuarioCadastro.ToString());
                })
                .ForMember(x => x.EnderecoCompleto, y =>
                {
                    y.PreCondition(z => z.UltimoControlePostagem != null);
                    y.MapFrom(z => z.UltimoControlePostagem.EnderecoCompleto);
                })
                .ForMember(x => x.MaoPropria, y =>
                {
                    y.PreCondition(z => z.UltimoControlePostagem != null);
                    y.MapFrom(z => z.UltimoControlePostagem.MaoPropria);
                })
                .ForMember(x => x.Nome, y => y.MapFrom(z => z.Pessoa.Nome))
                .ForMember(x => x.CpfCnpj, y => y.MapFrom(z => z.Pessoa.CpfCnpj));
            CreateMap<ReceberARProcessoAdmViewModel, ReceberAR>()
                .ForMember(x => x.RecebeuAR, y =>
                {
                    y.PreCondition(z => z.RecebeuAR.HasValue);
                    y.MapFrom(z => (int)z.RecebeuAR.Value);
                })
                .ForMember(x => x.Anexo, t => t.MapFrom(v => Mapper.Map<Anexo>(v.Anexo)));
            CreateMap<ProcessoAdmPostagem, ReceberARProcessoAdmViewModel>()
                .ForMember(x => x.NumeroAR, y => y.MapFrom(z => z.UltimoControlePostagem != null ? z.UltimoControlePostagem.NumeroARComMascara : string.Empty))
                .ForMember(x => x.DataCadastroAR, y => y.MapFrom(z => z.UltimoControlePostagem != null ? z.UltimoControlePostagem.DataCadastroAR : MinValue))
                .ForMember(x => x.DataRecebimento, y => y.MapFrom(z => z.UltimoControlePostagem != null ? z.UltimoControlePostagem.DataRecebimento : MinValue))
                .ForMember(x => x.NumeroProtocoloFormatado, y => y.MapFrom(z => z.ProcessoAdministrativo.NumeroProtocoloFormatado));
            CreateMap<ProcessoAdmPostagem, VisualizarProcessoAdmPostagemViewModel>()
                .ForMember(x => x.NumeroProtocolo, y => y.MapFrom(z => z.ProcessoAdministrativo.NumeroProtocoloFormatado))
                .ForMember(x => x.AreaCadastro, y => y.MapFrom(z => z.AreaCadastro.Descricao))
                .ForMember(x => x.PessoaNome, y => y.MapFrom(z => z.Pessoa.Nome))
                .ForMember(x => x.UsuarioCadastro, y => y.MapFrom(z => z.UsuarioCadastro.Nome))
                .ForMember(x => x.UsuarioAtualizacao, y =>
                {
                    y.PreCondition(z => z.UsuarioAtualizacaoID.HasValue);
                    y.MapFrom(z => z.UsuarioAtualizacao.Nome);
                })
                .ForMember(x => x.Postagens, y =>
                {
                    y.PreCondition(z => z.ControleDePostagens.Any());
                    y.MapFrom(z => Mapper.Map<List<VisualizarControlePostagemViewModel>>(z.ControleDePostagens));
                })
                .ForMember(x => x.SituacaoPostagemPermiteInformarNumeroAR, y => y.MapFrom(z => z.SituacaoAtualPermiteInformarNumeroAR()))
                .ForMember(x => x.SituacaoPostagemPermiteCancelarAR, y => y.MapFrom(z => z.SituacaoAtualPermiteCancelarNumeroAR()))
                .ForMember(x => x.NumeroARComMascara, y =>
                {
                    y.PreCondition(z => z.UltimoControlePostagem != null);
                    y.MapFrom(z => z.UltimoControlePostagem.NumeroARComMascara);
                });
        }
    }
}