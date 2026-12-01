using System.ComponentModel;
using System.Text.Json;
using ECommerce.Application.UseCases.Catalog;
using ModelContextProtocol.Server;

namespace ECommerce.Api.Mcp;

[McpServerToolType]
public static class CatalogTools
{
    private static readonly JsonSerializerOptions Json = new() { WriteIndented = true };

    [McpServerTool(Name = "listar_categorias", ReadOnly = true)]
    [Description("Lista las categorías de la tienda de crochet (nombre, slug y descripción).")]
    public static async Task<string> ListarCategorias(GetCategoriesUseCase useCase)
    {
        var categorias = await useCase.Execute();
        return JsonSerializer.Serialize(categorias, Json);
    }

    [McpServerTool(Name = "listar_productos", ReadOnly = true)]
    [Description("Lista los productos publicados con paginación. Se puede filtrar por el slug de una categoría.")]
    public static async Task<string> ListarProductos(
        GetPublishedProductsCase useCase,
        [Description("Número de página, empieza en 1.")] int pagina = 1,
        [Description("Productos por página (1 a 50).")] int porPagina = 12,
        [Description("Slug de la categoría para filtrar. Opcional.")] string? categoria = null)
    {
        porPagina = Math.Clamp(porPagina, 1, 50);
        var resultado = await useCase.Execute(Math.Max(pagina, 1), porPagina, categoria);
        return JsonSerializer.Serialize(resultado, Json);
    }

    [McpServerTool(Name = "ver_producto", ReadOnly = true)]
    [Description("Devuelve el detalle de un producto (precio, stock, categoría e imágenes) a partir de su id.")]
    public static async Task<string> VerProducto(
        GetProductDetailsUseCase useCase,
        [Description("Id del producto (GUID).")] string id)
    {
        if (!Guid.TryParse(id, out var productId))
            return "El id no es válido. Debe ser un GUID.";

        var producto = await useCase.Execute(productId);
        return producto is null
            ? "No existe un producto con ese id."
            : JsonSerializer.Serialize(producto, Json);
    }
}