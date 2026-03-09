using NewsApp.Models;

namespace NewsApp.Pages;

public partial class NewsDetailPage : ContentPage
{
    public NewsDetailPage(Article article)
    {
        InitializeComponent();

        NewsImage.Source = article.Image;
        TitleLabel.Text = article.Title;
        ContentLabel.Text = article.Content;
    }
}