Hero yaroslav = new Hero("Ярослав", 100);
Hero anastasia = new Hero("Анастасия", 90);
Hero artem = new Hero("Артём", 120);

Console.WriteLine($"До вызовов: {yaroslav.Health}, {anastasia.Health}, {artem.Health}");

yaroslav.TakeDamage(25);
anastasia.TakeDamage(30);

Console.WriteLine($"После вызовов: {yaroslav.Health}, {anastasia.Health}, {artem.Health}");

yaroslav.TakeDamage(-20);
Console.WriteLine($"После неверного урона: {yaroslav.Health}");

artem.TakeDamage(200);
Console.WriteLine($"После сильного урона, Артём: {artem.Health}");

yaroslav.Heal(10);
yaroslav.GainExperience(40);
yaroslav.GainExperience(25);

Console.WriteLine($"После лечения, Ярослав: {yaroslav.Health}");
Console.WriteLine($"Опыт Ярослава: {yaroslav.Experience}");

bool yaroslavAlive = yaroslav.IsAlive();
Console.WriteLine($"Ярослав жив: {yaroslavAlive}");
Console.WriteLine($"Артём жив: {artem.IsAlive()}");

if (yaroslavAlive) {
    Console.WriteLine("Ярослав может продолжать приключение.");
} else {
    Console.WriteLine("Ярослав больше не может сражаться.");
}

string info = yaroslav.GetInfo();
Console.WriteLine("Строка получена. Сейчас выведем её:");
Console.WriteLine(info);

Console.WriteLine();
Console.WriteLine(anastasia.GetInfo());
Console.WriteLine();
Console.WriteLine(artem.GetInfo());

// Собственный проект: коллекция фильмов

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

Console.WriteLine();
Console.WriteLine(">>> Проверка действия SetRating <<<");
Console.WriteLine($"Рейтинг «Начала» до изменения: {inception.Rating}");

inception.SetRating(9.5);
Console.WriteLine($"После допустимого изменения: {inception.Rating}");

inception.SetRating(15);
Console.WriteLine($"После недопустимого изменения: {inception.Rating}");
