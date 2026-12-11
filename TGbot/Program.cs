using Telegram.Bot;
using Telegram.Bot.Types;

string token = "9273445633:AAGNPxO7y7cnzmcZFepMmEBM8eOeOJrVYtc";

//создание бота 
TelegramBotClient bot = new TelegramBotClient(token);

//(код чата - слова)
Dictionary<long, List<Word>> userWords = new Dictionary<long, List<Word>>();

// номер слова и номер чата
Dictionary<long, int> currentWord = new Dictionary<long, int>();

bot.StartReceiving(HandleUpdateAsync, HandleErrorAsync);

Console.WriteLine("Бот запустился");
Console.ReadLine();


async Task HandleUpdateAsync(ITelegramBotClient botClient, Update update, CancellationToken ct)
{
    if (update.Message == null)
    {
        return;
    }

    if (update.Message.Text == null)
    {
        return;
    }

    long chatId = update.Message.Chat.Id;
    string text = update.Message.Text;

    if (userWords.ContainsKey(chatId) == false)
    {
        userWords[chatId] = new List<Word>();
    }

    if (text == "/start")
    {
        await ShowStart(chatId);
    }
    else if (text.StartsWith("/add "))
    {
        await AddWord(chatId, text);
    }
    else if (text == "/list")
    {
        await ShowList(chatId);
    }
    else if (text == "/learn")
    {
        await StartLearning(chatId);
    }
    else if (text == "/stop")
    {
        await StopLearning(chatId);
    }
    else if (currentWord.ContainsKey(chatId))
    {
        await CheckAnswer(chatId, text);
    }
    else
    {
        await bot.SendMessage(chatId, "Используй команды:\n/add слово перевод\n/learn\n/list");
    }
}
async Task ShowStart(long chatId)
{
    string message = "Привет! Я помогу учить английские слова.\n\n" +
                     "Команды:\n" +
                     "/add + слово + перевод - добавить слово\n" +
                     "/learn - начать\n" +
                     "/list - показать все слова\n" +
                     "/stop - остановить";
    await bot.SendMessage(chatId, message);
}

async Task AddWord(long chatId, string text)
{
  
    string[] parts = text.Split(' ', 3, StringSplitOptions.RemoveEmptyEntries);

    if (parts.Length < 3)
    {
        await bot.SendMessage(chatId, "неправильный формат, пример: /add apple яблоко");
        return;
    }

    Word word = new Word();
    word.English = parts[1];
    word.Russian = parts[2].Trim();

    userWords[chatId].Add(word);

    await bot.SendMessage(chatId, $"Добавлено: {word.English} - {word.Russian}");
}
async Task ShowList(long chatId)
{
    List<Word> words = userWords[chatId];

    if (words.Count == 0)
    {
        await bot.SendMessage(chatId, "Пока нет слов");
        return;
    }

    string message = "Твои слова:\n\n";

    for (int i = 0; i < words.Count; i++)
    {
        message += $"{i + 1}. {words[i].English} - {words[i].Russian}\n";
    }
    await bot.SendMessage(chatId, message);
}

async Task StartLearning(long chatId)
{
    if (userWords[chatId].Count == 0)
    {
        await bot.SendMessage(chatId, "Сначала добавь слова");
        return;
    }

    currentWord[chatId] = 0;

    string english = userWords[chatId][0].English;

    await bot.SendMessage(chatId, $"тренировка началась! Напиши перевод слова:\n\n {english}\n\n(или /stop для выхода)");
}


async Task StopLearning(long chatId)
{
    currentWord.Remove(chatId);

    await bot.SendMessage(chatId, "Тренировка остановлена");
}


async Task CheckAnswer(long chatId, string answer)
{
    int index = currentWord[chatId];
    Word word = userWords[chatId][index];

    if (answer.Trim().ToLower() == word.Russian.ToLower())
    {
        await bot.SendMessage(chatId,  "Правильно!");
    }
    else
    {
        await bot.SendMessage(chatId, $"Неверно. {word.English} - это {word.Russian}");
    }

    index++;

    if (index >= userWords[chatId].Count)
    {
        currentWord.Remove(chatId);
        await bot.SendMessage(chatId, "Ты прошёл все слова!");
    }
    else
    {
        currentWord[chatId] = index;
        await bot.SendMessage(chatId, $"Следующее слово:\n\n{userWords[chatId][index].English}");
    }
}

Task HandleErrorAsync(ITelegramBotClient botClient, Exception exception, CancellationToken ct)
{
    Console.WriteLine("Ошибка: " + exception.Message);
    return Task.CompletedTask;
}

class Word
{
    public string English = "";
    public string Russian = "";
}
