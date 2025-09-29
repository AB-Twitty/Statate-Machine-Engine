using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Twitty.StateMachine.Contracts.Builders;
using Twitty.StateMachine.Contracts.Builders.Strategies;
using Twitty.StateMachine.Contracts.Handlers;
using Twitty.StateMachine.Contracts.Models;
using Twitty.StateMachine.Contracts.Requests;
using Twitty.StateMachine.Enums;
using Twitty.StateMachine.Imp.Builders;
using Twitty.StateMachine.Imp.Builders.Strategies;
using Twitty.StateMachine.Imp.Handlers.Adapters;
using Twitty.StateMachine.Imp.Requests;

namespace Twitty.StateMachine.Registrar
{
    /// <summary>
    /// Provides extension methods for registering state machine services and handlers in the dependency injection container.
    /// </summary>
    public static class StateMachineRegistrar
    {
        /// <summary>
        /// Registers a state machine for the specified aggregate type.
        /// </summary>
        /// <typeparam name="TAggregate">The aggregate type.</typeparam>
        /// <param name="services">The service collection.</param>
        /// <param name="options">The configuration options for the state machine.</param>
        /// <returns>The updated service collection.</returns>
        public static IServiceCollection AddStateMachine<TAggregate>(
                this IServiceCollection services,
                Action<StateMachineOptions> options)
            where TAggregate : class, IStateful
        {
            services.AddTransient(sp =>
            {
                var opts = new StateMachineOptions();
                options.Invoke(opts);

                var builder = sp.GetRequiredService<IStateMachineBuilder>();
                return builder.Build<TAggregate>(opts.BuilderModel);
            });

            return services;
        }

        /// <summary>
        /// Registers a transition handler with a request provider for a specific aggregate and request type.
        /// </summary>
        /// <typeparam name="THandler">The handler type.</typeparam>
        /// <typeparam name="TAggregate">The aggregate type.</typeparam>
        /// <typeparam name="TRequest">The request type.</typeparam>
        /// <param name="services">The service collection.</param>
        /// <param name="configureOptions">The configuration action for the request provider options.</param>
        /// <param name="handlerKey">The unique key for the handler registration.</param>
        /// <param name="lifetime">The service lifetime.</param>
        /// <returns>The updated service collection.</returns>
        public static IServiceCollection AddTransitionWithRequestHandler<THandler, TAggregate, TRequest>(
                this IServiceCollection services,
                Action<RequestProviderOptions<TAggregate, TRequest>> configureOptions,
                string? handlerKey = null,
                ServiceLifetime lifetime = ServiceLifetime.Transient)
            where THandler : class, ITransitionWithRequestHandler<TAggregate, TRequest>
            where TAggregate : class, IStateful
            where TRequest : class
        {
            handlerKey ??= typeof(THandler).FullName!;

            // Register the RequestProviderOptions and IRequestProvider
            services.Configure(handlerKey, configureOptions);
            services.AddKeyedTransient<IRequestProvider<TAggregate, TRequest>>(handlerKey, (sp, _) =>
            {
                var optionsMonitor = sp.GetRequiredService<IOptionsMonitor<RequestProviderOptions<TAggregate, TRequest>>>();
                var options = optionsMonitor.Get(handlerKey);
                return new OptionsRequestProvider<TAggregate, TRequest>(options);
            });

            services.Add(new ServiceDescriptor(
                typeof(THandler),
                handlerKey,
                typeof(THandler),
                lifetime
            ));

            services.Add(new ServiceDescriptor(
                typeof(ITransitionHandler<TAggregate>),
                handlerKey,
                (sp, _) =>
                {
                    var handler = sp.GetRequiredKeyedService<THandler>(handlerKey);
                    var reqProvider = sp.GetRequiredKeyedService<IRequestProvider<TAggregate, TRequest>>(handlerKey);
                    return new RequestProviderHandlerAdapterDecorator<TAggregate, TRequest>(handler, reqProvider);
                },
                lifetime
            ));

            return services;
        }

        /// <summary>
        /// Registers a transition handler with a request provider for a non-generic aggregate type.
        /// </summary>
        /// <typeparam name="THandler">The handler type.</typeparam>
        /// <typeparam name="TRequest">The request type.</typeparam>
        /// <param name="services">The service collection.</param>
        /// <param name="configureOptions">The configuration action for the request provider options.</param>
        /// <param name="handlerKey">The unique key for the handler registration.</param>
        /// <param name="lifetime">The service lifetime.</param>
        /// <returns>The updated service collection.</returns>
        public static IServiceCollection AddTransitionWithRequestHandler<THandler, TRequest>(
                this IServiceCollection services,
                Action<RequestProviderOptions<IStateful, TRequest>> configureOptions,
                string? handlerKey = null,
                ServiceLifetime lifetime = ServiceLifetime.Transient)
            where THandler : class, ITransitionWithRequestHandler<TRequest>
            where TRequest : class
        {
            return AddTransitionWithRequestHandler<THandler, IStateful, TRequest>(services, configureOptions, handlerKey, lifetime);
        }

        /// <summary>
        /// Registers a strongly-typed transition handler for a specific aggregate type.
        /// </summary>
        /// <typeparam name="THandler">The handler type.</typeparam>
        /// <typeparam name="TAggregate">The aggregate type.</typeparam>
        /// <param name="services">The service collection.</param>
        /// <param name="handlerKey">The unique key for the handler registration.</param>
        /// <param name="lifetime">The service lifetime.</param>
        /// <returns>The updated service collection.</returns>
        public static IServiceCollection AddTransitionHandler<THandler, TAggregate>(
                this IServiceCollection services,
                string? handlerKey = null,
                ServiceLifetime lifetime = ServiceLifetime.Transient)
            where THandler : class, ITransitionHandler<TAggregate>
            where TAggregate : class, IStateful
        {
            handlerKey ??= typeof(THandler).FullName!;

            services.Add(new ServiceDescriptor(
                typeof(ITransitionHandler<TAggregate>),
                handlerKey,
                typeof(THandler),
                lifetime
            ));

            return services;
        }

        /// <summary>
        /// Registers a non-generic transition handler.
        /// </summary>
        /// <typeparam name="THandler">The handler type.</typeparam>
        /// <param name="services">The service collection.</param>
        /// <param name="handlerKey">The unique key for the handler registration.</param>
        /// <param name="lifetime">The service lifetime.</param>
        /// <returns>The updated service collection.</returns>
        public static IServiceCollection AddTransitionHandler<THandler>(
                this IServiceCollection services,
                string? handlerKey = null,
                ServiceLifetime lifetime = ServiceLifetime.Transient)
            where THandler : class, ITransitionHandler
        {
            handlerKey ??= typeof(THandler).FullName!;

            services.Add(new ServiceDescriptor(
                typeof(ITransitionHandler),
                handlerKey,
                typeof(THandler),
                lifetime
            ));

            return AddTransitionHandler<THandler, IStateful>(services, handlerKey, lifetime);
        }

        /// <summary>
        /// Registers the core state machine services.
        /// </summary>
        /// <param name="services">The service collection.</param>
        /// <returns>The updated service collection.</returns>
        public static IServiceCollection AddBasedStateMachineServices(this IServiceCollection services)
        {
            services.AddScoped<IStateMachineBuilder, StateMachineBuilder>();

            #region Builder Strategies
            services.AddKeyedScoped<IStateMachineBuilderStrategy, StateMachineFromConfigurationBuilderStrategy>(BuilderStrategyType.FromConfiguration);
            #endregion

            return services;
        }
    }
}