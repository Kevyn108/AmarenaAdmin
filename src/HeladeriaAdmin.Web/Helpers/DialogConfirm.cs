using HeladeriaAdmin.Web.Components.Shared;
using MudBlazor;

namespace HeladeriaAdmin.Web.Helpers;

public static class DialogConfirm
{
    public static async Task<bool> MostrarAsync(
        IDialogService dialogService,
        string titulo,
        string mensaje,
        string textoConfirmar = "Confirmar",
        Color color = Color.Primary)
    {
        var parameters = new DialogParameters<ConfirmDialog>
        {
            { x => x.Titulo, titulo },
            { x => x.Mensaje, mensaje },
            { x => x.TextoConfirmar, textoConfirmar },
            { x => x.ColorConfirmar, color }
        };

        var dialog = await dialogService.ShowAsync<ConfirmDialog>(titulo, parameters);
        var result = await dialog.Result;
        return result is { Canceled: false };
    }
}
