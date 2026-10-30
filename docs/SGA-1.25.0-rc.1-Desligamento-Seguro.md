# SGA 1.25.0-rc.1 — Desligamento seguro

## Escopo e uso
O checklist reúne bloqueio lógico no SGA, recolhimento dos bens, documentação e conferência do tratamento de dados. Ele não bloqueia contas externas, não executa apagamento remoto e não valida assinatura eletrônica criptograficamente.

Novos chamados de desligamento recebem o checklist. Chamados anteriores abertos podem iniciar o controle explicitamente pela tela do chamado. Não existe preenchimento retroativo automático dos encerrados. Férias conservam seu fluxo próprio.

No chamado de RH, abra o checklist de desligamento. Confira o funcionário e a data efetiva, execute a tratativa de RH na data definida e atribua os recolhimentos com responsável e prazo. A desativação lógica não espera a devolução física nem o preenchimento da análise de privacidade.

O responsável patrimonial usa **Patrimônio → Equipamentos → Recolhimentos**, ou a pendência na Central de Trabalho. Ele recebe uma referência REC independente: o detalhe delegado não apresenta o código, motivo, título ou comentários do chamado confidencial de RH. O funcionário desligado não pode acessar esse chamado nem confirmar a própria devolução. A delegação não concede acesso ao módulo Chamados; as permissões gerais preexistentes de Patrimônio continuam aplicáveis.

## Devolução, termo e reutilização
1. Registre a devolução efetiva com data, condições, acessórios e evidência. Não registre devolução prevista como realizada.
2. O SGA gera o termo de devolução e preserva o vínculo com a custódia original. Anexe o termo assinado ao documento correto.
3. O equipamento fica em manutenção/quarentena. Um responsável registra o procedimento aplicado, sua referência e a evidência da conferência humana.
4. A disponibilização para nova entrega exige as conferências do fluxo, política vigente e ausência de impedimentos de preservação. O sistema registra autor e momento da liberação.

“Sem mídia de dados” serve para categorias compatíveis, como monitores; não substitui o tratamento de notebook, desktop, telefone ou tablet. “Armazenamento restrito” mantém o bem indisponível para reutilização. A seleção de sanitização é um registro humano: o SGA não executa nem comprova tecnicamente o apagamento do dispositivo.

A geração do PDF e o upload do arquivo assinado são eventos diferentes. O arquivo e seu hash registram a evidência armazenada; cabe ao responsável conferir seu conteúdo e a validade da assinatura conforme a política corporativa.

## Privacidade e preservação
Escolha uma versão publicada e já efetiva da política, um responsável habilitado, uma data futura de revisão e a evidência da análise. A validade é reavaliada quando a política deixa de estar publicada, o prazo vence ou o responsável perde sua habilitação.

A data é de **revisão**, não um prazo legal de guarda nem autorização de exclusão. A retenção de cada categoria de informação depende de decisão corporativa documentada. Não há exclusão automática nesta versão.

A preservação exige justificativa e impede sanitização/reutilização. Sua retirada exige outra autoridade habilitada (coordenador do departamento do chamado ou administrador), diferente de quem estabeleceu a preservação. Nem o administrador pode retirar a própria preservação pelo fluxo. A análise de privacidade permanece restrita ao contexto autorizado de RH.

## Exceções e encerramento
Exceções de devolução ou assinatura exigem justificativa, decisão de outra pessoa habilitada, responsável pelo acompanhamento e prazo. Não alteram a data real de devolução nem criam uma assinatura inexistente. Um pedido pode ser retirado por seu autor antes da decisão.

Uma exceção aprovada pode permitir o encerramento administrativo com acompanhamento da obrigação física/documental. Uma assinatura ainda ausente continua na fila de recolhimentos, inclusive após liberação autorizada. Uma exceção de devolução não coloca o bem em estoque disponível.

A conclusão registra as referências e evidências conferidas. A reabertura exige nova conferência e preserva a prova anterior. Cancelar o chamado não desfaz devoluções reais, termos emitidos ou o cuidado necessário com dados já recolhidos. Uma delegação cancelada antes de uma devolução futura não autoriza sua execução posterior por aquele chamado.

## Banco e publicação
Pré-requisito de **código-fonte**: versão 1.24.0-rc.1 completa. Copie o ZIP sobre a raiz do projeto, preservando as pastas. Se faltam arquivos de versões anteriores, consolide a base antes de publicar.

A migration incluída é `20261024235729_AddOffboardingChecklists`. Não execute `migrations add`: os arquivos C#, Designer e snapshot já estão incluídos.

Com cópia de segurança e no banco de homologação, escolha **um** caminho:

- Banco atualizado até 1.24: execute integralmente `SGA-1.25.0-rc.1-Migration.sql`.
- Banco com versões anteriores pendentes ou novo: execute integralmente `SGA-1.25.0-rc.1-Atualizacao-Acumulada.sql`. Ele contém as migrations oficiais desde a inicial e ignora as já registradas no histórico.

Ambos são transacionais e idempotentes pelo histórico do EF. O acumulado não repara alterações manuais de schema nem histórico adulterado. Se houver erro, execute `ROLLBACK;`, guarde o **primeiro erro** e corrija sua causa. Não insira a linha de histórico manualmente.

Confira:
```sql
SELECT "MigrationId", "ProductVersion"
FROM public."__EFMigrationsHistory"
WHERE "MigrationId" = '20261024235729_AddOffboardingChecklists';
```

Na raiz Windows:
```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\scripts\Publish-Azure.ps1 -Slot homolog
```
Execute o comando de deploy mostrado ao final do script, usando o ZIP de publicação gerado por ele. Este pacote de fontes não é o ZIP de deploy. Confirme a versão na tela, renove o login e atualize o navegador. Após aprovação, promova o mesmo pacote validado para o outro ambiente.

## Roteiro de homologação
Use usuários e documentos de teste, sem dados pessoais desnecessários.

1. RH abre desligamento com data definida para pessoa que possui equipamento. Confira o checklist e a custódia capturada.
2. Tente a tratativa antes da data e com usuário sem autorização. Na data válida, aplique o bloqueio e confira a inativação apenas no SGA, mesmo com bem ainda não devolvido.
3. Delegue um recolhimento a usuário com Patrimônio e sem Chamados. Confira sua fila e a ausência dos dados confidenciais de RH. Teste outro usuário não delegado e o próprio funcionário.
4. Registre devolução real; confira manutenção, histórico, PDF, referência REC e termo assinado anexado ao original correto.
5. Sem política válida ou com preservação, tente reutilizar/sanitizar. Confirme impedimento e possibilidade de guarda restrita. Tente retirar preservação com o próprio autor; outra autoridade deve realizar a decisão.
6. Publique uma política efetiva, registre responsável, revisão e evidência. Confira o procedimento no equipamento e disponibilize-o após as condições exigidas. Confira autor, data e estoque.
7. Peça exceção e tente aprovar com o solicitante; outro coordenador/administrador deve decidir com responsável e prazo. Confira que a obrigação real não desaparece.
8. Resolva/reabra o chamado e confira prova anterior na auditoria, nova conferência e pendências da Central de Trabalho. Teste também cancelamento após devolução.
9. Troque a política para obsoleta, vença a revisão ou retire a habilitação do responsável; confirme nova pendência e bloqueio de reutilização.
10. Confira segregação entre departamentos, URLs diretas, acesso aos anexos e relatórios com as contas usadas pela equipe.

## Validação técnica e limites
Há testes automatizados de domínio, permissões, projeções, evidências, exceções, modelo EF e tradução de consultas PostgreSQL, além de cenários de interface com API simulada. A execução das migrations em PostgreSQL Azure e os testes ponta a ponta com sessões reais ainda dependem da homologação acima. A implantação fornece controles de apoio; não representa certificação ISO nem conformidade integral com a LGPD.
