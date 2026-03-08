using System;
using System.Linq;
using System.Reflection;

namespace Ukrainify.Installer
{
    internal class ReflectionUtils
    {
        public static T CreateInstance<T>(params object[] args) where T : class
        {
            var type = Assembly.GetEntryAssembly()?.GetTypes().Single(x => x.GetInterfaces().Contains(typeof(T)));
            var instance = Activator.CreateInstance(type, args) as T;
            if (instance == null) throw new Exception($"No implementation of {typeof(T).Name} found.");
            return instance;

        }
    }
}
