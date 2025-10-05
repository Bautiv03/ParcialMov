using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Parcial.Models;
using System.Collections.ObjectModel;
using System.Net.Http.Json;

namespace Parcial.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly HttpClient _httpClient;

    [ObservableProperty]
    private string statusMessage = "Presiona el botón para cargar datos";

    public ObservableCollection<Post> Posts { get; } = new();

    public MainViewModel()
    {
        _httpClient = new HttpClient();
    }

    public MainViewModel(ObservableCollection<Post> posts)
    {
        Posts = posts;
    }

    [RelayCommand]
    public async Task LoadDataAsync()
    {
        try
        {
            StatusMessage = "Cargando datos...";
            var posts = await _httpClient.GetFromJsonAsync<List<Post>>("https://jsonplaceholder.typicode.com/posts");

            Posts.Clear();
            foreach (var post in posts.Take(10))
                Posts.Add(post);

            StatusMessage = "Datos cargados correctamente";
        }
        catch (HttpRequestException)
        {
            StatusMessage = "Error de conexión a internet";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Error inesperado: {ex.Message}";
        }
    }

    [RelayCommand]
    public async Task GoToDetailAsync(Post selectedPost)
    {
        if (selectedPost is null) return;

        var navParams = new Dictionary<string, object>
        {
            { "SelectedPost", selectedPost }
        };

        await Shell.Current.GoToAsync(nameof(Views.DetailPage), navParams);
    }
}

    