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

List<Movie> movies = new List<Movie>();
movies.Add(interstellar);
movies.Add(inception);
movies.Add(greenMile);

Console.WriteLine();
Console.WriteLine(">>> Моя коллекция фильмов <<<");
Console.WriteLine($"Фильмов: {movies.Count}");

if (movies.Count > 0) {
    Console.WriteLine($"Первый: {movies[0].Title}");
    Console.WriteLine($"Последний: {movies[movies.Count - 1].Title}");
}

Movie shawshank = new Movie("Побег из Шоушенка", "Фрэнк Дарабонт", 1994, 142, 9.3);
movies.Add(shawshank);

Console.WriteLine($"После добавления: {movies.Count}");

Console.WriteLine();
foreach (Movie movie in movies) {
    Console.WriteLine(movie.GetInfo());
    Console.WriteLine();
}

inception.SetRating(9.5);
Console.WriteLine($"«Начало» через переменную: {inception.Rating}");
Console.WriteLine($"«Начало» через список: {movies[1].Rating}");

int highRatedCount = 0;
foreach (Movie movie in movies) {
    if (movie.Rating >= 9) {
        highRatedCount += 1;
    }
}
Console.WriteLine($"Фильмов с рейтингом от 9: {highRatedCount}");
