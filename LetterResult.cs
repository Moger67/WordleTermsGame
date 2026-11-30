namespace WordleTermsGame;

/// <summary>
/// Состояние одной буквы попытки после сравнения с загаданным словом
/// (раздел 2 технического задания).
/// </summary>
public enum LetterState
{
    /// <summary>Буква стоит на правильной позиции — выводится без символа.</summary>
    Correct,

    /// <summary>Буква есть в загаданном слове, но не на своей позиции — выводится с "!".</summary>
    Present,

    /// <summary>Буквы нет в загаданном слове — выводится с "*".</summary>
    Absent
}

/// <summary>
/// Результат сравнения одной буквы попытки с загаданным словом.
/// </summary>
public sealed class LetterResult
{
    public char Letter { get; }
    public LetterState State { get; }

    public LetterResult(char letter, LetterState state)
    {
        Letter = letter;
        State = state;
    }

    /// <summary>
    /// Текстовое представление буквы по правилам ТЗ:
    /// без символа — угадана точно, "!" — есть, но не на месте, "*" — отсутствует.
    /// </summary>
    public override string ToString() => State switch
    {
        LetterState.Correct => Letter.ToString(),
        LetterState.Present => $"{Letter}!",
        LetterState.Absent => $"{Letter}*",
        _ => Letter.ToString()
    };
}
