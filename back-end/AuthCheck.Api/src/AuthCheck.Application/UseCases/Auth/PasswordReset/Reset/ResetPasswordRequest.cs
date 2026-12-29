namespace AuthCheck.Application.UseCases.Auth.PasswordReset.Reset;
// Es importante recibir el email para identificar al usuario,
// el token para validarlo y la nueva contraseña.
public record ResetPasswordRequest(string Email, string Token, string NewPassword);
