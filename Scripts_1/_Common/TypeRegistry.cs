using System;
using System.Collections;
using System.Collections.Generic;
using _Common.Interfaces;
using UnityEngine;

namespace _Common
{
    [Serializable]
    public class TypeRegistry<T1> where T1 : IProvider
    {
        public int Count => _providers.Count;

        [SerializeField] protected Dictionary<Type, IProvider> _providers = new();

        /// <summary>
        /// Register provider of given type to registry
        /// </summary>
        /// <param name="provider">Instance of the class which implements <see cref="IProvider"/> interface.</param>
        /// <typeparam name="T">Any type which implements <see cref="IProvider"/></typeparam>
        public void RegisterProvider<T>(IProvider provider) where T : class, T1
        {
            RegisterProviderImpl(provider.GetProviderType(), provider);
        }

        /// <summary>w
        /// Registers provider in more easier way by its type determination
        /// </summary>
        /// <param name="provider">Instance of the class which implements <see cref="IProvider"/> interface.</param>
        public void RegisterProvider(IProvider provider)
        {
            RegisterProviderImpl(provider.GetProviderType(), provider);
        }

        public bool TryRegisterProvider<T>(IProvider provider) where T : class, T1
        {
            if (_providers.ContainsKey(provider.GetProviderType()))
            {
                return false; // Provider already exists
            }

            RegisterProviderImpl(provider.GetProviderType(), provider);
            return true;
        }


        /// <summary>
        ///  Removes system provider of given type from the registry
        /// </summary>
        /// <param name="provider">Instance of the class which implements <see cref="IProvider"/> interface.</param>
        /// <typeparam name="T">Any type which implements <see cref="IProvider"/></typeparam>
        public void UnregisterProvider<T>(IProvider provider) where T : class, T1
        {
            UnregisterProviderImpl(typeof(T), provider);
        }

        /// <summary>
        /// Removes the provider from registry by its type automatically 
        /// </summary>
        /// <param name="provider">Instance of the class which implements <see cref="IProvider"/> interface.</param>
        public void UnregisterProvider(IProvider provider)
        {
            UnregisterProviderImpl(provider.GetProviderType(), provider);
        }

        /// <summary>
        /// Removes the provider from registry by its type automatically
        /// </summary>
        /// <typeparam name="T"></typeparam>
        public void UnregisterProvider<T>() where T : class, T1
        {
            _providers.Remove(typeof(T));
        }

        /// <summary>
        /// Return a provider from registry if exists, otherwise throw the exception. 
        /// </summary>
        /// <typeparam name="T">Any type which implements <see cref="IProvider"/></typeparam>
        /// <returns>Instance of <see cref="IProvider"/> class registered.</returns>
        /// <exception cref="Exception"> message in case of non-existing provider.</exception>
        public T GetProvider<T>() where T : class, T1
        {
            _providers.TryGetValue(typeof(T), out IProvider provider);
            if (provider == null)
            {
                throw new Exception($"Provider of type:{typeof(T)} does not exist.");
            }

            return provider as T;
        }

        public IProvider GetProvider(Type type)
        {
            _providers.TryGetValue(type, out IProvider provider);
            if (provider == null)
            {
                throw new Exception($"Provider of type:{type} does not exist.");
            }

            return provider;
        }

        /// <summary>
        /// Boolean style of getting provider with try get pattern
        /// </summary>
        /// <param name="outProvider"></param>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public bool TryGetProvider<T>(out T outProvider) where T : class, T1
        {
            outProvider = default(T);
            _providers.TryGetValue(typeof(T), out IProvider provider);
            if (provider == null)
            {
                return false;
            }

            outProvider = provider as T;
            return true;
        }

        /// <summary>
        /// Clears the provider registry 
        /// </summary>
        public void Clear()
        {
            _providers.Clear();
        }


        /// <summary>
        /// Core implementation of provider registration
        /// </summary>
        /// <param name="type">Type of <see cref="IProvider"/></param>
        /// <param name="provider">Instance of class which implements <see cref="IProvider"/></param>
        private void RegisterProviderImpl(Type type, IProvider provider)
        {
            _providers[type] = provider;
        }

        /// <summary>
        ///  Core implementation of removal of provider
        /// </summary>
        /// <param name="type">Type of <see cref="IProvider"/></param>
        /// <param name="provider">Instance of class which implements <see cref="IProvider"/></param>
        private void UnregisterProviderImpl(Type type, IProvider provider)
        {
            if (_providers.TryGetValue(type, out var outProvider) &&
                outProvider == provider)
            {
                _providers.Remove(type);
            }
        }

        // public IProvider this[Type type]
        // {
        //     get => _providers[type];
        //     set => _providers[type] = value;
        // }

        public IEnumerable GetProviders<T>()
        {
            List<T> providers = new();
            foreach (var provider in _providers)
            {
                if (provider.Value is T typeProvider)
                {
                    providers.Add(typeProvider);
                }
            }

            return providers;
        }

        public IEnumerable<IProvider> GetAllProviders()
        {
            return _providers.Values;
        }
    }
}