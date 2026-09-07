using MauiAppMinhasCompras.Models;

namespace MauiAppMinhasCompras.Views;

public partial class EditarProduto : ContentPage
{
    private Produto produtoSelecionado;

    public EditarProduto(Produto produto)
    {
        InitializeComponent();

        produtoSelecionado = produto;

        txt_descricao.Text = produto.Descricao;
        txt_quantidade.Text = produto.Quantidade.ToString();
        txt_preco.Text = produto.Preco.ToString();
    }

    private async void BtnSalvar_Clicked(object sender, EventArgs e)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(txt_descricao.Text))
            {
                await DisplayAlertAsync(
                    "Atenção",
                    "Informe a descrição do produto.",
                    "OK");

                return;
            }

            if (!double.TryParse(
                    txt_quantidade.Text,
                    out double quantidade))
            {
                await DisplayAlertAsync(
                    "Atenção",
                    "Informe uma quantidade válida.",
                    "OK");

                return;
            }

            if (!double.TryParse(
                    txt_preco.Text,
                    out double preco))
            {
                await DisplayAlertAsync(
                    "Atenção",
                    "Informe um preço válido.",
                    "OK");

                return;
            }

            Produto produto = new Produto
            {
                Id = produtoSelecionado.Id,
                Descricao = txt_descricao.Text,
                Quantidade = quantidade,
                Preco = preco
            };

            await App.Db.Update(produto);

            await DisplayAlertAsync(
                "Sucesso",
                "Produto atualizado com sucesso!",
                "OK");

            await Navigation.PopAsync();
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