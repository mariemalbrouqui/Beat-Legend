namespace Beat_Legend.Services;

public interface IServiceApi
{
    Task<bool> SeConnecterAsync(string username, string password);
    Task<string?> InscrireAsync(string username, string password, string displayName);
    Task SeDeconnecterAsync();
}

public interface INavigationService
{
    Task AllerVersAsync(string route);
    Task<bool> ConfirmerAsync(string titre, string message, string oui, string non);
}
