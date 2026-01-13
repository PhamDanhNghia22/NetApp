namespace WebApp.Models;

public abstract class BaseReponsitory
{
    public DatabaseContext context;

    public BaseReponsitory(DatabaseContext context) => this.context = context;
}