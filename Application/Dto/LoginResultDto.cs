namespace Application.Dto
{
    public record LoginResultDto(string Token, Guid UserId, string UserName);
}
