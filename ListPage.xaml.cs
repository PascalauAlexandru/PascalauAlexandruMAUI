using PascalauAlexandruLab7.Models;

namespace PascalauAlexandruLab7;

public partial class ListPage : ContentPage
{
	public ListPage()
	{
		InitializeComponent();
	}

    async void OnChooseButtonClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ProductPage((ShopList)
        this.BindingContext)
        {
            BindingContext = new Product()
        });
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        var shopl = (ShopList)BindingContext;
        listView.ItemsSource = await App.Database.GetListProductsAsync(shopl.ID);
    }


    async void OnSaveButtonClicked(object sender, EventArgs e)
    {
        var slist = (ShopList)BindingContext;
        slist.Date = DateTime.UtcNow;
        await App.Database.SaveShopListAsync(slist);
        await Navigation.PopAsync();
    }
    async void OnDeleteButtonClicked(object sender, EventArgs e)
    {
        var slist = (ShopList)BindingContext;
        await App.Database.DeleteShopListAsync(slist);
        await Navigation.PopAsync();
    }

    async void OnDeleteItemButtonClicked(object sender, EventArgs e)
    {
        //Verificam daca utilizatorul a selectat un produs din lista 
        Product product = listView.SelectedItem as Product;

        //obtinem lista curenta 
        var shopList = BindingContext as ShopList;

        //validam ca avem datele necesare 
        if (product != null && shopList != null)
        {
            //Apelam functia care sterge legarura , nu produsul in sine 
            await App.Database.DeleteListProductAsync(shopList.ID, product.ID);
            //reincarcam lista pentru a vedea produsul disparut 
            listView.ItemsSource = await App.Database.GetListProductsAsync(shopList.ID);
        }
    }



}