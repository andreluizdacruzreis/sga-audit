# SGA 1.26.0-rc.1 — Central de Conformidade

## Uso
Acesse **Meu espaço → Central de Conformidade**. O painel apresenta cards de etapas acompanhadas, vencidas, com prazo nos próximos sete dias e sem prazo formal; gráficos de distribuição por área e por prazo; cards das áreas com pendências; e até oito prioridades com abertura do registro de origem. Não usa tabelas na apresentação.

A visão inicial é pessoal. Coordenadores ativos e administradores podem selecionar **Meu departamento**, sempre com os módulos e limites de acesso existentes. Esse escopo é o departamento do usuário atual, inclusive para administradores: não se trata de um relatório global da empresa.

Os números contam **etapas de trabalho**, não pessoas ou chamados distintos. Um chamado pode exigir conferência de desligamento e outra de privacidade. Os grupos de prazo são exclusivos entre si; aprovações e verificações podem ser etapas do mesmo processo. “Sem prazo formal” identifica ausência de prazo cadastrado, sem inventar vencimentos.

A janela de sete dias considera hoje e datas até hoje + 7, no horário de Brasília. Prazos em data valem até o fim daquele dia; prazos com hora seguem o instante registrado. O painel é uma fotografia atual, sem série histórica ou filtro por período nesta etapa. A Central de Trabalho mantém seu próprio indicador de próximos três dias.

## Dados acompanhados
- Acessos: campanhas de revisão e decisões de admissão atribuídas ao usuário/coordenador.
- Patrimônio: recolhimentos atribuídos, com assinatura e tratamento de dados ainda pendentes.
- Políticas: ciências pessoais vigentes e revisão de versões publicadas, já efetivas, sob responsabilidade do usuário ou do departamento do proprietário.
- RH e chamados: execução, checklists, privacidade e decisões de exceção autorizadas.
- Incidentes, problemas, mudanças e conhecimento: atividades, aprovações, ações e verificações de eficácia já disponíveis na Central de Trabalho.

As áreas sem etapas neste escopo não aparecem como card. Não há inventário geral de controles, contagem de todos os termos históricos sem assinatura ou avaliação automática da suficiência de evidências. “Nenhuma pendência” significa apenas ausência de etapas nas regras atuais; não comprova conformidade integral.

O botão **Consultar pendências** abre a Central de Trabalho preservando área e escopo. **Conferir registro** abre o registro específico. A revisão documental também passou a integrar a Central de Trabalho e pode abrir diretamente o documento pela sua identificação. Permissões e validações finais continuam no módulo de origem.

## Segurança e privacidade
A API requer sessão autenticada, conta ativa e consulta novamente o cadastro do coordenador antes de autorizar o escopo departamental. Alterar a URL para `scope=department` não concede autorização. Não existe `scope=all`.

Os filtros são aplicados antes da agregação no banco. Indicadores e prioridades usam a mesma consulta e uma leitura consistente. A resposta não contém arquivos, credenciais ou campos adicionais de RH; os poucos títulos e códigos exibidos seguem a visibilidade da Central de Trabalho. A resposta usa `Cache-Control: no-store`; falhas e revogações removem os cards e registros anteriores da tela.

Não foram alteradas permissões de execução, aprovadores, regras de desligamento, disponibilidade patrimonial ou retenção. Não há exportação, descarte automático, pontuação ISO/LGPD ou nova coleta de dados pessoais. O painel serve ao acompanhamento dos controles já operacionais. Matriz de controles e preparação/exportação de auditoria permanecem etapas futuras.

## Instalação e versão
Pacote incremental de fontes sobre **1.25.0-rc.1 completa ou 1.25.1-rc.1**. A correção de espaçamento dos pop-ups está incluída no CSS completo desta versão.

Não há nova migration nem SQL nesta entrega. O banco deve conter `20261024235729_AddOffboardingChecklists`, da 1.25, e suas predecessoras. Se ainda não aplicou a 1.25, utilize os SQLs corrigidos já enviados, sem o caractere BOM interno. Não crie migration para este painel.

Copie as pastas completas do ZIP para a raiz do projeto. Execute:
```powershell
cd C:\projetos\SGA_Corporativo
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\scripts\Publish-Azure.ps1 -Slot homolog
```
Execute o comando de deploy indicado pelo script com o ZIP de publicação que ele gerar; o ZIP desta entrega contém fontes e não deve ser enviado diretamente ao Azure. Atualize a página com Ctrl+F5, renove o login e confira **1.26.0-rc.1**. Após aprovação, promova o mesmo pacote validado ao outro ambiente.

## Homologação Azure
1. Com administrador, confira versão, menu e painel pessoal; selecione departamento e compare com a Central de Trabalho nesse mesmo escopo.
2. Com coordenador ativo, confira apenas o seu departamento; com operador comum, confira a ausência da opção departamental. Tente a URL da API com `scope=department` para o operador: deve ser negada.
3. Com usuário sem módulos, confira apenas pendências pessoais autorizadas, como ciências; não deve aparecer revisão gerencial de políticas, equipamentos de terceiros ou chamados confidenciais.
4. Abra uma campanha, uma ciência, um recolhimento e um documento a partir das prioridades; confira o registro correto. Use o card de área e confira o filtro/escopo na Central de Trabalho.
5. Cadastre/revise uma política publicada sob sua responsabilidade. Confira vencimento, prazo futuro e abertura direta. Uma versão futura ainda não efetiva ou obsoleta não deve gerar a revisão gerencial.
6. Conclua uma etapa na origem e atualize o painel: sua contagem deve refletir a mudança. Compare etapas, não o número de chamados distintos.
7. Retire permissões ou o papel de coordenador e renove a sessão. Confira a remoção dos dados e a negativa do escopo indevido. Teste URLs diretas.
8. Confira erro de carregamento, vazio real, resolução de celular e os pop-ups com o espaçamento corrigido.

## Verificações internas
Testes de consulta e permissões incluem tradução de agregações e ordenação para SQL PostgreSQL, separação pessoal/departamental, ausência de módulo documental, política futura, faixas de prazo e rejeição de escopo inválido. A interface foi exercitada com API simulada em desktop e celular, incluindo navegação, vazio e revogação de acesso.

A execução ponta a ponta com PostgreSQL Azure, credenciais e dados reais permanece sujeita ao roteiro acima. Os testes internos não substituem a aprovação de homologação.
