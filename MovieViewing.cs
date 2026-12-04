public class MovieViewing {
    public int Id { get; private set; }
    public double MinRating { get; private set; }
    public Movie? Movie { get; private set; }
    public MovieViewingStatus Status { get; private set; }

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
        Status = MovieViewingStatus.Open;
    }

    public bool TryStart(Movie movie) {
        if (Status != MovieViewingStatus.Open) {
            return false;
        }
        if (movie.IsWatched) {
            return false;
        }
        if (movie.Rating < MinRating) {
            return false;
        }

        Movie = movie;
        Status = MovieViewingStatus.Active;
        return true;
    }

    public bool TryFinish() {
        if (Status != MovieViewingStatus.Active) {
            return false;
        }

        Movie? movie = Movie;
        if (movie == null) {
            return false;
        }

        movie.MarkWatched();
        Status = MovieViewingStatus.Finished;
        return true;
    }

    public bool TryCancel() {
        if (Status != MovieViewingStatus.Open && Status != MovieViewingStatus.Active) {
            return false;
        }

        Status = MovieViewingStatus.Cancelled;
        return true;
    }
}
