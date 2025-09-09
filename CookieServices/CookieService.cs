public class CookieService : ICookieService
    {
        private readonly Dictionary<string, (string Value, DateTime? Expiry)> _cookies = new();

        public void SetCookie(string name, string value, TimeSpan? expiry = null)
        {
            var expiryDate = expiry.HasValue ? DateTime.UtcNow.Add(expiry.Value) : (DateTime?)null;
            _cookies[name] = (value, expiryDate);
        }

        public string? GetCookie(string name)
        {
            if (_cookies.TryGetValue(name, out var cookie))
            {
                if (cookie.Expiry.HasValue && cookie.Expiry.Value < DateTime.UtcNow)
                {
                    _cookies.Remove(name);
                    return null;
                }
                return cookie.Value;
            }
            return null;
        }

        public void RemoveCookie(string name)
        {
            _cookies.Remove(name);
        }

        public void ClearAllCookies()
        {
            _cookies.Clear();
        }
    }