using Marketplace.Views;
using Microsoft.Maui.Controls;

namespace Marketplace;

public partial class App : Application
{
    public App(MenuPage menuPage)
    {
        InitializeComponent();
        MainPage = new NavigationPage(menuPage);
    }
}
