using AuthCheck.Application.Dtos;
using AuthCheck.Application.Interfaces;
using Microsoft.Extensions.Options;

namespace AuthCheck.Application.UseCases.Auth.QrCreate;

public class CreateQrLoginSessionUseCase(
    IQrLoginSessionService qrLoginSessionService,
    IOptions<FrontEndUrlsOptionsDto> frontEndOptions)
{
    public async Task<QrCreateResponse> ExecuteAsync(string userId)
    {
        var (token, expiresAt) = await qrLoginSessionService.CreateAsync(userId, TimeSpan.FromSeconds(60));
        var url = $"{frontEndOptions.Value.WebClient}/qr-login?token={Uri.EscapeDataString(token)}";
        return new QrCreateResponse(url, token, expiresAt);
    }
}
