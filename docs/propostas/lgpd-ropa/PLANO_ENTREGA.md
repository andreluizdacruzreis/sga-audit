# Plano incremental — SGA 1.38.0-rc.1

## Marco 0 — Preparar e preservar

- Conferir que branch `feature/auth-local`, commit `35504f9` e builds existentes foram preservados.
- Criar `feature/lgpd-ropa` a partir dessa base, sem reescrever histórico.
- Preservar backup independente e evidência de restauração para deploy de risco.
- Abrir solicitação GMUD incluindo objetivo, aprovadores, risco, dependências e rollback.
- Alinhar quais setores/atividades entrarão no piloto, sem dados reais de titulares.

## Marco 1 — Domínio e banco

- Inspecionar `SgaDbContext`, migrations mais recentes e modelos de entidade; confirmar `Guid` ou outro identificador.
- Implementar agregados ROPA, referência a Departamentos/Usuários/Aplicações e regras de status.
- Criar migration EF Core incremental sobre o snapshot atual; não aplicar a SQL de referência diretamente.
- Adicionar testes para base legal sensível, duplicidade e conflito de revisão.

## Marco 2 — API e permissões

- Endpoints CRUD, revisão, histórico e exportação com DTOs e validação.
- Registrar módulo no controle de acesso, permissões separadas para ver/editar/revisar/aprovar/exportar.
- Integrar trilha de auditoria existente, transações e logs estruturados sem payload sensível.
- Documentação OpenAPI adaptada ao padrão real da API e testes 401/403/409/422.

## Marco 3 — UI5 e fluxo

- Inserir menu após autorização e rotas no `manifest.json`.
- Implementar listagem com filtros, formulário guiado, detalhes/histórico e caixa de revisão.
- Exibir declarações de sensibilidade e transferência internacional para revisão jurídica.
- Garantir responsividade, acessibilidade e mensagens de erro adequadas.

## Marco 4 — Relatórios e homologação

- CSV/PDF gerados sob demanda, com metadados mínimos e SHA-256; proibir armazenamento automático do documento.
- Rodar `dotnet restore`, `dotnet build`, `npm ci`, `npm run build`, testes e Gitleaks no clone limpo.
- Aplicar migration somente no banco de homologação autorizado; validar rollback em banco isolado.
- Testar fluxo com usuários distintos (autor x revisor); registrar evidências e versionar release.

## Rollback e recuperação

**Cenário somente API/UI:** implantar pacote anterior no slot de homolog e restaurar configurações anteriores mantendo a migration compatível.

**Cenário mudança no banco:** preferir mudanças aditivas/retrocompatíveis. Não presumir que `dotnet ef database update <migration-anterior>` será seguro com dados reais; para rollback destrutivo, realizar plano específico com backup e validação de restauração prévia. Nunca executar rollback automático em produção sem aprovação.

**Liberação de produção:** somente após testes, documentação e aprovações da GMUD, com janelas e responsáveis definidos.

## Entregas futuras (fora da versão 1.38.0)

1. LIA e RIPD;
2. Portal de titulares/DSAR;
3. Avaliação de fornecedores/suboperadores;
4. Incidentes de privacidade e fluxo ANPD;
5. Consentimentos, treinamentos e dashboards ampliados.
