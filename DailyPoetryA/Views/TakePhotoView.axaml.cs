using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using DailyPoetryA.Library.ViewModels;

namespace DailyPoetryA.Views;

public partial class TakePhotoView : UserControl
{
    public TakePhotoView()
    {
        InitializeComponent();
        DataContext = ServiceLocator.Current.TakePhotoViewModel;
    }
}