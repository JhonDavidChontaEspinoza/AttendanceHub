namespace AuthCheck.Application.UseCases.Auth.QrStatus;

public record QrStatusResponse(bool Exists, bool Consumed, bool Expired);

