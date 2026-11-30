namespace WordleTermsGame;

/// <summary>
/// Реализация алгоритма сравнения введённого слова с загаданным
/// (раздел 4.1 технического задания, пункт «Алгоритм сравнения…»).
/// </summary>
public static class WordComparer
{
    /// <summary>
    /// Сравнивает попытку с загаданным словом в два прохода и корректно
    /// обрабатывает повторяющиеся буквы, не допуская лишних отметок "!".
    /// </summary>
    /// <param name="target">Загаданное слово.</param>
    /// <param name="attempt">Слово, введённое игроком. Длина должна совпадать с target.</param>
    public static List<LetterResult> Compare(string target, string attempt)
    {
        target = target.ToUpperInvariant();
        attempt = attempt.ToUpperInvariant();

        if (target.Length != attempt.Length)
            throw new ArgumentException("Длина попытки должна совпадать с длиной загаданного слова.");

        int n = target.Length;
        var result = new LetterResult?[n];

        // Остаток букв загаданного слова, ещё не "израсходованных" точным совпадением.
        var remaining = new Dictionary<char, int>();

        // --- Первый проход: точные совпадения по позиции ---
        for (int i = 0; i < n; i++)
        {
            if (attempt[i] == target[i])
            {
                result[i] = new LetterResult(attempt[i], LetterState.Correct);
            }
            else
            {
                char t = target[i];
                remaining[t] = remaining.GetValueOrDefault(t) + 1;
            }
        }

        // --- Второй проход: буква есть, но не на месте / буквы нет вовсе ---
        for (int i = 0; i < n; i++)
        {
            if (result[i] is not null)
                continue; // уже угадана точно на первом проходе

            char a = attempt[i];
            if (remaining.TryGetValue(a, out int count) && count > 0)
            {
                result[i] = new LetterResult(a, LetterState.Present);
                remaining[a] = count - 1; // "расходуем" букву из остатка
            }
            else
            {
                result[i] = new LetterResult(a, LetterState.Absent);
            }
        }

        return result.Select(r => r!).ToList();
    }
}
