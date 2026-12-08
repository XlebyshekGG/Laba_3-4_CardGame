namespace CardGame.UI;

// Показывает состояние партии и передаёт действия игрока игровой модели
public partial class MainForm : Form
{
    private Game _game = null!;

    // Номер выбранного своего существа на столе (-1 = ничего не выбрано)
    private int _selected = -1;

    public MainForm()
    {
        InitializeComponent();
    }

    private void MainForm_Load(object? sender, EventArgs e)
    {
        StartNewGame();
    }

    // Разыгрывает карту по индексу нажатой кнопки в панели руки
    private void btnHand_Click(object? sender, EventArgs e)
    {
        int index = flpHand.Controls.IndexOf((Control)sender!);
        try
        {
            string card = _game.CurrentPlayer.Hand[index].Name;
            _game.PlayCard(index);
            Log(_game.CurrentPlayer.Name + " разыграл карту «" + card + "»");
        }
        catch (Exception ex)
        {
            Log("Ошибка: " + ex.Message);
        }
        AfterAction();
    }

    // Выбирает своё существо для атаки или снимает выбор повторным нажатием
    private void btnMy_Click(object? sender, EventArgs e)
    {
        int index = flpMyBoard.Controls.IndexOf((Control)sender!);
        if (_game.CurrentPlayer.Board[index].HasAttacked)
        {
            Log("Это существо уже атаковало в этом ходу.");
            return;
        }
        _selected = (_selected == index) ? -1 : index;
        RefreshView();
    }

    // Передаёт модели индексы выбранного атакующего и нажатой цели
    private void btnEnemy_Click(object? sender, EventArgs e)
    {
        if (_selected < 0)
        {
            Log("Сначала выберите своё существо.");
            return;
        }
        int index = flpEnemyBoard.Controls.IndexOf((Control)sender!);
        try
        {
            string attacker = _game.CurrentPlayer.Board[_selected].Name;
            string target = _game.Opponent.Board[index].Name;
            _game.AttackCreature(_selected, index);
            Log(attacker + " атакует существо «" + target + "»");
        }
        catch (Exception ex)
        {
            Log("Ошибка: " + ex.Message);
        }
        AfterAction();
    }

    // Передаёт модели команду атаковать героя выбранным существом
    private void btnAttackHero_Click(object? sender, EventArgs e)
    {
        if (_selected < 0)
        {
            Log("Сначала выберите своё существо.");
            return;
        }
        try
        {
            string attacker = _game.CurrentPlayer.Board[_selected].Name;
            _game.AttackPlayer(_selected);
            Log(attacker + " атакует " + _game.Opponent.Name);
        }
        catch (Exception ex)
        {
            Log("Ошибка: " + ex.Message);
        }
        AfterAction();
    }

    // Завершает текущий ход через игровую модель
    private void btnEndTurn_Click(object? sender, EventArgs e)
    {
        try
        {
            Log(_game.CurrentPlayer.Name + " завершил ход");
            _game.EndTurn();
        }
        catch (Exception ex)
        {
            Log("Ошибка: " + ex.Message);
        }
        AfterAction();
    }

    private void btnNew_Click(object? sender, EventArgs e)
    {
        StartNewGame();
    }

    // Предлагает выбрать файл и сохраняет в него текущую партию
    private void btnSave_Click(object? sender, EventArgs e)
    {
        SaveFileDialog dialog = new SaveFileDialog();
        dialog.Filter = "JSON (*.json)|*.json";
        if (dialog.ShowDialog() != DialogResult.OK) return;
        try
        {
            GameStorage.Save(_game, dialog.FileName);
            Log("Партия сохранена");
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message);
        }
    }

    // Загружает партию из выбранного файла и обновляет форму
    private void btnLoad_Click(object? sender, EventArgs e)
    {
        OpenFileDialog dialog = new OpenFileDialog();
        dialog.Filter = "JSON (*.json)|*.json";
        if (dialog.ShowDialog() != DialogResult.OK) return;
        try
        {
            _game = GameStorage.Load(dialog.FileName);
            _selected = -1;
            lstLog.Items.Clear();
            Log("Партия загружена");
            RefreshView();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message);
        }
    }

    // Создаёт двух игроков с перемешанными колодами и запускает партию
    private void StartNewGame()
    {
        Player first = new Player("Игрок 1", new Deck(CardFactory.CreateStartingDeck()));
        Player second = new Player("Игрок 2", new Deck(CardFactory.CreateStartingDeck()));
        Random random = new Random();
        first.Deck.Shuffle(random);
        second.Deck.Shuffle(random);

        _game = new Game(first, second);
        _game.Start();

        _selected = -1;
        lstLog.Items.Clear();
        Log("Новая партия");
        RefreshView();
    }

    // Снимает выбор существа, обновляет форму и показывает итог завершённой партии
    private void AfterAction()
    {
        _selected = -1;
        RefreshView();

        string? result = _game.GetResult();
        if (result == null) return;

        string text = (result == "Ничья") ? "Ничья." : "Победил " + result + "!";
        Log("Игра окончена. " + text);
        MessageBox.Show(text, "Игра окончена");
    }

    // Обновляет информацию об игроках, руку и оба стола
    private void RefreshView()
    {
        Player me = _game.CurrentPlayer;
        Player enemy = _game.Opponent;

        lblStatus.Text = "Ходит: " + me.Name + (_game.CardPlayed ? "  (карта уже разыграна)" : "");
        lblOpponent.Text = "Противник — " + DescribePlayer(enemy);
        lblCurrent.Text = "Вы — " + DescribePlayer(me) + "     Ваша рука:";

        ShowHand(me.Hand);
        ShowCreatures(flpMyBoard, me.Board, Color.Honeydew, _selected);
        ShowCreatures(flpEnemyBoard, enemy.Board, Color.MistyRose, -1);
    }

    // Заполняет готовые кнопки картами из руки и скрывает свободные кнопки
    private void ShowHand(List<ICard> hand)
    {
        for (int i = 0; i < flpHand.Controls.Count; i++)
        {
            Control button = flpHand.Controls[i];
            if (i < hand.Count)
            {
                button.Text = DescribeCard(hand[i]);
                button.Visible = true;
            }
            else
            {
                button.Visible = false;
            }
        }
    }

    // Заполняет кнопки существами со стола и выделяет выбранного атакующего
    private void ShowCreatures(FlowLayoutPanel panel, List<Creature> creatures, Color normalColor, int selected)
    {
        for (int i = 0; i < panel.Controls.Count; i++)
        {
            Control button = panel.Controls[i];
            if (i >= creatures.Count)
            {
                button.Visible = false;
                continue;
            }

            Creature c = creatures[i];
            button.Text = c.Name + "\nАтака: " + c.Attack + "\nЗдоровье: " + c.Health;
            if (c.HasAttacked) button.Text += "\n(уже атаковало)";

            if (i == selected) button.BackColor = Color.LightGreen;
            else if (c.HasAttacked) button.BackColor = Color.LightGray;
            else button.BackColor = normalColor;

            button.Visible = true;
        }
    }

    private string DescribePlayer(Player p)
    {
        return p.Name + ": здоровье " + p.Health + "/" + p.MaxHealth
            + ", колода " + p.Deck.Count + ", карт в руке " + p.Hand.Count;
    }

    private string DescribeCard(ICard card)
    {
        string text = card.Name;
        foreach (IEffect effect in card.Effects)
        {
            text += "\n" + DescribeEffect(effect);
        }
        return text;
    }

    // Превращает параметры эффекта в подпись на карточке
    private string DescribeEffect(IEffect effect)
    {
        if (effect is SummonEffect s) return "Призыв: " + s.Name + "\nАтака " + s.Attack + ", здоровье " + s.Health;
        if (effect is DamageEffect d) return "Урон противнику: " + d.Amount;
        if (effect is HealEffect h) return "Лечит вас на " + h.Amount;
        if (effect is BuffEffect b) return "Первое существо: +" + b.AttackBonus + " атака, +" + b.HealthBonus + " здоровье";
        return "Неизвестный эффект";
    }

    private void Log(string message)
    {
        lstLog.Items.Add(message);
        lstLog.TopIndex = lstLog.Items.Count - 1;
    }
}
