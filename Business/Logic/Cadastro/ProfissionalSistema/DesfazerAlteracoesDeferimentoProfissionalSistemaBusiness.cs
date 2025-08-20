using Domain.Logic.ConstantTypes.Cadastro.PF;

namespace Business.Logic.Cadastro.ProfissionalSistema
{
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Atendimento;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.Entities.Atendimento;
    using Domain.Logic.Entities.Cadastro.PF.Profissional;
    using System.Linq;

    public partial class ProfissionalSistemaBusiness
    {
        public void DesfazerAlteracoesDeferimento(Processo processo, int areaResponsavelProcessoID)
        {
            var profissional = Obter(processo.Solicitacao.PessoaID);
            var areaResponsavelProcesso = processo.AreasResponsaveisAtivas.First(arp => arp.AreaResponsavelProcessoID == areaResponsavelProcessoID);

            switch ((EServicoPF)processo.Solicitacao.ServicoID)
            {
                case EServicoPF.Conversão_de_Registro_Provisório_para_Registro_Definitivo:
                    DesfazerAlteracoesConversaoDeRegistroProvisorioParaRegistroDefinitivo(processo, profissional, areaResponsavelProcesso);
                    break;
                case EServicoPF.Desconto_Portador_de_Doença_Grave_:
                case EServicoPF.Desconto_por_Tempo_de_Registro_no_Sistema_Confea__Crea______35_anos_Masculino_e_30_anos_Feminino______:
                    DesfazerAlteracoesDescontoPorDoencaOuTempoDeRegistroNoConfea(processo, profissional);
                    break;
                //case EServicoPF.Anotação_de_Curso:
                case EServicoPF.Inclusão_de_Novo_Título:
                    DesfazerAlteracoesInclusaoDeNovoTitulo(processo, profissional, areaResponsavelProcesso);
                    break;
                case EServicoPF.Interrupção_de_Registro:
                    DesfazerAlteracoesInterrupcaoDeRegistro(processo, profissional);
                    break;
                case EServicoPF.Prorrogação_da_Validade_de_Registro_Provisório:
                    DesfazerAlteracoesProrrogacaoDaValidadeDeRegistroProvisorio(processo, profissional, areaResponsavelProcesso);
                    break;
                case EServicoPF.Reabilitação_do_Registro_Definitivo_____validade_________:
                    DesfazerAlteracoesReabilitacaoDoRegistroDefinitivo(processo, profissional);
                    break;
                case EServicoPF.Registro:
                case EServicoPF.Registro_Definitivo__________Diplomados_no_exterior:
                    DesfazerAlteracoesRegistroOuRegistroDefinitivoDiplomadosNoExterior(processo, profissional, areaResponsavelProcesso);
                    break;
                case EServicoPF.Revisão_de_Atribuição:
                    DesfazerAlteracoesRevisaoDeAtribuicao(processo, profissional, areaResponsavelProcesso);
                    break;
            }
        }

        private void DesfazerAlteracoesRevisaoDeAtribuicao(Processo processo, ProfissionalSistema profissional, AreaResponsavelProcesso areaResponsavelProcesso)
        {
            var profissionalTitulo = profissional.TitulosValidos.First(t => t.TituloProfissionalID == areaResponsavelProcesso.TituloProfissionalID);
            profissionalTitulo.AtribuirSituacao(ESituacaoProfissionalTitulo.INATIVO, UsuarioLogado.UsuarioID);
            profissional.Titulos.Add(new ProfissionalTitulo
            {
                Atribuicao = profissionalTitulo.TituloPai.Atribuicao,
                PossuiGeorreferenciamento = profissionalTitulo.TituloPai.PossuiGeorreferenciamento,
                DataCadastro = DataInicioOperacao,
                DataFim = profissionalTitulo.TituloPai.DataFim,
                DataColacaoConclusaoCurso = profissionalTitulo.TituloPai.DataColacaoConclusaoCurso,
                InstituicaoCursoID = profissionalTitulo.TituloPai.InstituicaoCursoID,
                PessoaID = profissionalTitulo.TituloPai.PessoaID,
                ProfissionalTituloPaiID = profissionalTitulo.ProfissionalTituloID,
                Restricao = profissionalTitulo.TituloPai.Restricao,
                SituacaoValorID = ESituacaoProfissionalTitulo.ATIVO,
                TituloProfissional = profissionalTitulo.TituloPai.TituloProfissional,
                TituloProfissionalID = profissionalTitulo.TituloPai.TituloProfissionalID,
                ExercicioCadastro = profissionalTitulo.ExercicioCadastro,
                ProcessoID = processo.ProcessoID,
                UsuarioCadastroID = UsuarioLogado.UsuarioID
            });
            EhValido = repository.Atualizar(profissional);
            if (EhValido)
                AdicionarMensagem($"{((EServicoPF)processo.Solicitacao.ServicoID).Descricao()} do Título {profissionalTitulo.DescricaoTitulo} d{(profissional.TipoSexoID == ETipoSexo.MASCULINO ? "o" : "a")} Profissional {profissional.Nome} desfeita com sucesso!", ETipoMensagem.SUCESSO);
            else
            {
                LimparMensagem(ETipoMensagem.SUCESSO);
                AdicionarMensagem($"Erro ao desfazer a {((EServicoPF)processo.Solicitacao.ServicoID).Descricao()} do Título {profissionalTitulo.DescricaoTitulo} d{(profissional.TipoSexoID == ETipoSexo.MASCULINO ? "o" : "a")} Profissional {profissional.Nome}!", ETipoMensagem.ERRO);
            }
        }
        private void DesfazerAlteracoesRegistroOuRegistroDefinitivoDiplomadosNoExterior(Processo processo, ProfissionalSistema profissional, AreaResponsavelProcesso areaResponsavelProcesso)
        {
            foreach (var item in profissional.Titulos.Where(t => t.TituloProfissionalID == areaResponsavelProcesso.TituloProfissionalID))
            {
                item.AtribuirSituacao(ESituacaoProfissionalTitulo.INATIVO, UsuarioLogado.UsuarioID);
            }

            if (profissional.TitulosValidos.Any(tv => tv.TituloProfissional.NivelFormacaoID == ENivelFormacao.ESPECIALIZAÇÃO) && !profissional.TitulosValidos.Any(tv => new[] { ENivelFormacao.GRADUAÇÃO, ENivelFormacao.TECNÓLOGO }.Contains(tv.TituloProfissional.NivelFormacaoID)))
            {
                foreach (var profissionalTituloID in profissional.TitulosValidos.Where(tv => tv.TituloProfissional.NivelFormacaoID == ENivelFormacao.ESPECIALIZAÇÃO).Select(x => x.ProfissionalTituloID).ToList())
                {
                    var titulo = profissional.TitulosValidos.First(tv => tv.ProfissionalTituloID == profissionalTituloID);
                    titulo.AtribuirSituacao(ESituacaoProfissionalTitulo.INATIVO, UsuarioLogado.UsuarioID);
                }
            }

            if (profissional.Titulos.All(t => t.SituacaoValorID == ESituacaoProfissionalTitulo.INATIVO))
            {
                if (profissional.SituacaoProfissionalValorID != ESituacaoProfissionalSistema.INATIVO)
                {
                    profissional.SituacaoProfissionalValorID = ESituacaoProfissionalSistema.INATIVO;
                    profissional.MotivoSituacaoValorID = EMotivoSituacaoProfissionalSistema.INDEFERIMENTO;
                    profissional.AdicionarMovimento(EAcaoProfissionalSistema.Atualiza_Situação, UsuarioLogado.UsuarioID);
                }

                AdicionarMensagem($"{((EServicoPF)processo.Solicitacao.ServicoID).Descricao()} d{(profissional.TipoSexoID == ETipoSexo.MASCULINO ? "o" : "a")} Profissional {profissional.Nome} inativo com sucesso!", ETipoMensagem.SUCESSO);
            }

            profissional.AtribuirDataAtualizacaoUsuarioAtualizacaoID(UsuarioLogado.UsuarioID);
            EhValido = repository.Atualizar(profissional);
            if (EhValido) return;

            LimparMensagem(ETipoMensagem.SUCESSO);
            AdicionarMensagem($"Erro ao desfazer o {((EServicoPF)processo.Solicitacao.ServicoID).Descricao()} d{(profissional.TipoSexoID == ETipoSexo.MASCULINO ? "o" : "a")} Profissional {profissional.Nome}!", ETipoMensagem.ERRO);
        }
        private void DesfazerAlteracoesReabilitacaoDoRegistroDefinitivo(Processo processo, ProfissionalSistema profissional)
        {
            if (profissional.SituacaoProfissionalValorID != ESituacaoProfissionalSistema.INATIVO)
            {
                profissional.SituacaoProfissionalValorID = ESituacaoProfissionalSistema.INATIVO;
                profissional.MotivoSituacaoValorID = EMotivoSituacaoProfissionalSistema.INTERRUPÇÃO_DE_REGISTRO;
                profissional.AdicionarMovimento(EAcaoProfissionalSistema.Atualiza_Situação, UsuarioLogado.UsuarioID);
            }
            profissional.AtribuirDataAtualizacaoUsuarioAtualizacaoID(UsuarioLogado.UsuarioID);
            EhValido = repository.Atualizar(profissional);
            if (EhValido)
                AdicionarMensagem($"{((EServicoPF)processo.Solicitacao.ServicoID).Descricao()} d{(profissional.TipoSexoID == ETipoSexo.MASCULINO ? "o" : "a")} Profissional {profissional.Nome} desfeita com sucesso!", ETipoMensagem.SUCESSO);
            else
            {
                LimparMensagem(ETipoMensagem.SUCESSO);
                AdicionarMensagem($"Erro ao desfazer o {((EServicoPF)processo.Solicitacao.ServicoID).Descricao()} d{(profissional.TipoSexoID == ETipoSexo.MASCULINO ? "o" : "a")} Profissional {profissional.Nome}!", ETipoMensagem.ERRO);
            }
        }
        private void DesfazerAlteracoesProrrogacaoDaValidadeDeRegistroProvisorio(Processo processo, ProfissionalSistema profissional, AreaResponsavelProcesso areaResponsavelProcesso)
        {
            var profissionalTitulo = profissional.Titulos.Last(t => t.TituloProfissionalID == areaResponsavelProcesso.TituloProfissionalID && t.SituacaoValorID == ESituacaoProfissionalTitulo.ATIVO);
            profissionalTitulo.AtribuirSituacao(ESituacaoProfissionalTitulo.INATIVO, UsuarioLogado.UsuarioID);

            profissional.Titulos.Add(new ProfissionalTitulo
            {
                Atribuicao = profissionalTitulo.TituloPai.Atribuicao,
                PossuiGeorreferenciamento = profissionalTitulo.TituloPai.PossuiGeorreferenciamento,
                DataCadastro = DataInicioOperacao,
                DataFim = profissionalTitulo.TituloPai.DataFim,
                DataColacaoConclusaoCurso = profissionalTitulo.TituloPai.DataColacaoConclusaoCurso,
                InstituicaoCursoID = profissionalTitulo.TituloPai.InstituicaoCursoID,
                PessoaID = profissionalTitulo.TituloPai.PessoaID,
                ProfissionalTituloPaiID = profissionalTitulo.ProfissionalTituloID,
                Restricao = profissionalTitulo.TituloPai.Restricao,
                SituacaoValorID = ESituacaoProfissionalTitulo.ATIVO,
                TituloProfissional = profissionalTitulo.TituloPai.TituloProfissional,
                TituloProfissionalID = profissionalTitulo.TituloPai.TituloProfissionalID,
                ExercicioCadastro = profissionalTitulo.ExercicioCadastro,
                ProcessoID = processo.ProcessoID,
                UsuarioCadastroID = UsuarioLogado.UsuarioID
            });
            EhValido = repository.Atualizar(profissional);
            if (EhValido)
                AdicionarMensagem($"{((EServicoPF)processo.Solicitacao.ServicoID).Descricao()} {profissionalTitulo.DescricaoTitulo} d{(profissional.TipoSexoID == ETipoSexo.MASCULINO ? "o" : "a")} Profissional {profissional.Nome} desfeita com sucesso!", ETipoMensagem.SUCESSO);
            else
            {
                LimparMensagem(ETipoMensagem.SUCESSO);
                AdicionarMensagem($"Erro ao desfazer a {((EServicoPF)processo.Solicitacao.ServicoID).Descricao()} {profissionalTitulo.DescricaoTitulo} d{(profissional.TipoSexoID == ETipoSexo.MASCULINO ? "o" : "a")} Profissional {profissional.Nome}!", ETipoMensagem.ERRO);
            }
        }
        private void DesfazerAlteracoesInterrupcaoDeRegistro(Processo processo, ProfissionalSistema profissional)
        {
            if (profissional.SituacaoProfissionalValorID == ESituacaoProfissionalSistema.INATIVO)
            {
                DesfazerInterrupcaoDeRegistro(profissional);
                profissional.AtribuirDataAtualizacaoUsuarioAtualizacaoID(UsuarioLogado.UsuarioID);
                EhValido = repository.Atualizar(profissional);
            }

            if (EhValido)
                AdicionarMensagem($"{((EServicoPF)processo.Solicitacao.ServicoID).Descricao()} d{(profissional.TipoSexoID == ETipoSexo.MASCULINO ? "o" : "a")} Profissional {profissional.Nome} desfeita com sucesso!", ETipoMensagem.SUCESSO);
            else
            {
                LimparMensagem(ETipoMensagem.SUCESSO);
                AdicionarMensagem($"Erro ao desfazer a {((EServicoPF)processo.Solicitacao.ServicoID).Descricao()} d{(profissional.TipoSexoID == ETipoSexo.MASCULINO ? "o" : "a")} Profissional {profissional.Nome}!", ETipoMensagem.ERRO);
            }
        }
        private void DesfazerAlteracoesInclusaoDeNovoTitulo(Processo processo, ProfissionalSistema profissional, AreaResponsavelProcesso areaResponsavelProcesso)
        {
            var profissionalTitulo = profissional.Titulos.Last(t => t.TituloProfissionalID == areaResponsavelProcesso.TituloProfissionalID && t.SituacaoValorID == ESituacaoProfissionalTitulo.ATIVO);
            profissionalTitulo.AtribuirSituacao(ESituacaoProfissionalTitulo.INATIVO, UsuarioLogado.UsuarioID);

            if (profissional.TitulosValidos.Any(tv => tv.TituloProfissional.NivelFormacaoID == ENivelFormacao.ESPECIALIZAÇÃO) && !profissional.TitulosValidos.Any(tv => new[] { ENivelFormacao.GRADUAÇÃO, ENivelFormacao.TECNÓLOGO }.Contains(tv.TituloProfissional.NivelFormacaoID)))
            {
                foreach (var profissionalTituloID in profissional.TitulosValidos.Where(tv => tv.TituloProfissional.NivelFormacaoID == ENivelFormacao.ESPECIALIZAÇÃO).Select(x => x.ProfissionalTituloID).ToList())
                {
                    var titulo = profissional.TitulosValidos.First(tv => tv.ProfissionalTituloID == profissionalTituloID);
                    titulo.AtribuirSituacao(ESituacaoProfissionalTitulo.INATIVO, UsuarioLogado.UsuarioID);
                }
            }

            EhValido = repository.Atualizar(profissional);
            if (EhValido)
                AdicionarMensagem($"{((EServicoPF)processo.Solicitacao.ServicoID).Descricao()} {profissionalTitulo.DescricaoTitulo} d{(profissional.TipoSexoID == ETipoSexo.MASCULINO ? "o" : "a")} Profissional {profissional.Nome} desfeita com sucesso!", ETipoMensagem.SUCESSO);
            else
            {
                LimparMensagem(ETipoMensagem.SUCESSO);
                AdicionarMensagem($"Erro ao desfazer a {((EServicoPF)processo.Solicitacao.ServicoID).Descricao()} {profissionalTitulo.DescricaoTitulo} d{(profissional.TipoSexoID == ETipoSexo.MASCULINO ? "o" : "a")} Profissional {profissional.Nome}!", ETipoMensagem.ERRO);
            }
        }
        private void DesfazerAlteracoesDescontoPorDoencaOuTempoDeRegistroNoConfea(Processo processo, ProfissionalSistema profissional)
        {
            if(profissional.DataInicioDesconto == null) return;

            profissional.DataInicioDesconto = null;
            profissional.TipoDataDeDescontoValorID = null;

            profissional.AdicionarMovimento(EAcaoProfissionalSistema.Tipo_de_Desconto,UsuarioLogado.UsuarioID);

            if(profissional.EhValido)
                EhValido = repository.Atualizar(profissional);
            else
                AdicionarQuebrasDeRegra(profissional.ObterMensagens());

            if (EhValido)
                AdicionarMensagem($"{((EServicoPF)processo.Solicitacao.ServicoID).Descricao()} d{(profissional.TipoSexoID == ETipoSexo.MASCULINO ? "o" : "a")} Profissional {profissional.Nome} desfeito com sucesso!", ETipoMensagem.SUCESSO);
            else
            {
                LimparMensagem(ETipoMensagem.SUCESSO);
                AdicionarMensagem($"Erro ao desfazer o {((EServicoPF)processo.Solicitacao.ServicoID).Descricao()} d{(profissional.TipoSexoID == ETipoSexo.MASCULINO ? "o" : "a")} Profissional {profissional.Nome}!", ETipoMensagem.ERRO);
            }
        }
        private void DesfazerAlteracoesConversaoDeRegistroProvisorioParaRegistroDefinitivo(Processo processo, ProfissionalSistema profissional, AreaResponsavelProcesso areaResponsavelProcesso)
        {
            var profissionalTitulo = profissional.Titulos.Last(t => t.TituloProfissionalID == areaResponsavelProcesso.TituloProfissionalID && t.SituacaoValorID == ESituacaoProfissionalTitulo.ATIVO);
            profissionalTitulo.AtribuirSituacao(ESituacaoProfissionalTitulo.INATIVO, UsuarioLogado.UsuarioID);
            profissional.Titulos.Add(new ProfissionalTitulo
            {
                Atribuicao = profissionalTitulo.TituloPai.Atribuicao,
                PossuiGeorreferenciamento = profissionalTitulo.TituloPai.PossuiGeorreferenciamento,
                DataCadastro = DataInicioOperacao,
                DataFim = profissionalTitulo.TituloPai.DataFim,
                DataColacaoConclusaoCurso = profissionalTitulo.TituloPai.DataColacaoConclusaoCurso,
                InstituicaoCursoID = profissionalTitulo.TituloPai.InstituicaoCursoID,
                PessoaID = profissionalTitulo.TituloPai.PessoaID,
                ProfissionalTituloPaiID = profissionalTitulo.ProfissionalTituloID,
                Restricao = profissionalTitulo.TituloPai.Restricao,
                SituacaoValorID = ESituacaoProfissionalTitulo.ATIVO,
                TituloProfissional = profissionalTitulo.TituloPai.TituloProfissional,
                TituloProfissionalID = profissionalTitulo.TituloPai.TituloProfissionalID,
                ExercicioCadastro = profissionalTitulo.ExercicioCadastro,
                ProcessoID = processo.ProcessoID,
                UsuarioCadastroID = UsuarioLogado.UsuarioID
            });
            EhValido = repository.Atualizar(profissional);

            if (EhValido)
                AdicionarMensagem($"{((EServicoPF)processo.Solicitacao.ServicoID).Descricao()} {profissionalTitulo.DescricaoTitulo} d{(profissional.TipoSexoID == ETipoSexo.MASCULINO ? "o" : "a")} Profissional {profissional.Nome} desfeita com sucesso!", ETipoMensagem.SUCESSO);
            else
            {
                LimparMensagem(ETipoMensagem.SUCESSO);
                AdicionarMensagem($"Erro ao desfazer a {((EServicoPF)processo.Solicitacao.ServicoID).Descricao()} {profissionalTitulo.DescricaoTitulo} d{(profissional.TipoSexoID == ETipoSexo.MASCULINO ? "o" : "a")} Profissional {profissional.Nome}!", ETipoMensagem.ERRO);
            }
        }
        private void DesfazerInterrupcaoDeRegistro(ProfissionalSistema profissional)
        {
            if (profissional.MotivoSituacaoValorID == EMotivoSituacaoProfissionalSistema.FALECIMENTO)
            {
                var usuario = profissional.Usuarios.FirstOrDefault();
                usuario?.Ativar(UsuarioLogado.UsuarioID);
            }

            profissional.AtivarProfissional(UsuarioLogado.UsuarioID);
        }
    }
}