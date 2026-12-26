namespace Microsoft.Extensions.DependencyInjection;

/// <summary>
/// Mapster 服务注册与配置扩展
/// </summary>
public static class MapsterServiceCollectionExtensions
{
    /// <summary>
    /// 添加 Mapster 对象映射配置（支持多次调用合并到同一 <see cref="TypeAdapterConfig"/>）
    /// </summary>
    /// <param name="services"></param>
    /// <param name="configure"></param>
    /// <returns></returns>
    public static IServiceCollection AddMapster(
        this IServiceCollection services,
        Action<TypeAdapterConfig> configure)
    {
        var config = services
            .FirstOrDefault(static d => d.ServiceType == typeof(TypeAdapterConfig))
            ?.ImplementationInstance as TypeAdapterConfig;
        if (config is null)
        {
            config = new TypeAdapterConfig();
            services.AddSingleton(config);
        }

        configure(config);
        services.TryAddScoped<IMapper, ServiceMapper>();
        return services;
    }

    /// <summary>
    /// 向 <see cref="TypeAdapterConfig"/> 应用单个映射配置类
    /// </summary>
    /// <typeparam name="TRegister"></typeparam>
    /// <param name="config"></param>
    /// <returns></returns>
    public static TypeAdapterConfig AddProfile<TRegister>(this TypeAdapterConfig config)
        where TRegister : IRegister, new()
    {
        config.Apply(new TRegister());
        return config;
    }
}