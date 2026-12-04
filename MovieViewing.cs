public class MovieViewing {
    public int Id { get; private set; }
    public double MinRating { get; private set; }
    public Movie? Movie { get; private set; }
    public bool IsFinished { get; private set; }

    public MovieViewing(int id, double minRating) {
        Id = id;

        MinRating = minRating;
        if (MinRating < 0) {
            MinRating = 0;
        }
        if (MinRating > 10) {
            MinRating = 10;
        }

        Movie = null;
        IsFinished = false;
    }

    public bool TryStart(Movie movie) {
        if (IsFinished) {
            return false;
        }
        if (Movie != null) {
            return false;
        }
        if (movie.IsWatched) {
            return false;
        }
        if (movie.Rating < MinRating) {
            return false;
        }

        Movie = movie;
        return true;
    }

    public bool TryFinish() {
        if (IsFinished) {
            return false;
        }

        Movie? movie = Movie;
        if (movie == null) {
            return false;
        }

        movie.MarkWatched();
        IsFinished = true;
        return true;
    }
}
