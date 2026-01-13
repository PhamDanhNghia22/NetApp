namespace WebApp.Models;

public abstract class BaseProvider
{
    IHttpContextAccessor accessor;
    DatabaseContext? context;
    public BaseProvider(IHttpContextAccessor httpContextAccessor) => this.accessor = httpContextAccessor;

    protected DatabaseContext Context => context ??= accessor.HttpContext?.RequestServices.GetRequiredService<DatabaseContext>() ?? throw new Exception("Not found");
}