// Probe.Run();

Hero yaroslav = new Hero("Ярослав", 100);
Hero anastasia = new Hero("Анастасия", 90);
Hero artem = new Hero("Артём", 120);
Hero alexander = new Hero("   Александр   ", 150);
Hero sergey = new Hero("Сергей", 110);

alexander.TakeDamage(10);
alexander.Heal(10);

Guild guild = new Guild("Гильдия героев");
guild.Heroes.Add(yaroslav);
guild.Heroes.Add(anastasia);
guild.Heroes.Add(artem);
guild.Heroes.Add(alexander);
guild.Heroes.Add(sergey);

Console.WriteLine($">>> {guild.Name}: перекличка <<<");
Console.WriteLine($"Участников: {guild.Heroes.Count}");

if (guild.Heroes.Count > 0) {
    Console.WriteLine($"Первый: {guild.Heroes[0].Name}");
    Console.WriteLine($"Последний: {guild.Heroes[guild.Heroes.Count - 1].Name}");
}

Console.WriteLine();
foreach (Hero hero in guild.Heroes) {
    Console.WriteLine(hero.GetInfo());
    Console.WriteLine();
}

int strongCount = 0;
foreach (Hero hero in guild.Heroes) {
    if (hero.Health >= 120) {
        strongCount += 1;
    }
}
Console.WriteLine($"Могут нести тяжёлые ящики (здоровье от 120): {strongCount}");

if (guild.Heroes.Count > 0) {
    Hero strongest = guild.Heroes[0];
    foreach (Hero hero in guild.Heroes) {
        if (hero.Health > strongest.Health) {
            strongest = hero;
        }
    }
    Console.WriteLine($"Самый здоровый: {strongest.Name} ({strongest.Health})");
}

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
