namespace WordleTermsGame;

/// <summary>
/// Главное окно игры. Отвечает только за интерфейс и реакцию на действия
/// игрока — вся логика игры вынесена в GameEngine.
/// </summary>
public sealed class MainForm : Form
{
    private readonly GameEngine _game = new();

    // Элементы интерфейса (раздел 6 ТЗ).
    private readonly Label _lblTitle = new();
    private readonly Label _lblWordInfo = new();
    private readonly TextBox _txtHistory = new();
    private readonly Label _lblPattern = new();
    private readonly Label _lblAttempts = new();
    private readonly Label _lblHints = new();
    private readonly TextBox _txtInput = new();
    private readonly Button _btnCheck = new();
    private readonly Button _btnHint = new();
    private readonly Label _lblMessage = new();
    private readonly Button _btnNewGame = new();

    private int _attemptNumber;

    public MainForm()
    {
        InitializeComponent();
        StartNewRound();
    }

    // ---------- Построение интерфейса ----------
    private void InitializeComponent()
    {
        Text = "Wordle: угадай компьютерный термин";
        ClientSize = new Size(520, 560);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        Font = new Font("Segoe UI", 10F);

        _lblTitle.Text = "Игра по типу Wordle — угадывание компьютерных терминов";
        _lblTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        _lblTitle.Location = new Point(20, 15);
        _lblTitle.Size = new Size(480, 45);

        _lblWordInfo.Location = new Point(20, 60);
        _lblWordInfo.Size = new Size(480, 20);

        // Поле для истории попыток: результат каждой буквы отображается
        // символами "!" и "*" вместо цветовой подсветки (раздел 2 ТЗ).
        _txtHistory.Multiline = true;
        _txtHistory.ReadOnly = true;
        _txtHistory.ScrollBars = ScrollBars.Vertical;
        _txtHistory.Font = new Font("Consolas", 12F);
        _txtHistory.Location = new Point(20, 85);
        _txtHistory.Size = new Size(480, 270);
        _txtHistory.TabStop = false;

        _lblPattern.Location = new Point(20, 365);
        _lblPattern.Size = new Size(480, 20);
        _lblPattern.Font = new Font("Consolas", 11F);

        _lblAttempts.Location = new Point(20, 395);
        _lblAttempts.Size = new Size(220, 20);

        _lblHints.Location = new Point(260, 395);
        _lblHints.Size = new Size(220, 20);

        _txtInput.Location = new Point(20, 425);
        _txtInput.Size = new Size(300, 27);
        _txtInput.KeyDown += TxtInput_KeyDown;

        _btnCheck.Text = "Проверить";
        _btnCheck.Location = new Point(330, 423);
        _btnCheck.Size = new Size(100, 30);
        _btnCheck.Click += BtnCheck_Click;

        _btnHint.Text = "+";
        _btnHint.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        _btnHint.Location = new Point(440, 423);
        _btnHint.Size = new Size(60, 30);
        _btnHint.Click += BtnHint_Click;

        _lblMessage.Location = new Point(20, 465);
        _lblMessage.Size = new Size(480, 40);
        _lblMessage.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);

        _btnNewGame.Text = "Новая игра";
        _btnNewGame.Location = new Point(20, 505);
        _btnNewGame.Size = new Size(150, 35);
        _btnNewGame.Click += BtnNewGame_Click;

        Controls.AddRange(new Control[]
        {
            _lblTitle, _lblWordInfo, _txtHistory, _lblPattern,
            _lblAttempts, _lblHints, _txtInput, _btnCheck, _btnHint,
            _lblMessage, _btnNewGame
        });

        AcceptButton = _btnCheck;
    }

    // ---------- Начало новой игры ----------
    private void StartNewRound()
    {
        _game.StartNewGame();
        _attemptNumber = 0;

        _txtHistory.Clear();
        _txtInput.Clear();
        _lblMessage.Text = string.Empty;

        _lblWordInfo.Text = $"Загадано слово из {_game.TargetWord.Length} букв. " +
                             "Отгадайте его за отведённое число попыток.";

        UpdateCounters();
        UpdatePattern();
        SetControlsEnabled(true);
        _txtInput.Focus();
    }

    // ---------- Обработчики событий ----------
    private void TxtInput_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            e.SuppressKeyPress = true; // убирает системный "бип"
            SubmitCurrentAttempt();
        }
    }

    private void BtnCheck_Click(object? sender, EventArgs e) => SubmitCurrentAttempt();

    private void BtnNewGame_Click(object? sender, EventArgs e) => StartNewRound();

    private void BtnHint_Click(object? sender, EventArgs e)
    {
        var hint = _game.UseHint();
        if (hint is null)
        {
            ShowMessage("Подсказки закончились.", warning: true);
            return;
        }

        var (position, letter) = hint.Value;
        ShowMessage($"Подсказка: буква №{position + 1} — «{letter}».", warning: false);
        UpdateCounters();
        UpdatePattern();

        if (_game.HintsLeft <= 0)
            _btnHint.Enabled = false;
    }

    // ---------- Основная логика проверки попытки ----------
    private void SubmitCurrentAttempt()
    {
        string attempt = _txtInput.Text;
        var error = _game.Validate(attempt);

        if (error != ValidationError.None)
        {
            ShowMessage(DescribeError(error), warning: true);
            return;
        }

        var letters = _game.SubmitAttempt(attempt);
        _attemptNumber++;

        string line = string.Join(' ', letters.Select(l => l.ToString()));
        _txtHistory.AppendText($"{_attemptNumber}) {line}{Environment.NewLine}");

        _txtInput.Clear();
        UpdateCounters();

        if (_game.IsWon)
        {
            ShowMessage($"Победа! Слово «{_game.TargetWord}» угадано за {_attemptNumber} попыток(и).", warning: false);
            SetControlsEnabled(false);
        }
        else if (_game.IsGameOver)
        {
            ShowMessage($"Игра окончена. Загаданное слово было: «{_game.TargetWord}».", warning: true);
            SetControlsEnabled(false);
        }
        else
        {
            _txtInput.Focus();
        }
    }

    // ---------- Вспомогательные методы ----------
    private static string DescribeError(ValidationError error) => error switch
    {
        ValidationError.Empty => "Введите слово перед проверкой.",
        ValidationError.WrongLength => "Длина слова не совпадает с загаданным словом.",
        ValidationError.InvalidChars => "Слово должно состоять только из букв.",
        ValidationError.AlreadyUsed => "Это слово уже было введено ранее.",
        _ => string.Empty
    };

    private void ShowMessage(string text, bool warning)
    {
        _lblMessage.Text = text;
        _lblMessage.ForeColor = warning ? Color.Firebrick : Color.DarkGreen;
    }

    private void UpdateCounters()
    {
        _lblAttempts.Text = $"Попытки: {_game.AttemptsLeft}/{GameEngine.MaxAttempts}";
        _lblHints.Text = $"Подсказки: {_game.HintsLeft}/{GameEngine.MaxHints}";
    }

    private void UpdatePattern() => _lblPattern.Text = "Открытые буквы: " + _game.GetRevealedPattern();

    private void SetControlsEnabled(bool enabled)
    {
        _txtInput.Enabled = enabled;
        _btnCheck.Enabled = enabled;
        _btnHint.Enabled = enabled && _game.HintsLeft > 0;
    }
}
