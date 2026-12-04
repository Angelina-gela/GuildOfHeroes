// Probe.Run();

Hero yaroslav = new Hero("Ярослав", 100);
Hero anastasia = new Hero("Анастасия", 90);
Hero artem = new Hero("Артём", 120);
Hero alexander = new Hero("   Александр   ", 150);
Hero sergey = new Hero("Сергей", 110);

alexander.TakeDamage(10);
alexander.Heal(10);

Guild guild = new Guild("Гильдия героев");
guild.AddHero(yaroslav);
guild.AddHero(anastasia);
guild.AddHero(artem);
guild.AddHero(alexander);
guild.AddHero(sergey);

List<Hero> members = guild.GetMembers();

Console.WriteLine($">>> {guild.Name}: перекличка <<<");
Console.WriteLine($"Участников: {guild.MemberCount}");

if (members.Count > 0) {
    Console.WriteLine($"Первый: {members[0].Name}");
    Console.WriteLine($"Последний: {members[members.Count - 1].Name}");
}

Console.WriteLine();
foreach (Hero hero in members) {
    Console.WriteLine(hero.GetInfo());
    Console.WriteLine();
}

Hero? found = guild.FindHeroByName(" аРтЁм ");
if (found != null) {
    Console.WriteLine($"Найден по запросу « аРтЁм »: {found.Name}");
} else {
    Console.WriteLine("По запросу « аРтЁм » никого нет.");
}

Console.WriteLine($"Повтор Александра принят: {guild.AddHero(alexander)}");
Console.WriteLine($"Удалён отсутствующий: {guild.RemoveHero("Борис")}");
Console.WriteLine($"Участников после проверок: {guild.MemberCount}");

Console.WriteLine($"Могут нести тяжёлые ящики (здоровье от 120): {guild.CountHealthy(120)}");

Hero? strongest = guild.FindStrongest();
if (strongest != null) {
    Console.WriteLine($"Самый здоровый: {strongest.Name} ({strongest.Health})");
}

// Собственный проект: закрытая коллекция фильмов

Movie interstellar = new Movie("Интерстеллар", "Кристофер Нолан", 2014, 169, 8.7);
Movie inception = new Movie("Начало", "Кристофер Нолан", 2010, 148, 8.8);
Movie greenMile = new Movie("Зелёная миля", "Фрэнк Дарабонт", 1999, 189, 9.1);
Movie shawshank = new Movie("Побег из Шоушенка", "Фрэнк Дарабонт", 1994, 142, 9.3);

MovieCollection collection = new MovieCollection("Моя коллекция фильмов");

Console.WriteLine();
Console.WriteLine($">>> {collection.Name} <<<");

Console.WriteLine($"Принят «Интерстеллар»: {collection.AddMovie(interstellar)}");
Console.WriteLine($"Принят «Начало»: {collection.AddMovie(inception)}");
Console.WriteLine($"Принят «Зелёная миля»: {collection.AddMovie(greenMile)}");
Console.WriteLine($"Принят «Побег из Шоушенка»: {collection.AddMovie(shawshank)}");

Movie duplicateMovie = new Movie(" началО ", "Кристофер Нолан", 2010, 148, 8.8);
Console.WriteLine($"Повтор « началО » принят: {collection.AddMovie(duplicateMovie)}");
Console.WriteLine($"Фильмов в коллекции: {collection.MovieCount}");

List<Movie> movies = collection.GetMovies();
Console.WriteLine();
foreach (Movie movie in movies) {
    Console.WriteLine(movie.GetInfo());
    Console.WriteLine();
}

Movie? foundMovie = collection.FindMovieByTitle("  зелёная МИЛЯ ");
if (foundMovie != null) {
    Console.WriteLine($"Найден по запросу «  зелёная МИЛЯ »: {foundMovie.Title}");
} else {
    Console.WriteLine("По запросу «  зелёная МИЛЯ » ничего нет.");
}

Movie? missingMovie = collection.FindMovieByTitle("Аватар");
if (missingMovie != null) {
    Console.WriteLine($"Найден по запросу «Аватар»: {missingMovie.Title}");
} else {
    Console.WriteLine("По запросу «Аватар» ничего нет.");
}

Console.WriteLine($"Удалён отсутствующий «Аватар»: {collection.RemoveMovie("Аватар")}");
Console.WriteLine($"Удалён «Начало»: {collection.RemoveMovie("начало")}");
Console.WriteLine($"Фильмов после удаления: {collection.MovieCount}");

Console.WriteLine($"Фильмов с рейтингом от 9: {collection.CountHighRated(9)}");
