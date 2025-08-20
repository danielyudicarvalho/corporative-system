namespace Wcf.Automapper
{
    using Application.ViewModel.Receituario.Visualizar;
    using Application.ViewModel.Art.Visualizar;
    using Application.ViewModel.Receituario.Externa;
    using Application.ViewModel.Receituario.Externa.Visualizar;
    using AutoMapper;
    using Commons.Util;
    using DataContract.ReceituarioService;
    using Domain.Logic.Entities.Receituario;
    using Domain.Logic.Entities.Receituario.Externa;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;
    internal class ReceitaMapper : Profile
    {
        public ReceitaMapper()
        {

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
            
            CreateMap<VisualizarReceitaAgronomicaRecomendacaoTecnicaViewModel, ConsultaReceita.RecomendacaoTecnica>()
                    .ForMember(r => r.Diagnostico, opt => opt.MapFrom(x =>  x.DiagnosticoDescricao))
                    .ForMember(r => r.Classe, opt => opt.MapFrom(x => x.ClasseAgronomicaDescricao))
                    .ForMember(r => r.ClasseToxicologica, opt => opt.MapFrom(x => x.ClasseToxicologicaDescricao))
                    .ForMember(r => r.ModalidadeAplicacao, opt => opt.MapFrom(x =>  x.ModalidadeDescricao))
                    .ForMember(r => r.UnidadeDose, opt => opt.MapFrom(x => x.UnidadeMedidaDose))
                    .ForMember(r => r.UnidadeVolumeCalda, opt => opt.MapFrom(x => x.UnidadeMedidaVolumeCalda))
                    .ForMember(r => r.Produto, opt => opt.MapFrom(x => x.ProdutoDescricao));
            CreateMap<VisualizarReceitaAgronomicaViewModel, ConsultaReceita>()
                .ForMember(r => r.NumeroReceita, opt => opt.MapFrom(x => x.NumeroReceita))
                .ForMember(r => r.UFRegistro, opt => opt.MapFrom(x => x.UFRegistroID.Descricao()))
                .ForMember(r => r.NumeroRegistro, opt => opt.MapFrom(x => x.NumeroRegistro))
                .ForMember(r => r.NumeroVisto, opt => opt.MapFrom(x => x.NumeroVisto))
                .ForMember(r => r.TituloProfissional, opt => opt.MapFrom(x => x.TituloProfissional))
                .ForMember(r => r.Produtor, opt => opt.MapFrom(x => x.NomeProdutor))
                .ForMember(r => r.CpfCnpjProdutor, opt => opt.MapFrom(x => x.CpfCnpjProdutor))
                .ForMember(r => r.InscricaoEstadual, opt => opt.MapFrom(x => x.InscricaoEstadual))
                .ForMember(r => r.Propriedade, opt => opt.MapFrom(x => x.Propriedade))
                .ForMember(r => r.Localizacao, opt => opt.MapFrom(x => x.Localizacao))
                .ForMember(r => r.Municipio, opt => opt.MapFrom(x => x.MunicipioProdutor))
                .ForMember(r => r.Cultura, opt => opt.MapFrom(x => x.CulturaDescricao))
                .ForMember(r => r.LocalDescarte, opt => opt.MapFrom(x => x.LocalDescarte))
                .ForMember(x => x.LogradouroProfissional, o =>
                {
                    o.Condition(p => p.EnderecoCorrespondencia != null);
                    o.MapFrom(x => x.EnderecoCorrespondencia.Logradouro);
                })
                .ForMember(x => x.NumeroEnderecoProfissional, o =>
                {
                    o.Condition(p => p.EnderecoCorrespondencia != null);
                    o.MapFrom(x => x.EnderecoCorrespondencia.Numero);
                })
                .ForMember(x => x.NumeroEnderecoProfissional, o =>
                {
                    o.Condition(p => p.EnderecoCorrespondencia != null);
                    o.MapFrom(x => x.EnderecoCorrespondencia.Numero);
                })
                .ForMember(x => x.CepProfissional, o =>
                {
                    o.Condition(p => p.EnderecoCorrespondencia != null);
                    o.MapFrom(x => x.EnderecoCorrespondencia.Cep);
                })
                .ForMember(x => x.BairroProfissional, o =>
                {
                    o.Condition(p => p.EnderecoCorrespondencia != null);
                    o.MapFrom(x => x.EnderecoCorrespondencia.Bairro);
                })
                .ForMember(x => x.MunicipioProfissional, o =>
                {
                    o.Condition(p => p.EnderecoCorrespondencia != null);
                    o.MapFrom(x => x.EnderecoCorrespondencia.MunicipioNome);

                })
                .ForMember(r => r.RecomendacoesTecnicas, vw => vw.MapFrom(y => from re in y.RecomendacoesTecnicas select Mapper.Map<ConsultaReceita.RecomendacaoTecnica>(re)));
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
            CreateMap<ReceitaAgroExternaSituacaoMensagem, VisualizarReceitaAgroExternaSituacaoMensagemViewModel>()
                .ForMember(x => x.Mensagem, mp => mp.MapFrom(y => y.MensagemValidacao.Mensagem))
                .ForMember(x => x.GrupoMensagemValorID, mp => mp.MapFrom(y => y.MensagemValidacao.GrupoMensagemValorID));
            CreateMap<ReceitaAgroExterna, RetornoReceitaAgroExternaViewModel>()
                .ForMember(x => x.Situacao, y => y.MapFrom(z => z.EhValido ? z.SituacaoValorID.Descricao() : string.Empty))
                .ForMember(x => x.Status, y => y.MapFrom(z => z.EhValido ? ETipoMensagem.SUCESSO.Descricao() : ETipoMensagem.ERRO_DE_VALIDAÇÃO.Descricao()))
                .ForMember(x => x.Mensagens, y =>
                {
                    y.Condition(z => !z.EhValido);
                    y.MapFrom(z => Mapper.Map<List<RetornoReceitaAgroExternaMensagemViewModel>>(z.ObterMensagens()));
                });
            CreateMap<ReceitaAgroExterna, RetornoConsultaReceitaAgroExternaViewModel>()
                .ForMember(x => x.NumeroReceita, y => y.MapFrom(z => z.EhValido && z.ReceitaCrea.Any() ? z.ReceitaCrea.Last().NumeroReceita : string.Empty))
                .ForMember(x => x.Situacao, y => y.MapFrom(z => z.SituacaoValorID.Descricao()))
                .ForMember(x => x.Mensagens, y =>
                {
                    y.Condition(z => !z.EhValido);
                    y.MapFrom(z => Mapper.Map<List<RetornoReceitaAgroExternaMensagemViewModel>>(z.ObterMensagens()));
                });

            CreateMap<ReceitaAgronomica, VisualizarArtReceitaAgronomicaViewModel>();

            CreateMap<VisualizarReceitaAgroExternaRecomendacaoTecnicaViewModel, ReceitaAgroExternaRecomendacaoTecnica>();
            CreateMap<VisualizarReceitaAgroExternaViewModel, ReceitaAgroExterna>();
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
        }
    }
}