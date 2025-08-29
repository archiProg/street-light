using Lamp.Popups;
using Lamp.UI;
using Mopups.Interfaces;
using Mopups.Services;

namespace Lamp.Pages;

public partial class MainTabbedPage : ContentPage
{
    int currentPage = 0;
    List<ContentView> page = new List<ContentView>();
    List<MenuActiveButton> menuButton = new List<MenuActiveButton>();
    public MainTabbedPage()
    {
        InitializeComponent();
        
        page.Add(view1);
        page.Add(view2);
        //page.Add(view3);
        page.Add(view4);
        page.Add(view5);

        menuButton.Add(homeBtn);
        menuButton.Add(siteBtn);
        //menuButton.Add(new MenuActiveButton()); // Do not active, just add for ignore array index.
        menuButton.Add(notiBtn);
        menuButton.Add(settingBtn);

        titleLbl.Text = "Solar Lamp";
        /*Task.Run(() =>
        {
            Dispatcher.Dispatch(async() =>
            {
                var popup = new DimmerPopup();
                await MopupService.Instance.PushAsync(popup);
                var res = await popup.PopupDismissedTask;
                Console.WriteLine($"Popup:::Res:::{res}");
            });
            
        });*/
        
    }
    async void SetPage(int _newPage)
    {
        menuContainer.IsEnabled = false;
        if (currentPage != _newPage)
        {
            menuButton[currentPage].Active = false;
            menuButton[_newPage].Active = true;
            // Fade out View2 if it's visible
            if (page[currentPage].IsVisible)
            {
                await page[currentPage].FadeTo(0, 50);  // Fade out view2 over 500ms
                page[currentPage].IsVisible = false;
            }

            // Fade in View1
            page[_newPage].IsVisible = true;
            await page[_newPage].FadeTo(1, 50);  // Fade in view1 over 500ms
            currentPage = _newPage;
        }
        menuContainer.IsEnabled = true;
    }
    private async void homeBtn_Clicked(object sender, EventArgs e)
    {
        SetPage(0);
    }

    // Show "View2" and hide "View1" with a transition effect
    private async void siteBtn_Clicked(object sender, EventArgs e)
    {
        SetPage(1);
    }


    private async void scanBtn_Clicked(object sender, EventArgs e)
    {
        //QR Scanner full page
        //await Navigation.PushAsync(new ScanPage());
    }

    private void notiBtn_Clicked(object sender, EventArgs e)
    {
        SetPage(2);
    }
    private void settingBtn_Clicked(object sender, EventArgs e)
    {
        SetPage(3);
    }
}