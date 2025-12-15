using Microsoft.AspNetCore.Components.Forms;

namespace Hrms.BlazorServer.Services;

public class FileUploadService
{
    private readonly HttpClient _http;

    public FileUploadService(HttpClient http)
    {
        _http = http;
    }

    public async Task<string?> UploadProfilePicture(IBrowserFile file)
    {
        using var content = new MultipartFormDataContent();

        var stream = file.OpenReadStream(5 * 1024 * 1024); // 5MB

        content.Add(new StreamContent(stream), "file", file.Name);

        var response = await _http.PostAsync("api/fileupload/profile-picture", content);

        if (!response.IsSuccessStatusCode)
            return null;

        var result = await response.Content.ReadFromJsonAsync<UploadResponse>();
        return result?.FileUrl;
    }

    private class UploadResponse
    {
        public string FileUrl { get; set; } = string.Empty;
    }
}