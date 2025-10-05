using CommunityToolkit.Mvvm.ComponentModel;
using Parcial.Models;

namespace Parcial.ViewModels;

[QueryProperty(nameof(SelectedPost), "SelectedPost")]
public partial class DetailViewModel : ObservableObject
{
    [ObservableProperty]
    private Post selectedPost;
}

