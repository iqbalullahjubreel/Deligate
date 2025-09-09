
public interface ICookieService
{
    void SetCookie(string name, string value, TimeSpan? expiry = null);
    string? GetCookie(string name);
    void RemoveCookie(string name);
    void ClearAllCookies();
}