public class ViewingBoard {
    private readonly MovieCollection _collection;
    private readonly List<MovieViewing> _viewings = new List<MovieViewing>();

    public ViewingBoard(MovieCollection collection) {
        _collection = collection;
    }

    public bool AddViewing(MovieViewing viewing) {
        if (viewing.Status != MovieViewingStatus.Open) {
            return false;
        }
        if (FindViewing(viewing.Id) != null) {
            return false;
        }
        _viewings.Add(viewing);
        return true;
    }

    public MovieViewing? FindViewing(int viewingId) {
        foreach (MovieViewing viewing in _viewings) {
            if (viewing.Id == viewingId) {
                return viewing;
            }
        }
        return null;
    }

    public bool IsMovieBusy(Movie movie) {
        foreach (MovieViewing viewing in _viewings) {
            if (viewing.Status == MovieViewingStatus.Active && viewing.Movie == movie) {
                return true;
            }
        }
        return false;
    }

    public bool TryStart(int viewingId, string movieTitle) {
        MovieViewing? viewing = FindViewing(viewingId);
        if (viewing == null) {
            return false;
        }

        Movie? movie = _collection.FindMovieByTitle(movieTitle);
        if (movie == null) {
            return false;
        }

        if (IsMovieBusy(movie)) {
            return false;
        }

        return viewing.TryStart(movie);
    }

    public bool TryFinish(int viewingId) {
        MovieViewing? viewing = FindViewing(viewingId);
        if (viewing == null) {
            return false;
        }
        return viewing.TryFinish();
    }

    public bool TryCancel(int viewingId) {
        MovieViewing? viewing = FindViewing(viewingId);
        if (viewing == null) {
            return false;
        }
        return viewing.TryCancel();
    }
}
