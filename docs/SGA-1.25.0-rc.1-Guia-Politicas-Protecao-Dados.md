# Preparação das políticas de proteção de dados e evidências

**Minuta de orientação para avaliação do controlador, encarregado, jurídico e segurança da informação.** Não é uma política aprovada nem um parecer jurídico. Nenhum documento é publicado automaticamente pelo pacote.

## Documentos a preparar no módulo de políticas

| Documento | Decisões que devem ser aprovadas |
|---|---|
| Política de proteção de dados pessoais | Finalidades, responsabilidades, bases legais por operação, direitos, transparência e acesso |
| Política de retenção e descarte | Categorias, eventos iniciais, períodos aprovados, fundamento, destino e exceções de preservação |
| Política de controle de acesso | Perfis, autorização, segregação, revisão e desligamento |
| Política de gestão de ativos | Custódia, inventário, devolução, manutenção e nova entrega |
| POP de devolução e tratamento de dispositivos | Conferência, guarda restrita, método de sanitização adequado à mídia, verificação e evidência |
| POP de preservação de informações | Autoridade, justificativa, escopo, revisão e encerramento por outra pessoa |
| POP de atendimento a incidentes e titulares | Triagem, responsáveis, avaliação, prazos aplicáveis e encaminhamento |

Políticas estabelecem diretrizes e responsabilidades; POPs descrevem como executar e evidenciar uma rotina. Publique versões aprovadas e efetivas no módulo documental, com responsáveis e ciências quando aplicáveis. Não confunda ciência com consentimento ou com escolha automática de base legal.

## Responsabilidades sugeridas

- RH confirma identidade, vínculo, data e solicitação, sem inserir detalhes sensíveis desnecessários no chamado.
- Patrimônio/Infraestrutura recolhe, confere condições, anexa o termo e executa o procedimento técnico aprovado.
- Segurança da informação define critérios técnicos, segregação e evidências de sanitização/reutilização.
- Controlador, encarregado e jurídico avaliam as decisões de tratamento, direitos, retenção e preservação conforme suas competências.
- Coordenador/administrador habilitado decide exceções e a retirada de preservação de outra pessoa, mantendo justificativa e acompanhamento.
- Administração da plataforma controla identidades, permissões, segredos, infraestrutura e disponibilidade dos registros.

A atribuição no sistema não transfere automaticamente a responsabilidade legal. Formalize as funções na organização.

## Matriz de retenção a aprovar

Para cada categoria — chamado, termo, arquivo assinado, registro de custódia, evidência técnica e log — documente: finalidade, dados mínimos, fundamento aplicável, responsável, evento inicial, período aprovado, acesso permitido, destino e hipótese de preservação. Não defina um prazo único por conveniência nem retenção indefinida apenas por se tratar de auditoria.

Nesta versão o SGA registra revisão e preservação, mas **não executa expurgo, anonimização ou eliminação automática**. A revisão deve avaliar necessidade e fundamento, inclusive quando existe uma investigação ou obrigação de conservação. Uma nova rotina de descarte deverá considerar banco, anexos, cópias, logs e backups conjuntamente.

## Minimização e evidências

Use matrícula/identificação corporativa suficiente para o processo. Evite CPF, dados médicos, motivos pessoais do desligamento e senhas nas descrições ou anexos. A tarefa patrimonial usa referência independente do chamado de RH. Revise permissões e acesso aos arquivos; a existência de um hash não substitui controle de acesso ou validação do documento.

Registre quem decidiu, quando, o procedimento aplicável e a evidência proporcional. Fotos e arquivos podem conter dados pessoais; limite sua coleta e circulação. A conferência humana do dispositivo deve seguir POP aprovado, não uma seleção de status sem execução técnica.

## Operação e auditoria

Periodicamente revise permissões, preservações abertas, termos ausentes, atrasos e políticas vencidas. Mantenha trilha de aprovação, tratamento das exceções e evidência do treinamento. Teste a segregação com contas reais em homologação antes de promover a versão.

Proteja a infraestrutura com TLS, menor privilégio no banco e storage, segredos fora do código, monitoramento, atualização e recuperação testada. O pacote não ativa automaticamente esses controles do Azure. Os registros de auditoria da aplicação não equivalem a armazenamento imutável; avalie proteção e acesso administrativo conforme o risco.

Suspeitas de perda, exposição ou uso indevido devem seguir a triagem de incidentes. Nem todo chamado de devolução representa incidente ou exige comunicação externa; a avaliação e eventuais medidas cabem aos responsáveis segundo os requisitos aplicáveis.

Atendimento a titulares, inventário completo das operações, bases legais, avaliação de riscos e mecanismos de descarte ainda exigem processos e decisões corporativas próprios. Não apresente esta entrega como programa integral de privacidade ou certificação.

## Referências oficiais para análise

- [LGPD — Lei 13.709/2018, texto vigente](https://www.planalto.gov.br/ccivil_03/_ato2015-2018/2018/lei/l13709.htm): considerar princípios, conservação e segurança conforme o tratamento concreto.
- [ANPD — Guia de segurança da informação para agentes de tratamento de pequeno porte](https://www.gov.br/anpd/pt-br/centrais-de-conteudo/materiais-educativos-e-publicacoes/guia-vf.pdf/@@download/file): orientação de segurança; avaliar a aplicabilidade à organização.
- [ISO/IEC 27001:2022](https://www.iso.org/standard/27001): gestão de segurança da informação.
- [ISO/IEC 27701:2025](https://www.iso.org/standard/27701): gestão de informações de privacidade.

O mapeamento detalhado de controles deve usar as normas licenciadas e o escopo aprovado pela organização. Esta minuta não reproduz as normas nem atesta atendimento integral.
