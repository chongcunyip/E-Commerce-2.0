namespace E_Commerce2._0.Common.Common.Enum
{
    public enum ProductStatus
    {
        Draft, //商家正在编辑中
        Pending, // 已待定 等待Admin审核
        Active, //正在售卖
        OutOfStock, //卖完了 = 缺货
        Inactive, //拒绝上架
        Rejected, //Admin拒绝上架
        Deleted //删除
           
    }
}
