
namespace WebApp.Models;

public class SiteProvide : BaseProvider
{
    public SiteProvide(IHttpContextAccessor httpContextAccessor) : base(httpContextAccessor)
    {
    }

    CategoryReponsitory? category;
    SubCategoryReponsitory? subCategory;
    ProductReponsitory? product;
    CartReponsitory? cart;
    UserReponsitory? user;
    RoleReponsitory? role;
    InvoiceReponsitory? invoice;
    VnPaymentResponseReponsitory? vnPaymentResponse;
    public CategoryReponsitory Category => category ??= new CategoryReponsitory(Context);
    public SubCategoryReponsitory SubCategory => subCategory ??= new SubCategoryReponsitory(Context);
    public ProductReponsitory Product => product ??= new ProductReponsitory(Context);
    public CartReponsitory Cart => cart ??= new CartReponsitory(Context);
    public InvoiceReponsitory Invoice => invoice ??= new InvoiceReponsitory(Context);
    public UserReponsitory User => user ??= new UserReponsitory(Context);
    public RoleReponsitory Role => role ??= new RoleReponsitory(Context);
    public VnPaymentResponseReponsitory VnPaymentResponse => vnPaymentResponse ??= new VnPaymentResponseReponsitory(Context);
}