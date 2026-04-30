using NewsApp.Models;
using NewsApp.Services;

namespace NewsApp.Pages;

public partial class NewsListPage : ContentPage
{
    private readonly string _categoryName;
    private List<Article> _articleList;

    // Constructor receives the category name passed from NewsHomePage.
    public NewsListPage(string categoryName)
    {
        InitializeComponent();

        _categoryName = categoryName;
        _articleList = new List<Article>();

        // The page title is dynamically set to the selected category.
        Title = categoryName;

        // Kick off the API call. async void via fire-and-forget here is fine
        // since the page is already shown and the CollectionView updates
        // when the data arrives.
        LoadArticles();
    }

    private async Task LoadArticles()
    {
        var apiService = new ApiService();
        var newsResult = await apiService.GetNews(_categoryName);

        foreach (var item in newsResult.Articles)
        {
            _articleList.Add(item);
        }

        CvArticles.ItemsSource = _articleList;
    }

    // Fires when an article in the list is tapped.
    private async void CvArticles_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not Article selectedArticle)
            return;

        // Push the details page onto the navigation stack, passing the article.
        await Navigation.PushAsync(new NewsDetailPage(selectedArticle));

        // Clear selection so the same article can be re-tapped after going back.
        CvArticles.SelectedItem = null;
    }
}