Hero yaroslav = new Hero("Ярослав", 100);
Hero anastasia = new Hero("Анастасия", 90);
Hero artem = new Hero("Артём", 120);

yaroslav.Health = 75;

Console.WriteLine(">>> Герой 1 <<<");
Console.WriteLine($"Имя: {yaroslav.Name}");
Console.WriteLine($"Здоровье: {yaroslav.Health}");
Console.WriteLine($"Уровень: {yaroslav.Level}");
Console.WriteLine($"Опыт: {yaroslav.Experience}");

Console.WriteLine();

Console.WriteLine(">>> Герой 2 <<<");
Console.WriteLine($"Имя: {anastasia.Name}");
Console.WriteLine($"Здоровье: {anastasia.Health}");
Console.WriteLine($"Уровень: {anastasia.Level}");
Console.WriteLine($"Опыт: {anastasia.Experience}");

Console.WriteLine();

Console.WriteLine(">>> Герой 3 <<<");
Console.WriteLine($"Имя: {artem.Name}");
Console.WriteLine($"Здоровье: {artem.Health}");
Console.WriteLine($"Уровень: {artem.Level}");
Console.WriteLine($"Опыт: {artem.Experience}");

Movie interstellar = new Movie("Интерстеллар", "Кристофер Нолан", 2014, 169, 8.7);
Movie inception = new Movie("Начало", "Кристофер Нолан", 2010, 148, 8.8);
Movie greenMile = new Movie("Зелёная миля", "Фрэнк Дарабонт", 1999, 189, 9.1);

interstellar.IsWatched = true;

Console.WriteLine();
Console.WriteLine(">>> Фильм 1 <<<");
Console.WriteLine($"Название: {interstellar.Title}");
Console.WriteLine($"Режиссёр: {interstellar.Director}");
Console.WriteLine($"Год: {interstellar.Year}");
Console.WriteLine($"Длительность: {interstellar.DurationMinutes} мин");
Console.WriteLine($"Рейтинг: {interstellar.Rating}");
Console.WriteLine($"Просмотрен: {(interstellar.IsWatched ? "да" : "нет")}");

Console.WriteLine();

Console.WriteLine(">>> Фильм 2 <<<");
Console.WriteLine($"Название: {inception.Title}");
Console.WriteLine($"Режиссёр: {inception.Director}");
Console.WriteLine($"Год: {inception.Year}");
Console.WriteLine($"Длительность: {inception.DurationMinutes} мин");
Console.WriteLine($"Рейтинг: {inception.Rating}");
Console.WriteLine($"Просмотрен: {(inception.IsWatched ? "да" : "нет")}");

Console.WriteLine();

Console.WriteLine(">>> Фильм 3 <<<");
Console.WriteLine($"Название: {greenMile.Title}");
Console.WriteLine($"Режиссёр: {greenMile.Director}");
Console.WriteLine($"Год: {greenMile.Year}");
Console.WriteLine($"Длительность: {greenMile.DurationMinutes} мин");
Console.WriteLine($"Рейтинг: {greenMile.Rating}");
Console.WriteLine($"Просмотрен: {(greenMile.IsWatched ? "да" : "нет")}");
