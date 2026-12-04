public class MovieCollection {
    private List<Movie> _movies = new List<Movie>();

    public string Name { get; private set; }

    public int MovieCount {
        get { return _movies.Count; }
    }

    public MovieCollection(string name) {
        Name = name;
    }

    public bool AddMovie(Movie movie) {
        if (FindMovieByTitle(movie.Title) != null) {
            return false;
        }

        _movies.Add(movie);
        return true;
    }

    public Movie? FindMovieByTitle(string title) {
        if (string.IsNullOrWhiteSpace(title)) {
            return null;
        }

        string searchTitle = title.Trim();

        foreach (Movie movie in _movies) {
            if (string.Equals(movie.Title.Trim(), searchTitle, StringComparison.OrdinalIgnoreCase)) {
                return movie;
            }
        }

        return null;
    }

    public bool RemoveMovie(string title) {
        Movie? movie = FindMovieByTitle(title);
        if (movie == null) {
            return false;
        }
        return _movies.Remove(movie);
    }

    public List<Movie> GetMovies() {
        List<Movie> result = new List<Movie>();
        foreach (Movie movie in _movies) {
            result.Add(movie);
        }
        return result;
    }

    public int CountHighRated(double minimum) {
        int count = 0;
        foreach (Movie movie in _movies) {
            if (movie.Rating >= minimum) {
                count += 1;
            }
        }
        return count;
    }
}
