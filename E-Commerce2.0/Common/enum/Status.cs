namespace E_Commerce2._0.Common.Common.Enum
{
    public enum Status
    {
        Inactive , //待处理
        Pending,//等待管理员处理
        Active, //已激活,正常使用
        Suspended, //已暂停,暂时封禁
        Locked,//已锁定,密码错误过多被封锁
        Banned,//已封禁,永久拉黑
        Deleted//已删除
    }
}