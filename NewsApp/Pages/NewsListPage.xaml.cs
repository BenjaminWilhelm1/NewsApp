using NewsApp.Models;
using NewsApp.Services;

namespace NewsApp.Pages;

public partial class NewsListPage : ContentPage
{
    public NewsListPage(string categoryName)
    {
        InitializeComponent();

        Title = categoryName;

        LoadNews(categoryName);
    }

    private async void LoadNews(string category)
    {
        try
        {
            var apiService = new ApiService();
            var newsResult = await apiService.GetNews(category);

            NewsCollectionView.ItemsSource = newsResult.Articles;
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"Something went wrong: {ex.Message}", "OK");
        }
        finally
        {
            LoadingIndicator.IsRunning = false;
            LoadingIndicator.IsVisible = false;
            NewsCollectionView.IsVisible = true;
        }
    }

    private async void NewsCollectionView_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.Count > 0)
        {
            var selectedArticle = e.CurrentSelection[0] as Article;
            NewsCollectionView.SelectedItem = null;

            if (selectedArticle != null)
            {
                await Navigation.PushAsync(new NewsDetailPage(selectedArticle));
            }
        }
    }
}