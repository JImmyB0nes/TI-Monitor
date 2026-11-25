namespace TIMonitor;

/// <summary>
/// Erinnerung an eine nicht freigeschaltete SMC-B (reine Meldung – freigeschaltet wird im
/// Primaersystem bzw. am Kartenterminal). Nach einem Neustart des PCs (App-Start) oder nachdem
/// der Konnektor wieder erreichbar ist (Stromausfall, Neustart), ist die SMC-B häufig nicht
/// mehr PIN-verifiziert – dann stehen eRezept, ePA, KIM und VSDM still, ohne dass es jemand
/// merkt. Der Ledger meldet nur Zustandswechsel; nach einem PC-Neustart mit weiterhin gesperrter
/// SMC-B käme sonst nichts. Diese Erinnerung kommt deshalb einmal je Anlass.
/// </summary>
public static class ConnectorSmcbReminder
{
    /// <summary>Toast-Fokus: Fenster öffnen und SMC-B zeigen.</summary>
    public const string ShowFocusPrefix = "konnektor-smcb";

    public enum State
    {
        /// <summary>Keine SMC-B oder PIN-Status nicht lesbar – noch keine Aussage möglich.</summary>
        Unknown,
        Verified,
        NotVerified
    }

    /// <summary>Zustand der SMC-B(s): eine nicht verifizierte genügt für "NotVerified".</summary>
    public static (State State, ConnectorCard? Card) Evaluate(ConnectorSnapshot snapshot)
    {
        ConnectorCard? verified = null;
        foreach (var card in snapshot.Cards.Where(c => c.IsSmcB))
        {
            var pin = card.PinStates.FirstOrDefault(p => string.Equals(p.PinType, "PIN.SMC", StringComparison.OrdinalIgnoreCase));
            if (pin is null || ConnectorPinWatch.Classify(card, pin) is not { } condition)
                continue;
            if (condition == ConnectorPinCondition.NotVerified)
                return (State.NotVerified, card);
            if (pin.IsVerified)
                verified ??= card;
        }
        return verified is null ? (State.Unknown, null) : (State.Verified, verified);
    }

    public static string CardId(ConnectorCard card) =>
        string.IsNullOrWhiteSpace(card.Iccsn) ? card.CardHandle : card.Iccsn;

    public static string ShowFocus(ConnectorCard card) => $"{ShowFocusPrefix}|{CardId(card)}";

    /// <summary>Zerlegt einen Toast-Fokus. False, wenn er nicht zur SMC-B-Erinnerung gehört.</summary>
    public static bool TryParseFocus(string? focus, out string? cardId)
    {
        cardId = null;
        if (string.IsNullOrWhiteSpace(focus))
            return false;
        var parts = focus.Split('|', 2);
        if (!string.Equals(parts[0].Trim(), ShowFocusPrefix, StringComparison.OrdinalIgnoreCase))
            return false;
        cardId = parts.Length > 1 && !string.IsNullOrWhiteSpace(parts[1]) ? parts[1].Trim() : null;
        return true;
    }

    public static ConnectorAlert Build(ConnectorCard card, bool afterOutage) => new(
        "smcb-reminder",
        L("SMC-B nicht freigeschaltet", "SMC-B not unlocked"),
        afterOutage
            ? L($"Der Konnektor ist wieder erreichbar, aber {card.DisplayName} ist nicht freigeschaltet. eRezept, ePA, KIM und VSDM funktionieren erst nach der PIN-Eingabe am Kartenterminal.",
                $"The connector is reachable again, but {card.DisplayName} is not unlocked. eRezept, ePA, KIM and VSDM only work after entering the PIN at the card terminal.")
            : L($"{card.DisplayName} ist nicht freigeschaltet. eRezept, ePA, KIM und VSDM funktionieren erst nach der PIN-Eingabe am Kartenterminal.",
                $"{card.DisplayName} is not unlocked. eRezept, ePA, KIM and VSDM only work after entering the PIN at the card terminal."),
        ToastUrgency.Warning);

    private static string L(string de, string en) => LocalizationService.Pick(de, en);
}
