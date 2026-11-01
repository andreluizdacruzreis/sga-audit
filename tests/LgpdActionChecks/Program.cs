using SGA.Api;

static void Check(bool ok, string message)
{
    if (!ok) throw new Exception("FALHA: " + message);
    Console.WriteLine("OK: " + message);
}

var creator = Guid.NewGuid();
var executor = Guid.NewGuid();
var reviewer = Guid.NewGuid();
Check(LgpdActionRules.IndependentValidator(reviewer, creator, executor), "Validador independente aceito");
Check(!LgpdActionRules.IndependentValidator(executor, creator, executor), "Executor não aprova o próprio trabalho");
Check(!LgpdActionRules.IndependentValidator(creator, creator, executor), "Criador não aprova o próprio plano");
Check(!LgpdActionRules.CanSubmit("IN_PROGRESS", 0, "Medida executada com êxito"), "Envio sem evidência rejeitado");
Check(!LgpdActionRules.CanSubmit("OPEN", 1, "Medida executada com êxito"), "Rascunho não pode ir direto à validação");
Check(LgpdActionRules.CanSubmit("IN_PROGRESS", 1, "Medida executada com êxito"), "Envio com evidência e relato aceito");
Check(!LgpdActionRules.CanClose("PENDING_VALIDATION", true, false, 1, "Medida executada com êxito"), "Aprovação sem segregação rejeitada");
Check(!LgpdActionRules.CanClose("PENDING_VALIDATION", true, true, 0, "Medida executada com êxito"), "Encerramento sem evidência rejeitado");
Check(LgpdActionRules.CanClose("PENDING_VALIDATION", true, true, 1, "Medida executada com êxito"), "Encerramento independente com evidência aceito");
Check(!LgpdActionRules.ValidEvidenceUrl("http://intranet/documento"), "Link HTTP rejeitado");
Check(!LgpdActionRules.ValidEvidenceUrl("https://files.exemplo.com/doc?token=segredo"), "URL com token/parâmetro rejeitada");
Check(LgpdActionRules.ValidEvidenceUrl("https://intranet.exemplo.com/evidencias/arquivo"), "Referência HTTPS sem parâmetros aceita");
Console.WriteLine("LGPD 1.40: regras de aprovação e evidências verificadas.");
