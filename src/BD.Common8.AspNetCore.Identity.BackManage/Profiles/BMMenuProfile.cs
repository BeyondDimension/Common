namespace BD.Common8.AspNetCore.Profiles;

/// <summary>
/// 用于系统菜单的 Mapster 映射配置
/// </summary>
public sealed class BMMenuProfile : IRegister
{
    /// <inheritdoc/>
    public void Register(TypeAdapterConfig config)
    {
        config.ForType<BMMenu, BMMenuTreeItem>();
    }
}