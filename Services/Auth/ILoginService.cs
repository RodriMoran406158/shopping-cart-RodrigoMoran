namespace shopping_cart_RodrigoMoran406158.Services.Auth
{
    public interface IloginService
    {
        Task<string> ValidateUserAsync(string username, string password);
    }
}
