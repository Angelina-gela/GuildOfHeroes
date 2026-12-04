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

board.AddQuest(new Quest(101, "Вернуть поплавок", 100, 30));
board.TryAssign(101, "Сергей");
board.TryComplete(101);

board.AddQuest(new Quest(102, "Проверить нижнюю площадку", 100, 10));
board.AddQuest(new Quest(103, "Снять мерки для насоса больницы", 100, 20));
board.AddQuest(new Quest(104, "Обследовать ответвление", 100, 15));

Console.WriteLine($"Сергей на №102: {board.TryAssign(102, "Сергей")}");
Console.WriteLine($"Сергей на №103: {board.TryAssign(103, "Сергей")}");
Console.WriteLine($"Отмена №102: {board.TryCancel(102)}");
Console.WriteLine($"Сергей на №103: {board.TryAssign(103, "Сергей")}");
Console.WriteLine($"Завершение №103: {board.TryComplete(103)}");
Console.WriteLine($"Ярослав на №104: {board.TryAssign(104, "Ярослав")}");
Console.WriteLine($"Удалить Сергея: {board.TryRemoveMember("Сергей")}");

Console.WriteLine();
List<Quest> quests = board.GetQuests();
foreach (Quest quest in quests) {
    Console.WriteLine(quest.GetInfo());
}

Console.WriteLine($"Открыто: {board.CountByStatus(QuestStatus.Open)}, " +
                  $"назначено: {board.CountByStatus(QuestStatus.Assigned)}, " +
                  $"выполнено: {board.CountByStatus(QuestStatus.Completed)}, " +
                  $"отменено: {board.CountByStatus(QuestStatus.Cancelled)}");

Quest? yaroslavQuest = board.FindActiveQuest("Ярослав");
if (yaroslavQuest != null) {
    Console.WriteLine($"Ярослав сейчас: №{yaroslavQuest.Id} «{yaroslavQuest.Title}»");
}

Quest? sergeyQuest = board.FindActiveQuest("Сергей");
if (sergeyQuest == null) {
    Console.WriteLine("Сергей сейчас: свободен");
}

Console.WriteLine();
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

// Собственный проект: состояния просмотра

ViewingBoard viewings = new ViewingBoard(collection);
MovieViewing firstViewing = new MovieViewing(1, 9.0);
MovieViewing secondViewing = new MovieViewing(2, 9.0);
viewings.AddViewing(firstViewing);
viewings.AddViewing(secondViewing);

Console.WriteLine();
Console.WriteLine(">>> Просмотр фильмов <<<");

Console.WriteLine($"Первый старт «Зелёной мили»: {viewings.TryStart(1, "зелёная миля")}");
Console.WriteLine($"Второй старт «Зелёной мили»: {viewings.TryStart(2, "зелёная миля")}");
Console.WriteLine($"Отмена первого: {viewings.TryCancel(1)}");
Console.WriteLine($"Второй старт после отмены: {viewings.TryStart(2, "зелёная миля")}");
Console.WriteLine($"Завершение второго: {viewings.TryFinish(2)}");
Console.WriteLine($"Повторное завершение: {viewings.TryFinish(2)}");
Console.WriteLine($"Отмена завершённого: {viewings.TryCancel(2)}");

Movie? watchedMovie = collection.FindMovieByTitle("зелёная миля");
if (watchedMovie != null) {
    Console.WriteLine($"«{watchedMovie.Title}» просмотрен: {watchedMovie.IsWatched}");
}
