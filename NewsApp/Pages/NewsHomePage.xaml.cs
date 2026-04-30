using NewsApp.Models;
using NewsApp.Services;

namespace NewsApp.Pages;

public partial class NewsHomePage : ContentPage
{
	public List<Article> ArticleList;
    public List<Category> CategoryList = new List<Category>()
    {
        new Category(){Name="World", ImageUrl = "world.png"},
        new Category(){Name = "Nation" , ImageUrl="nation.png"},
        new Category(){Name = "Business" , ImageUrl="business.png"},
        new Category(){Name = "Technology" , ImageUrl="technology.png"},
        new Category(){Name = "Entertainment", ImageUrl = "entertainment.png"},
        new Category(){Name = "Sports" , ImageUrl="sports.png"},
        new Category(){Name = "Science", ImageUrl= "science.png"},
        new Category(){Name = "Health", ImageUrl="health.png"},
    };
    public NewsHomePage()
    {
        InitializeComponent();

        // Initialize the article list BEFORE calling GetBreakingNews,
        // otherwise the foreach inside that method would null-ref.
        ArticleList = new List<Article>();
        CvCategories.ItemsSource = CategoryList;

        GetBreakingNews();
    }

    private async Task GetBreakingNews()
    {
        var apiService = new ApiService();
        var newsResult = await apiService.GetNews("Sports");
        foreach (var item in newsResult.Articles)
        {
            ArticleList.Add(item);
        }
        CvNews.ItemsSource = ArticleList;
    }

    // Fires when the user taps a category card.
    // Navigates to NewsListPage and passes the chosen category name to it.
    private async void CvCategories_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not Category selectedCategory)
            return;

        // Stack-based navigation as required: PushAsync the new page,
        // passing the category name through the constructor.
        await Navigation.PushAsync(new NewsListPage(selectedCategory.Name));

        // Clear the selection so the same category can be tapped again
        // when the user navigates back to the home page.
        CvCategories.SelectedItem = null;
    }
}