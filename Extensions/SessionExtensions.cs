using Newtonsoft.Json;
using System.Text;

namespace Anana_Restaurant.Extensions
{
    // This class adds the 'Set' and 'Get' methods to the ISession interface
    public static class SessionExtensions
    {
        public static void Set<T>(this ISession session, string key, T value)
        {
            session.SetString(key, JsonConvert.SerializeObject(value));
        }

        public static T Get<T>(this ISession session, string key)
        {
            var value = session.GetString(key);
            // If the key is not found, return the default value (e.g., null)
            return value == null ? default : JsonConvert.DeserializeObject<T>(value);
        }
    }
}