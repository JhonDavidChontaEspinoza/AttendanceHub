using AuthCheck.Application.Interfaces;

namespace AuthCheck.Application.UseCases.Auth.QrStatus;

public class GetQrLoginStatusUseCase(IQrLoginSessionService qrLoginSessionService)
{
    public async Task<QrStatusResponse> ExecuteAsync(string token, string userId)
    {
        var (exists, consumed, expired) = await qrLoginSessionService.GetStatusAsync(token, userId);
        return new QrStatusResponse(exists, consumed, expired);
    }
}

