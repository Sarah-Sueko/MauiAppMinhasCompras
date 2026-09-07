using System.Collections.ObjectModel;
using MauiAppMinhasCompras.Models;

namespace MauiAppMinhasCompras.Views;

public partial class ListaProduto : ContentPage
{
    public ObservableCollection<Produto> Produtos { get; set; }

    public ListaProduto()
    {
        InitializeComponent();

        Produtos = new ObservableCollection<Produto>();

        BindingContext = this;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        try
        {
            await CarregarProdutos();
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync(
                "Ops",
                ex.Message,
                "OK");
        }
    }

    private async Task CarregarProdutos()
    {
        var lista = await App.Db.GetAll();

        Produtos.Clear();

        foreach (var produto in lista)
        {
            Produtos.Add(produto);
        }
    }

    // busca
    private async void OnSearchTextChanged(
        object sender,
        TextChangedEventArgs e)
    {
        try
        {
            string texto = e.NewTextValue ?? "";

            List<Produto> lista;

            if (string.IsNullOrWhiteSpace(texto))
            {
                lista = await App.Db.GetAll();
            }
            else
            {
                lista = await App.Db.Search(texto);
            }

            Produtos.Clear();

            foreach (var produto in lista)
            {
                Produtos.Add(produto);
            }
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync(
                "Ops",
                ex.Message,
                "OK");
        }
    }

    // seleção
    private async void OnProdutoSelecionado(
        object sender,
        SelectionChangedEventArgs e)
    {
        try
        {
            if (e.CurrentSelection.Count == 0)
                return;

            Produto produto =
                e.CurrentSelection[0] as Produto;

            if (produto == null)
                return;

            ((CollectionView)sender).SelectedItem = null;

            await Navigation.PushAsync(
                new EditarProduto(produto));
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync(
                "Ops",
                ex.Message,
                "OK");
        }
    }

    // exclusão
    private async void BtnExcluir_Clicked(
        object sender,
        EventArgs e)
    {
        try
        {
            Button botao = sender as Button;

            Produto produto =
                botao?.CommandParameter as Produto;

            if (produto == null)
                return;

            bool resposta = await DisplayAlertAsync(
                "Excluir produto",
                $"Deseja excluir o produto \"{produto.Descricao}\"?",
                "Sim",
                "Não");

            if (!resposta)
                return;

            await App.Db.Delete(produto.Id);

            Produtos.Remove(produto);

            await DisplayAlertAsync(
                "Sucesso!",
                "Produto excluído com sucesso.",
                "OK");
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync(
                "Ops!! Algo deu errado.",
                ex.Message,
                "TENTAR NOVAMENTE");
        }
    }
}