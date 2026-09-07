using MauiAppMinhasCompras.Models;

namespace MauiAppMinhasCompras.Views;

public partial class NovoProduto : ContentPage
{
    public NovoProduto()
    {
        InitializeComponent();
    }

    private async void BtnSalvar_Clicked(object sender, EventArgs e)
    {
        try
        {
            Produto produto = new Produto
            {
                Descricao = txt_descricao.Text,
                Quantidade = double.Parse(txt_quantidade.Text),
                Preco = double.Parse(txt_preco.Text)
            };

            await App.Db.Insert(produto);

            await DisplayAlert(
                "Sucesso!",
                "Produto cadastrado com sucesso",
                "OK");

            txt_descricao.Text = "";
            txt_quantidade.Text = "";
            txt_preco.Text = "";
        }
        catch (Exception ex)
        {
            await DisplayAlert(
                "Ops!! Algo deu errado.",
                ex.Message,
                "TENTAR NOVAMENTE");
        }
    }
}