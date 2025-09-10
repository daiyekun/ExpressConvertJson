using System;
using System.Collections.Concurrent;
using System.Linq;
using System.Reflection;

namespace Game.ExpressJson.Common.Core
{
    /// <summary>
    /// 类型换成器 用来提升性能
    /// </summary>
    internal static class TypeResolver
    {
        private static readonly ConcurrentDictionary<string, Type> _typeCache = new();
        private static readonly ConcurrentDictionary<(Type, string), MethodInfo> _methodCache = new();
        private static readonly ConcurrentDictionary<(Type, string), MemberInfo> _memberCache = new();

        public static Type GetType(string name) =>
            _typeCache.GetOrAdd(name, n => Type.GetType(n, throwOnError: true)!);

        public static MethodInfo? GetMethod(Type declType, string methodSig) =>
            _methodCache.GetOrAdd((declType, methodSig),
                k => Array.Find(k.Item1.GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static),
                                m => m.ToString() == k.Item2));

        public static MemberInfo GetMember(Type declType, string memberName) =>
            _memberCache.GetOrAdd((declType, memberName),
                k => k.Item1.GetMember(k.Item2, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static).First());
    }
}