# SGA 1.31.0-rc.1 — Inventário físico e conciliação

## Escopo

Acesse **Patrimônio → Inventário de Ativos → Inventário físico**. A funcionalidade acrescenta campanhas de conferência física e conciliação sobre os ativos existentes, sem substituir o cadastro, as custódias, os chamados ou as manutenções.

**Fotos são opcionais em todas as etapas.** Uma campanha pode ser conferida, regularizada, validada e concluída sem qualquer foto. Não há QR Code nesta etapa. O termo usado no produto é **dados de referência**: cópia dos registros existentes na abertura, sem relação com anexar fotografias.

Cada campanha possui um inventariante e um conferente independente, ambos ativos e com Patrimônio liberado. Quem abre é o inventariante inicial e escolhe outra pessoa para conferir. Administradores podem substituir responsáveis com justificativa; não podem ignorar a independência. Não se permite designar como novo conferente alguém que tenha capturado/executado itens ainda pendentes de revisão/validação.

A lista de campanhas e seus itens é visível somente aos responsáveis e à administração. Ter Patrimônio permite abrir uma campanha própria, mas não consultar campanhas de outras pessoas sem atribuição. O departamento e a localização delimitam os ativos; não substituem a atribuição de responsáveis.

## Abertura e dados de referência

Informe nome, conferente e prazo. O escopo opcional considera o **departamento gestor do ativo**, e não o departamento do colaborador em custódia. A unidade/localização usa o valor cadastrado no ativo. Sem filtros, inclui os ativos cadastrados, mesmo sem departamento/localização informados.

Cada campanha inclui de 1 a 5000 ativos. O conjunto de ativos e os dados de referência são obtidos em uma leitura consistente do banco: identificação, tipo, localização, situação, custódia/responsável e revisão do cadastro. Inclui ativos disponíveis, em uso, manutenção, baixa e extravio que pertençam ao escopo. Ativos adicionados depois não entram automaticamente no conjunto original; isso evita alterar silenciosamente o universo do inventário.

Movimentações e manutenção continuam funcionando. A referência inicial nunca é sobrescrita pela conferência ou pela regularização. A tela mostra separadamente dados de referência, observação física e cadastro atual. Alterações de revisão patrimonial são sinalizadas.

## Conferência manual

O inventariante pesquisa por patrimônio ou série, informa se localizou o equipamento, localização e responsável observados, condição e data da conferência, além da observação (20 a 2000 caracteres). A data deve estar entre a abertura e hoje. Pode registrar responsável observado não ativo, pois a conferência retrata a situação física encontrada, sem conceder acessos ou formalizar nova custódia.

- **Conforme:** localização/responsável coincidem com a referência e condição é bom estado.
- **Divergente:** localização, responsável ou condição indicam divergência; desgaste/dano exige providência.
- **Não localizado:** registra a ausência física sem inventar localização, condição ou responsável atual.
- **Encontrado sem cadastro:** entrada manual de patrimônio ou série e tipo; exige tratamento e não cria automaticamente um ativo.

Um item identificado como já cadastrado fora do escopo não deve ser duplicado como sem cadastro. Consulte o cadastro e, quando necessário, abra outra campanha com o escopo apropriado. Patrimônio/série repetidos na mesma campanha são recusados.

## Regularização e aprovação independente

1. A conferência segue para o conferente. O próprio autor nunca a aprova.
2. Se estiver conforme, o conferente registra decisão e valida o item.
3. Se houver divergência, o inventariante propõe uma providência: correção cadastral, entrega/devolução/transferência, manutenção, investigação de não localização, cadastro do item encontrado ou manutenção da situação com justificativa documentada.
4. O conferente aprova o **plano**, sem concluir o item nem executar alterações no patrimônio.
5. O inventariante realiza a providência no fluxo próprio do sistema ou no procedimento aplicável e registra evidência/referência. Um cadastro de item encontrado é vinculado pelo patrimônio/série depois de realmente criado no Inventário de Ativos.
6. O conferente valida a execução. Se reprovar, o item retorna para execução ou nova conferência, conforme a etapa. Decisões e valores anteriores permanecem na trilha.

**Nenhuma ação da campanha altera automaticamente cadastro, status, reservas, custódias ou manutenções.** A aprovação registra autorização; a execução deve ocorrer no fluxo próprio e a validação final depende da avaliação humana da evidência. Uma referência escrita não verifica automaticamente o conteúdo de um documento externo.

O fluxo tem os estados A conferir, Aguardando conferente, Providência aprovada, Regularização aguardando validação e Validado. Inventariante e conferente precisam ser pessoas diferentes. A troca de responsáveis não autoriza alguém a validar sua própria captura ou execução anterior.

## Fotos opcionais e histórico

Se desejar, use **Anexar foto (opcional)** em um item ainda não validado. São permitidas até três fotos PNG/JPEG de até 5 MB cada por item, no total histórico. A assinatura do formato é verificada, o conteúdo é armazenado com hash SHA256 e o download exige autenticação e acesso à campanha. Fotografias não são usadas como requisito de conclusão.

Fotos permanecem históricas, inclusive em reconferências; não há substituição ou exclusão neste fluxo. O original é armazenado: antes de enviar, evite pessoas, documentos sensíveis ou metadados que não sejam necessários à finalidade. Os downloads são anexos autenticados e não pré-visualização pública. A conferência não depende de análise automática da imagem.

Histórico de conferências e decisões preserva observações, planos, evidências e decisões anteriores. A tela mostra os 100 eventos mais recentes por item; a trilha geral de auditoria mantém os demais. As fotografias são dados opcionais separados do registro de conferência.

## Progresso e conclusão

Cards mostram total de itens, conferências já registradas, divergências identificadas e itens validados. Gráficos mostram cobertura de validação e distribuição por etapa. Divergências históricas continuam contadas depois de regularizadas, enquanto o estado mostra se o tratamento foi concluído. A contagem de conferidos representa itens com alguma captura registrada; um item devolvido para nova conferência continua tendo esse histórico, mas não é validado.

Filtros por situação e patrimônio/série afetam a lista; indicadores representam o conjunto completo da campanha. Campanhas e itens usam páginas de 20. Datas de prazo em atraso são destacadas.

Somente o conferente conclui uma campanha, com justificativa e todos os itens validados. Se um cadastro ou movimentação mudar depois da validação, o inventariante solicita **nova conferência** do item, preservando a referência inicial. O encerramento revalida as revisões sob bloqueio de leitura dos ativos, impedindo concluir em uma janela concorrente de movimentação.

Campanhas encerradas permanecem históricas: movimentações futuras não reabrem nem invalidam automaticamente sua conclusão. O cadastro atual pode ser diferente da validação histórica. O cancelamento exige justificativa e preserva registros; não apaga nem regulariza pendências automaticamente.

## Instalação em homologação

Pacote incremental sobre o **código completo 1.30.0-rc.1**. Extraia na raiz `C:\projetos\SGA_Corporativo`, substituindo os arquivos correspondentes. Este é um ZIP de fontes; não o publique diretamente na Azure.

Faça backup do banco de homologação. A nova migration é **20261025150914_AddPhysicalAssetInventory**, já incluída com Designer e snapshot. **Não execute migrations add** nem insira registros em `__EFMigrationsHistory` manualmente.

Escolha uma rota:

- Banco já na 1.30: execute inteiro `docs/SGA-1.31.0-rc.1-Migration.sql`.
- Se houver migrações anteriores faltantes: use `docs/SGA-1.31.0-rc.1-Atualizacao-Acumulada.sql` em vez do delta.
- Alternativamente, com a conexão de homologação configurada, na pasta backend execute `dotnet ef database update --project src/SGA.Infrastructure --startup-project src/SGA.Api`.

Ambos os SQL são transacionais, idempotentes e UTF-8 sem BOM. Se ocorrer erro, execute ROLLBACK separadamente e investigue o primeiro erro. Não há novas variáveis de ambiente.

Na raiz, gere a publicação e execute o comando de deploy indicado pelo script:

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\scripts\Publish-Azure.ps1 -Slot homolog
```

Confirme **1.31.0-rc.1**, valide em homologação e depois promova o mesmo artefato de publicação ao outro ambiente.

## Roteiro de homologação

- Abra campanha pequena com dois usuários distintos autorizados. Confira ativos/referências, sem alteração nas custódias e manutenções existentes.
- Confira um item conforme e valide com o outro usuário, **sem anexar fotos**.
- Registre localização/responsável divergente; proponha providência e aprove o plano com o conferente. Execute pelo fluxo próprio, registre evidência e faça a validação independente.
- Reprove uma conferência e uma execução; confira retorno à etapa correta e preservação do histórico.
- Registre item não localizado e encontrado sem cadastro. Para cadastro autorizado, crie o ativo pelo cadastro próprio e depois registre execução. Não deve criar automaticamente patrimônio a partir da campanha.
- Movimente um ativo após abertura e confirme referência preservada e alerta de mudança. Movimente após validação e confirme bloqueio de conclusão até nova conferência.
- Conclua sem fotos. Após conclusão, movimente um ativo e confira que a campanha continua histórica, sem reabertura automática.
- Opcionalmente, anexe foto PNG/JPEG e teste download autenticado, limite de tamanho e limite de três fotos. Não deve bloquear nenhuma etapa quando não houver anexo.
- Teste duas sessões com revisão antiga e usuário não atribuído: gravações desatualizadas devem ser recusadas e a campanha alheia não deve ser exibida.
- Valide cancelamento e substituição de responsáveis pela administração, preservando a independência e a trilha.

## Verificação da entrega

Compilação, testes automatizados, migrações e sintaxe SQL são verificados na entrega. A aplicação real no PostgreSQL Azure, a validação visual e o fluxo entre operadores dependem de homologação. Nenhum deploy foi realizado nesta entrega. A trilha apoia auditorias sem representar certificação automática de normas ou armazenamento imutável contra administradores do banco.
