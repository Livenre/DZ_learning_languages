using System.Text;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

Random rnd = new Random();

void LearnLanguage(string[] lang_to_trans, string[] lang1, string[] lang2)
{
    int posWord = rnd.Next(0, lang_to_trans.Length);

    Console.WriteLine(lang_to_trans[posWord]);
    Console.WriteLine("Відповідь: ");

    string user = Console.ReadLine();

    if (user.ToLower() == lang1[posWord].ToLower() || user.ToLower() == lang2[posWord].ToLower())
    {
        Console.WriteLine("\nOK");
    }
    else
    {
        Console.WriteLine("\nFAIL");
    }
}

void LearnLanguageTest(string[] lang_to_trans, string[] lang1, string[] lang2)
{

    int posWord = rnd.Next(0, lang_to_trans.Length);

    Console.WriteLine($"{lang_to_trans[posWord]}");

    Console.WriteLine($"Варіанти відповідей : ");

    string RightWord = lang1[posWord];
    int PosRightWord = rnd.Next(0, 4);

    string[] various = new string[4];

    int count_words_of_lang1 = 0;
    int count_words_of_lang2 = 0;

    string rightAnswer;
    int rightLangRoll = rnd.Next(1, 3);
    if (rightLangRoll == 1)
    {
        rightAnswer = lang1[posWord];
        count_words_of_lang1 = 1;
    }
    else
    {
        rightAnswer = lang2[posWord];
        count_words_of_lang2 = 1;
    }
    ///
    void _1or2_(int i, string[] various, string rightAnswer, string[] lang, ref int count_words_of_lang)
    {
        int rand = rnd.Next(0, lang.Length);
        string temp = lang[rand];

        while (temp == rightAnswer || various.Contains(temp))
        {
            rand = rnd.Next(0, lang.Length);
            temp = lang[rand];
        }

        various[i] = temp;
        count_words_of_lang++;
    }
    ///
    for (int i = 0; i < 4; i++)
    {
        if (i == PosRightWord)
        {
            various[i] = rightAnswer;
        }
        else
        {
            int rand_1or2 = rnd.Next(1, 3);

            if (rand_1or2 == 1 && count_words_of_lang1 < 2)
            {
                _1or2_(i, various, rightAnswer, lang1, ref count_words_of_lang1);
            }
            else if (rand_1or2 == 1 && count_words_of_lang1 >= 2)
            {
                _1or2_(i, various, rightAnswer, lang2, ref count_words_of_lang2);
            }

            if (rand_1or2 == 2 && count_words_of_lang2 < 2)
            {
                _1or2_(i, various, rightAnswer, lang2, ref count_words_of_lang2);
            }
            else if (rand_1or2 == 2 && count_words_of_lang2 >= 2)
            {
                _1or2_(i, various, rightAnswer, lang1, ref count_words_of_lang1);
            }

        }
    }

    for (int i = 0; i < various.Length; i++)
    {
        Console.Write($"{various[i]}\t");
    }

    Console.WriteLine($"");

    string user = Console.ReadLine();

    //if (user == lang1[posWord] || user == lang2[posWord])
    if (user.ToLower() == lang1[posWord].ToLower() || user.ToLower() == lang2[posWord].ToLower())
    {
        Console.WriteLine("\nOK");
    }
    else
    {
        Console.WriteLine("\nFAIL");
    }
}

string[] ReadWordsFromTxt(string pathToLang)
{
    List<string> wordsList = new List<string>();

    using (StreamReader r = new StreamReader(pathToLang))
    {
        string line;
        while ((line = r.ReadLine()) != null)
        {
            string[] parts = line.Split(new char[] { ',', ' ' }, StringSplitOptions.RemoveEmptyEntries);
            wordsList.AddRange(parts);
        }
    }
    return wordsList.ToArray();
}

string English_Words_Path = @"D:\ProjectsCsharp\C#2026_mobile\DZ_learning_languages\DZ_learning_languages\EnglishWords.txt";
string Ukrainian_Words_Path = @"D:\ProjectsCsharp\C#2026_mobile\DZ_learning_languages\DZ_learning_languages\UkrainianWords.txt";
string French_Words_Path = @"D:\ProjectsCsharp\C#2026_mobile\DZ_learning_languages\DZ_learning_languages\FrenchWords.txt";

string[] wordsEn = ReadWordsFromTxt(English_Words_Path);
string[] wordsUa = ReadWordsFromTxt(Ukrainian_Words_Path);
string[] wordsFr = ReadWordsFromTxt(French_Words_Path);

/*
//string[] wordsEn = {
//    "Stop", "Back", "Step", "Plan", "Work", "Text", "User", "Date", "Name",
//    "Number", "Day", "Hand", "Word", "Sound", "Group", "Part", "Power",
//    "Water", "Food", "Tree", "Road", "Town", "Park", "House", "Board",
//    "Table", "Glass", "Dog", "Wolf", "Duck", "Fish", "Frog", "Apple",
//    "Fruit", "Berry", "Sugar", "Salt", "Bun", "Milk", "Yogurt", "Butter",
//    "Soup", "Tea", "Cold", "Warm", "Hot", "Dark", "Hard", "Soft", "Long" };

//string[] wordsUa = {
//    "Стоп", "Назад", "Крок", "План", "Робота", "Текст", "Автор", "Дата", "Назва",
//    "Число", "День", "Рука", "Слово", "Звук", "Група", "Частка", "Сила", "Вода",
//    "Харч", "Дерево", "Шлях", "Город", "Парк", "Хата", "Дошка", "Стол", "Скло",
//    "Пес", "Вовк", "Качка", "Риба", "Жаба", "Яблуко", "Фрукт", "Ягода", "Цукор",
//    "Соль", "Булка", "Молоко", "Йогурт", "Масло", "Суп", "Чай", "Холод", "Тепло",
//    "Жара", "Темно", "Важко", "Мяко", "Довго" };

//string[] wordsFr = {
//    "Stop", "Retour", "Pas", "Plan", "Travail", "Texte", "Auteur", "Date", "Nom",
//    "Nombre", "Jour", "Main", "Mot", "Son", "Groupe", "Partie", "Force", "Eau",
//    "Nourriture", "Arbre", "Route", "Ville", "Parc", "Maison", "Planche", "Table",
//    "Verre", "Chien", "Loup", "Canard", "Poisson", "Grenouille", "Pomme", "Fruit",
//    "Baie", "Sucre", "Sel", "Brioche", "Lait", "Yaourt", "Beurre", "Soupe", "The",
//    "Froid", "Chaud", "Chaleur", "Sombre", "Dur", "Mou", "Long" };
*/

Console.WriteLine("Вибіріть варіант:");
Console.WriteLine("Без тесту - 1");
Console.WriteLine("З тестом - 2");

int.TryParse(Console.ReadLine(), out int boxNumber);
Console.WriteLine();

int lang = rnd.Next(1, 4);

switch (boxNumber)
{
    case 1:
        //Console.WriteLine("Варіант без теста");

        if (lang == 1)
        {
            LearnLanguage(wordsUa, wordsEn, wordsFr);
        }
        else if (lang == 2)
        {
            LearnLanguage(wordsEn, wordsUa, wordsFr);
        }
        else if (lang == 3)
        {
            LearnLanguage(wordsFr, wordsEn, wordsUa);
        }
        break;

    case 2:
        //Console.WriteLine("Варіант з тестом");

        if (lang == 1)
        {
            LearnLanguageTest(wordsUa, wordsEn, wordsFr);
        }
        else if (lang == 2)
        {
            LearnLanguageTest(wordsEn, wordsUa, wordsFr);
        }
        else if (lang == 3)
        {
            LearnLanguageTest(wordsFr, wordsEn, wordsUa);
        }

        break;

    default:
        Console.WriteLine("Щось ви ввели не так");
        break;
}