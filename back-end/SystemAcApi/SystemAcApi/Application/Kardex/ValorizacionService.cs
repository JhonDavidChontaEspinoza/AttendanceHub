namespace SystemAcApi.Application.Kardex;

public interface IValorizacionService : Features.Kardex.Shared.IValorizacionService
{
}

public class ValorizacionService : Features.Kardex.Shared.ValorizacionService, IValorizacionService
{
}
