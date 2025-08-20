namespace Application.ViewModel.Art.Emissao
{
    using Domain.Logic.ConstantTypes.Art;

    public class EmissaoArtMenuViewModel
    {
        private const string _controllerArt = "Art";
        private const string _controllerArtCargoFuncao = "ArtCargoFuncao";
        private const string _controllerArtMultiplaMensal = "ArtMultiplaMensal";
        private const string _controllerArtObraServico = "ArtObraServico";
        private const string _actionDadosContratante = "DadosContratante";
        private const string _actionAtividadeTecnica = "Atividade";
        private const string _actionDeclaracoesEntidadeClasseLei = "DeclaracoesEntidadeClasseLei";
        private const string _actionConfirmacaoEmissao = "ConfirmacaoEmissao";

        public int ArtID { get; set; }
        public int PassoAtual { get; set; }
        public int MaiorPasso { get; set; }
        public ETipoArt TipoArtValorID { get; set; }
        public bool LiberarMenu(int passo)
        {
            switch (TipoArtValorID)
            {
                case ETipoArt.OBRA_SERVIÇO:
                    return LiberarMenuObraServico(passo);
                case ETipoArt.MULTIPLA_MENSAL:
                    return LiberarMenuMultiplaMensal(passo);
                case ETipoArt.CARGO__FUNÇÃO:
                    return LiberarMenuCargoFuncao(passo);
            }

            return false;
        }

        public string ObterControllerPorPasso(int passo)
        {
            switch (TipoArtValorID)
            {
                case ETipoArt.CARGO__FUNÇÃO:
                    return ObterControllerPorPassoCargoFuncao(passo);
                case ETipoArt.MULTIPLA_MENSAL:
                    return ObterControllerPorPassoMultiplaMensal(passo);
                case ETipoArt.OBRA_SERVIÇO:
                    return ObterControllerPorPassoObraServico(passo);
            }

            return string.Empty;
        }

        public string ObterActionPorPasso(int passo)
        {
            switch (TipoArtValorID)
            {
                case ETipoArt.CARGO__FUNÇÃO:
                    return ObterActionPorPassoCargoFuncao(passo);
                case ETipoArt.MULTIPLA_MENSAL:
                    return ObterActionPorPassoMultiplaMensal(passo);
                case ETipoArt.OBRA_SERVIÇO:
                    return ObterActionPorPassoObraServico(passo);
            }

            return string.Empty;
        }

        private string ObterControllerPorPassoCargoFuncao(int passo)
        {
            switch ((EPassoArtCargoFuncao)passo)
            {
                case EPassoArtCargoFuncao.Passo_2________Vínculo_Contratual:
                    return _controllerArtCargoFuncao;
                case EPassoArtCargoFuncao.Passo_1________Dados_do_Contratante:
                case EPassoArtCargoFuncao.Passo_3________Atividade_Técnica:
                case EPassoArtCargoFuncao.Passo_4________Observação_______Entidade_Classe_______Declaração_Lei_9__________307__96_e_Decreto_5__________296__04:
                case EPassoArtCargoFuncao.Passo_5________Confirmação_Emissão:
                    return _controllerArt;
                default:
                    return _controllerArtCargoFuncao;
            }

            
        }
        private string ObterControllerPorPassoMultiplaMensal(int passo)
        {
            switch ((EPassoArtMultiplaMensal)passo)
            {
                case EPassoArtMultiplaMensal.Passo_1________Vínculo_Contratual:
                case EPassoArtMultiplaMensal.Passo_3________Contratantes:
                case EPassoArtMultiplaMensal.Passo_4________Quantidades_para_as_Atividades:
                    return _controllerArtMultiplaMensal;
                case EPassoArtMultiplaMensal.Passo_2________Atividade_Técnica:
                case EPassoArtMultiplaMensal.Passo_5________Observação_______Entidade_Classe_______Declaração_Lei_9__________307__96_e_Decreto_5__________296__04:
                case EPassoArtMultiplaMensal.Passo_6________Confirmação_Emissão:
                    return _controllerArt;
                default:
                    return _controllerArtMultiplaMensal;
            }
        }
        private string ObterControllerPorPassoObraServico(int passo)
        {
            switch ((EPassoArtObraServico)passo)
            {
                case EPassoArtObraServico.Passo_1________Tipo_Participação_Técnica:
                case EPassoArtObraServico.Passo_2________Empresa_Contratada:
                case EPassoArtObraServico.Passo_4________Dados_da_Obra__Serviço:
                case EPassoArtObraServico.Passo_7________Declaração_de_Existência_ou_não_de_SUBEMPREITADA:
                    return _controllerArtObraServico;
                case EPassoArtObraServico.Passo_3________Dados_do_Contratante:
                case EPassoArtObraServico.Passo_5________Atividade_Técnica:
                case EPassoArtObraServico.Passo_6________Observação_______Entidade_Classe_______Declaração_Lei_9__________307__96_e_Decreto_5__________296__04:
                case EPassoArtObraServico.Passo_8________Confirmação_Emissão:
                    return _controllerArt;
                default:
                    return _controllerArtObraServico;
            }
        }
        private string ObterActionPorPassoCargoFuncao(int passo)
        {
            switch ((EPassoArtCargoFuncao)passo)
            {
                case EPassoArtCargoFuncao.Passo_1________Dados_do_Contratante:
                    return _actionDadosContratante;
                case EPassoArtCargoFuncao.Passo_2________Vínculo_Contratual:
                    return "EmitirVinculoContratual";
                case EPassoArtCargoFuncao.Passo_3________Atividade_Técnica:
                    return _actionAtividadeTecnica;
                case EPassoArtCargoFuncao.Passo_4________Observação_______Entidade_Classe_______Declaração_Lei_9__________307__96_e_Decreto_5__________296__04:
                    return _actionDeclaracoesEntidadeClasseLei;
                case EPassoArtCargoFuncao.Passo_5________Confirmação_Emissão:
                    return _actionConfirmacaoEmissao;
                default: return _actionDadosContratante;
            }
        }
        private string ObterActionPorPassoMultiplaMensal(int passo)
        {
            switch ((EPassoArtMultiplaMensal)passo)
            {
                case EPassoArtMultiplaMensal.Passo_1________Vínculo_Contratual:
                    return "Empresa";
                case EPassoArtMultiplaMensal.Passo_2________Atividade_Técnica:
                    return _actionAtividadeTecnica;
                case EPassoArtMultiplaMensal.Passo_3________Contratantes:
                    return "Contratante";
                case EPassoArtMultiplaMensal.Passo_4________Quantidades_para_as_Atividades:
                    return "Quantidade";
                case EPassoArtMultiplaMensal.Passo_5________Observação_______Entidade_Classe_______Declaração_Lei_9__________307__96_e_Decreto_5__________296__04:
                    return _actionDeclaracoesEntidadeClasseLei;
                case EPassoArtMultiplaMensal.Passo_6________Confirmação_Emissão:
                    return _actionConfirmacaoEmissao;
                default:
                    return "Empresa";
            }
        }
        private string ObterActionPorPassoObraServico(int passo)
        {

            switch ((EPassoArtObraServico)passo)
            {
                case EPassoArtObraServico.Passo_1________Tipo_Participação_Técnica:
                    return "TipoParticipacaoTecnica";
                case EPassoArtObraServico.Passo_2________Empresa_Contratada:
                    return "EmpresaContratada";
                case EPassoArtObraServico.Passo_3________Dados_do_Contratante:
                    return _actionDadosContratante;
                case EPassoArtObraServico.Passo_4________Dados_da_Obra__Serviço:
                    return "DadosObraServico";
                case EPassoArtObraServico.Passo_5________Atividade_Técnica:
                    return _actionAtividadeTecnica;
                case EPassoArtObraServico.Passo_6________Observação_______Entidade_Classe_______Declaração_Lei_9__________307__96_e_Decreto_5__________296__04:
                    return _actionDeclaracoesEntidadeClasseLei;
                case EPassoArtObraServico.Passo_7________Declaração_de_Existência_ou_não_de_SUBEMPREITADA:
                    return "DeclaracaoSubEmpreitada";
                case EPassoArtObraServico.Passo_8________Confirmação_Emissão:
                    return _actionConfirmacaoEmissao;
                default:
                    return "TipoParticipacaoTecnica";
            }
        }
        private bool LiberarMenuCargoFuncao(int passo)
        {
            switch ((EPassoArtCargoFuncao)passo)
            {
                case EPassoArtCargoFuncao.Passo_1________Dados_do_Contratante:
                    return ArtID > 0;
                case EPassoArtCargoFuncao.Passo_2________Vínculo_Contratual:
                    return MaiorPasso >= 1;
                case EPassoArtCargoFuncao.Passo_3________Atividade_Técnica:
                    return MaiorPasso >= 2;
                case EPassoArtCargoFuncao.Passo_4________Observação_______Entidade_Classe_______Declaração_Lei_9__________307__96_e_Decreto_5__________296__04:
                    return MaiorPasso >= 3;
                case EPassoArtCargoFuncao.Passo_5________Confirmação_Emissão:
                    return MaiorPasso >= 4;
            }

            return false;
        }
        private bool LiberarMenuMultiplaMensal(int passo)
        {
            switch ((EPassoArtMultiplaMensal)passo)
            {
                case EPassoArtMultiplaMensal.Passo_1________Vínculo_Contratual:
                    return ArtID > 0;
                case EPassoArtMultiplaMensal.Passo_2________Atividade_Técnica:
                    return MaiorPasso >= 1;
                case EPassoArtMultiplaMensal.Passo_3________Contratantes:
                    return MaiorPasso >= 2;
                case EPassoArtMultiplaMensal.Passo_4________Quantidades_para_as_Atividades:
                    return MaiorPasso >= 3;
                case EPassoArtMultiplaMensal.Passo_5________Observação_______Entidade_Classe_______Declaração_Lei_9__________307__96_e_Decreto_5__________296__04:
                    return MaiorPasso >= 4;
                case EPassoArtMultiplaMensal.Passo_6________Confirmação_Emissão:
                    return MaiorPasso >= 5;
            }

            return false;
        }
        private bool LiberarMenuObraServico(int passo)
        {
            switch ((EPassoArtObraServico)passo)
            {
                case EPassoArtObraServico.Passo_1________Tipo_Participação_Técnica:
                    return ArtID > 0;
                case EPassoArtObraServico.Passo_2________Empresa_Contratada:
                    return MaiorPasso >= 1;
                case EPassoArtObraServico.Passo_3________Dados_do_Contratante:
                    return MaiorPasso >= 2;
                case EPassoArtObraServico.Passo_4________Dados_da_Obra__Serviço:
                    return MaiorPasso >= 3;
                case EPassoArtObraServico.Passo_5________Atividade_Técnica:
                    return MaiorPasso >= 4;
                case EPassoArtObraServico.Passo_6________Observação_______Entidade_Classe_______Declaração_Lei_9__________307__96_e_Decreto_5__________296__04:
                    return MaiorPasso >= 5;
                case EPassoArtObraServico.Passo_7________Declaração_de_Existência_ou_não_de_SUBEMPREITADA:
                    return MaiorPasso >= 6;
                case EPassoArtObraServico.Passo_8________Confirmação_Emissão:
                    return MaiorPasso >= 7;
            }

            return false;
        }
    }
}