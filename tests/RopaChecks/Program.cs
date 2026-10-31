using SGA.Api;

static void Check(bool condition, string description)
{
    if (!condition) throw new Exception("ERRO: " + description);
    Console.WriteLine("OK: " + description);
}

Check(RopaLegalRules.Compatible(true, "ART11_I"), "Artigo 11 aceito para dados sensíveis");
Check(RopaLegalRules.Compatible(true, "ART11_II_A"), "Artigo 11 II aceito para dados sensíveis");
Check(!RopaLegalRules.Compatible(true, "ART7_IX"), "Legítimo interesse rejeitado para sensíveis");
Check(!RopaLegalRules.Compatible(true, "ART7_II"), "Artigo 7 rejeitado para sensíveis");
Check(RopaLegalRules.Compatible(false, "ART7_II"), "Artigo 7 aceito para dados comuns");
Check(!RopaLegalRules.Compatible(false, "ART11_I"), "Artigo 11 isolado rejeitado para dados comuns");
Check(!RopaLegalRules.Compatible(false, null), "Registro sem base legal não está apto");
Console.WriteLine("ROPA: verificações de compatibilidade de bases legais concluídas.");
