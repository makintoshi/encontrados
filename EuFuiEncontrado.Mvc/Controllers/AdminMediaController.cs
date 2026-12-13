using EuFuiEncontrado.Mvc.Media;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EuFuiEncontrado.Mvc.Controllers;

[Authorize(Roles = "Administrator")]
[Route("admin/midias")]
public sealed class AdminMediaController(
    IMediaStorageService mediaStorage,
    IConfiguration configuration,
    ILogger<AdminMediaController> logger) : Controller
{
    private static readonly HashSet<string> AllowedTypes = ["image/jpeg", "image/png", "image/webp"];
    private static readonly HashSet<string> AllowedExtensions = [".jpg", ".jpeg", ".png", ".webp"];

    [HttpGet("")]
    public async Task<IActionResult> Index(CancellationToken ct)
    {
        try { return View(await mediaStorage.ListImagesAsync(ct)); }
        catch (Exception ex)
        {
            logger.LogError(ex, "Falha ao listar imagens do armazenamento.");
            ViewData["MediaError"] = "Não foi possível carregar a biblioteca. Confira o bucket e as permissões do Cloud Run.";
            return View(Array.Empty<MediaAssetViewModel>());
        }
    }

    [HttpPost("upload")]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(6 * 1024 * 1024)]
    public async Task<IActionResult> Upload(IFormFile? file, CancellationToken ct)
    {
        if (file is null || file.Length == 0)
            return BadRequest(new { message = "Selecione uma imagem." });

        var maxBytes = configuration.GetValue<long?>("MediaStorage:MaxFileSizeBytes") ?? 5 * 1024 * 1024;
        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (file.Length > maxBytes)
            return BadRequest(new { message = "A imagem deve ter no máximo 5 MB." });
        if (!AllowedTypes.Contains(file.ContentType.ToLowerInvariant()) || !AllowedExtensions.Contains(extension))
            return BadRequest(new { message = "Formato não permitido. Envie JPG, PNG ou WebP." });

        await using var stream = new MemoryStream();
        await file.CopyToAsync(stream, ct);
        if (!HasValidImageSignature(stream, extension))
            return BadRequest(new { message = "O arquivo não parece ser uma imagem válida." });

        stream.Position = 0;
        try
        {
            var url = await mediaStorage.UploadImageAsync(stream, file.FileName, file.ContentType, ct);
            return Ok(new { url });
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Falha ao enviar imagem para o armazenamento.");
            return StatusCode(500, new { message = "Não foi possível enviar a imagem. Verifique a configuração do armazenamento." });
        }
    }

    private static bool HasValidImageSignature(Stream stream, string extension)
    {
        // CopyToAsync deixa o stream na posição final; a assinatura precisa ser lida desde o início.
        stream.Position = 0;
        Span<byte> header = stackalloc byte[12];
        var read = stream.Read(header);
        stream.Position = 0;
        if (extension is ".jpg" or ".jpeg")
            return read >= 3 && header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF;
        if (extension == ".png")
            return read >= 8 && header[..8].SequenceEqual(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 });
        if (extension == ".webp")
            return read >= 12 && header[..4].SequenceEqual("RIFF"u8) && header[8..12].SequenceEqual("WEBP"u8);
        return false;
    }
}
