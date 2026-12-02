using TodoListMVC.Controllers;

namespace TodoListMVC.Areas.Admin.Controllers
{
    /// <summary>
    /// Lớp cha của các controller quản trị. Quyền vào Area Admin do AdminOnlyAttribute (đăng ký toàn cục) kiểm tra.
    /// </summary>
    public abstract class AdminBaseController : AppController
    {
    }
}
