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

Console.WriteLine($">>> {guild.Name}: участников {guild.MemberCount} <<<");
Console.WriteLine();

QuestBoard board = new QuestBoard(guild);

Quest floatQuest = new Quest(101, "Вернуть поплавок", 100, 30);
Console.WriteLine($"Поручение добавлено: {board.AddQuest(floatQuest)}");
Console.WriteLine($">>> №{floatQuest.Id}: {floatQuest.Title} <<<");

Console.WriteLine($"Назначение Сергея: {board.TryAssign(101, " сЕрГеЙ ")}");
Hero? assigned = floatQuest.AssignedHero;
if (assigned != null) {
    Console.WriteLine($"Исполнитель: {assigned.Name}");
}
Console.WriteLine($"Опыт после назначения: {sergey.Experience}");

Console.WriteLine($"Завершение: {board.TryComplete(101)}");
Console.WriteLine($"Опыт после завершения: {sergey.Experience}");
Console.WriteLine($"Повторное завершение: {board.TryComplete(101)}");
Console.WriteLine($"Опыт после повтора: {sergey.Experience}");

Console.WriteLine();
Console.WriteLine(floatQuest.GetInfo());
Console.WriteLine(sergey.GetInfo());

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

// Собственный проект: операция над фильмом

MovieViewing viewing = new MovieViewing(1, 9.0);

Console.WriteLine();
Console.WriteLine($">>> Просмотр №{viewing.Id} <<<");

Console.WriteLine($"Старт «Интерстеллара» (рейтинг 8,7): {viewing.TryStart(interstellar)}");
Console.WriteLine($"Старт «Зелёной мили» (рейтинг 9,1): {viewing.TryStart(greenMile)}");
Console.WriteLine($"Завершение просмотра: {viewing.TryFinish()}");
Console.WriteLine($"Повторное завершение: {viewing.TryFinish()}");

Movie? watchedMovie = collection.FindMovieByTitle("зелёная миля");
if (watchedMovie != null) {
    Console.WriteLine($"«{watchedMovie.Title}» просмотрен: {watchedMovie.IsWatched}");
}
