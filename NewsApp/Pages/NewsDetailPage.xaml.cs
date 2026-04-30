using NewsApp.Models;

namespace NewsApp.Pages;

public partial class NewsDetailPage : ContentPage
{
    // Constructor receives the article tapped on NewsListPage.
    public NewsDetailPage(Article article)
    {
        InitializeComponent();

        // Populate the controls directly from the article fields.
        ImgArticle.Source = article.Image;
        LblTitle.Text = article.Title;
        LblContent.Text = article.Content;
    }
}