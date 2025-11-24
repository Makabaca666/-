namespace DailyPoetryA.Library.Services;

public interface IContentNavigationService {
    void NavigateTo(string view, object parameter = null);
}

public static class ContentNavigationConstant {
    public const string TodayDetailView = nameof(TodayDetailView);

    public const string ResultView = nameof(ResultView);

    public const string DetailView = nameof(DetailView);

    public const string PlantDetailView = nameof(PlantDetailView);

    public const string TakePhotoView = nameof(TakePhotoView);
}