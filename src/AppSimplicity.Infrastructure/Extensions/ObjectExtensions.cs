using Newtonsoft.Json;

namespace Infrastructure.Extensions
{
    public static class ObjectExtensions
    {
        /// <summary>
        /// Creates an exact memory copy of instance of an object
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="source"></param>
        /// <returns></returns>
        public static T Clone<T>(this T source) where T : class
        {
            var settings = new JsonSerializerSettings()
            {
                ReferenceLoopHandling = ReferenceLoopHandling.Ignore, 
            };
            var serialized = JsonConvert.SerializeObject(source, settings);
            return JsonConvert.DeserializeObject<T>(serialized);
        }

        /// <summary>
        /// Tests if entity is null, if it is, it throws an EntityNotFound exception
        /// </summary>
        /// <param name="source"></param>
        /// <param name="id"></param>
        /// <typeparam name="T"></typeparam>
        public static T ThrowNotFoundIfNull<T>(this T source, int id) where T : class
        {
            if (source == null)
            {
                throw new EntityNotFoundException($"Unable to locate entity{typeof(T).FullName} with ID:{id}");
            }

            return source;
        }
        
        public static T ThrowNotFoundIfNull<T>(this T source, string message) where T : class
        {
            if (source == null)
            {
                throw new EntityNotFoundException(message);
            }

            return source;
        }
    }
}
