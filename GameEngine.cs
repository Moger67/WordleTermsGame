namespace WordleTermsGame;

/// <summary>
/// Ошибка проверки введённого слова (раздел 5 технического задания).
/// </summary>
public enum ValidationError
{
    None,
    Empty,
    WrongLength,
    InvalidChars,
    AlreadyUsed
}

/// <summary>
/// Хранит состояние игры: загаданное слово, оставшиеся попытки и подсказки —
/// и реализует правила разделов 3 и 4 технического задания.
/// Класс не знает ничего об интерфейсе, поэтому его легко тестировать отдельно.
/// </summary>
public sealed class GameEngine
{
    public const int MaxAttempts = 6;
    public const int MaxHints = 3;

    // Список загадываемых терминов (раздел 4.1 ТЗ). Слова из одного "слова"
    // без пробелов, чтобы не усложнять проверку допустимых символов.
    private static readonly string[] WordBank =
    {
        "ПРОЦЕССОР", "ВИДЕОКАРТА", "КЛАВИАТУРА", "МОНИТОР",
        "WINDOWS", "LINUX", "СЕРВЕР", "БРАУЗЕР", "ПАМЯТЬ",
        "ДРАЙВЕР", "ИНТЕРНЕТ", "ПРОГРАММА", "КОМПЬЮТЕР", "НОУТБУК"
    };

    private static readonly Random Rng = new();

    private readonly HashSet<string> _usedWords = new();
    private readonly HashSet<int> _revealedPositions = new();
    private readonly HashSet<int> _guessedPositions = new();

    public string TargetWord { get; private set; } = string.Empty;
    public int AttemptsLeft { get; private set; }
    public int HintsLeft { get; private set; }
    public bool IsGameOver { get; private set; }
    public bool IsWon { get; private set; }

    public GameEngine() => StartNewGame();

    /// <summary>Начинает новую игру: выбирает случайное слово и сбрасывает счётчики.</summary>
    public void StartNewGame()
    {
        TargetWord = WordBank[Rng.Next(WordBank.Length)];
        AttemptsLeft = MaxAttempts;
        HintsLeft = MaxHints;
        IsGameOver = false;
        IsWon = false;
        _usedWords.Clear();
        _revealedPositions.Clear();
        _guessedPositions.Clear();
    }

    /// <summary>
    /// Проверяет корректность введённого слова, не расходуя попытку
    /// (раздел 5 ТЗ). Вызывается перед SubmitAttempt.
    /// </summary>
    public ValidationError Validate(string rawAttempt)
    {
        if (string.IsNullOrWhiteSpace(rawAttempt))
            return ValidationError.Empty;

        string attempt = rawAttempt.Trim().ToUpperInvariant();

        if (attempt.Length != TargetWord.Length)
            return ValidationError.WrongLength;

        foreach (char c in attempt)
        {
            bool isCyrillic = c is >= 'А' and <= 'Я' or 'Ё';
            bool isLatin = c is >= 'A' and <= 'Z';
            if (!isCyrillic && !isLatin)
                return ValidationError.InvalidChars;
        }

        if (_usedWords.Contains(attempt))
            return ValidationError.AlreadyUsed;

        return ValidationError.None;
    }

    /// <summary>
    /// Принимает попытку, уменьшает счётчик оставшихся попыток и возвращает
    /// результат сравнения по каждой букве. Предполагается, что Validate уже
    /// вернул ValidationError.None.
    /// </summary>
    public List<LetterResult> SubmitAttempt(string rawAttempt)
    {
        string attempt = rawAttempt.Trim().ToUpperInvariant();
        _usedWords.Add(attempt);
        AttemptsLeft--;

        var result = WordComparer.Compare(TargetWord, attempt);
        for (int i = 0; i < result.Count; i++)
        {
            if (result[i].State == LetterState.Correct)
                _guessedPositions.Add(i);
        }

        if (attempt == TargetWord)
        {
            IsWon = true;
            IsGameOver = true;
        }
        else if (AttemptsLeft <= 0)
        {
            IsGameOver = true;
        }

        return result;
    }

    /// <summary>
    /// Открывает одну случайную ещё не известную букву (не более
    /// MaxHints раз за игру). Возвращает null, если подсказки закончились.
    /// </summary>
    public (int Position, char Letter)? UseHint()
    {
        if (HintsLeft <= 0 || IsGameOver)
            return null;

        var unrevealed = Enumerable.Range(0, TargetWord.Length)
            .Where(i => !_revealedPositions.Contains(i) && !_guessedPositions.Contains(i))
            .ToList();

        if (unrevealed.Count == 0)
            return null;

        int position = unrevealed[Rng.Next(unrevealed.Count)];
        _revealedPositions.Add(position);
        HintsLeft--;

        return (position, TargetWord[position]);
    }

    /// <summary>
    /// Строка-шаблон вида "_ _ О _ _ _ _", отражающая уже открытые подсказками буквы.
    /// </summary>
    public string GetRevealedPattern()
    {
        var chars = new char[TargetWord.Length];
        for (int i = 0; i < TargetWord.Length; i++)
            chars[i] = _revealedPositions.Contains(i) ? TargetWord[i] : '_';
        return string.Join(' ', chars);
    }
}
