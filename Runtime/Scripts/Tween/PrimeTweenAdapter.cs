using System;
using System.Linq;
using System.Reflection;

namespace SGGame.CommonUINext
{
    public static class PrimeTweenAdapter
    {
        public static bool TryValueTween(float from, float to, float duration, Action<float> onUpdate)
        {
            try
            {
                var assemblies = AppDomain.CurrentDomain.GetAssemblies();
                foreach (var a in assemblies)
                {
                    Type[] types = null;
                    try { types = a.GetTypes(); } catch { continue; }
                    foreach (var t in types)
                    {
                        var methods = t.GetMethods(BindingFlags.Public | BindingFlags.Static | BindingFlags.Instance);
                        foreach (var m in methods)
                        {
                            var name = m.Name.ToLowerInvariant();
                            if (!(name.Contains("value") || name.Contains("to") || name.Contains("tween"))) continue;
                            var ps = m.GetParameters();
                            if (ps.Length == 4 && ps[0].ParameterType == typeof(float) && ps[1].ParameterType == typeof(float) && ps[2].ParameterType == typeof(float) && ps[3].ParameterType == typeof(Action<float>))
                            {
                                try
                                {
                                    m.Invoke(null, new object[] { from, to, duration, onUpdate });
                                    return true;
                                }
                                catch { }
                            }
                        }
                    }
                }
            }
            catch { }
            return false;
        }
    }
}
