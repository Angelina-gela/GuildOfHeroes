public class Movie {
    public string Title;
    public string Director;
    public int Year;
    public int DurationMinutes;
    public double Rating { get; private set; }
    public bool IsWatched { get; private set; }

    public Movie(string title, string director, int year, int durationMinutes, double rating) {
        Title = title;
        Director = director;
        Year = year;
        DurationMinutes = durationMinutes;

        if (rating < 0 || rating > 10) {
            Rating = 0;
        } else {
            Rating = rating;
        }

        IsWatched = false;
    }

    public void SetRating(double newRating) {
        if (newRating < 0 || newRating > 10) {
            return;
        }

        Rating = newRating;
    }

    public void MarkWatched() {
        IsWatched = true;
    }

    public string GetInfo() {
        return $">>> {Title} <<<\n" +
               $"Режиссёр: {Director}\n" +
               $"Год: {Year}\n" +
               $"Длительность: {DurationMinutes} мин\n" +
               $"Рейтинг: {Rating}\n" +
               $"Просмотрен: {(IsWatched ? "да" : "нет")}";
    }
}
