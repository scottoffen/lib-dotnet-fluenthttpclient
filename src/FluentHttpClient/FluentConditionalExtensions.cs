namespace FluentHttpClient;

/// <summary>
/// Fluent extension methods that apply configuration to a TBuilder instance only when a condition is true.
/// </summary>
/// <remarks>
/// The <c>bool</c>-based overloads apply configuration immediately when the fluent call
/// is made. The predicate-based overloads defer evaluation until the
/// <see cref="HttpRequestMessage"/> is built.
/// </remarks>
public static class FluentConditionalExtensions
{
    /// <summary>
    /// Applies the specified configuration action to the builder when the condition is true.
    /// </summary>
    /// <remarks>
    /// The condition is evaluated immediately and the configuration action is invoked
    /// at the time this method is called. This is equivalent to a simple <c>if</c> check
    /// around the configuration logic, but keeps the control flow within the fluent
    /// pipeline.
    /// </remarks>
    /// <param name="builder">The TBuilder instance.</param>
    /// <param name="condition">The boolean condition that determines whether to apply the configuration.</param>
    /// <param name="configure">The action to invoke when the condition is true.</param>
    /// <returns>The TBuilder for method chaining.</returns>
    public static TBuilder When<TBuilder>(
        this TBuilder builder,
        bool condition,
        Action<TBuilder> configure)
        where TBuilder : HttpRequestBuilder
    {
        Guard.AgainstNull(configure, nameof(configure));

        if (condition)
        {
            configure(builder);
        }

        return builder;
    }

    /// <summary>
    /// Applies the specified configuration action to the builder when the predicate returns true.
    /// </summary>
    /// <remarks>
    /// The predicate is evaluated when the <see cref="HttpRequestMessage"/> is built,
    /// not when this method is called. The configuration action is added to the
    /// <see cref="HttpRequestBuilder.DeferredConfigurators"/> collection and will run
    /// for each built request where the predicate evaluates to true. Use this
    /// overload for conditions that depend on late-bound state such as ambient context values,
    /// feature flags, or other runtime information only available at request creation time.
    /// </remarks>
    /// <param name="builder">The TBuilder instance.</param>
    /// <param name="predicate">A function that evaluates to determine whether to apply the configuration.</param>
    /// <param name="configure">The action to invoke when the predicate returns true.</param>
    /// <returns>The TBuilder for method chaining.</returns>
    public static TBuilder When<TBuilder>(
        this TBuilder builder,
        Func<bool> predicate,
        Action<TBuilder> configure)
        where TBuilder : HttpRequestBuilder
    {
        Guard.AgainstNull(predicate, nameof(predicate));
        Guard.AgainstNull(configure, nameof(configure));

        builder.DeferredConfigurators.Add(b =>
        {
            if (predicate())
            {
                configure((TBuilder)b);
            }
        });

        return builder;
    }
}