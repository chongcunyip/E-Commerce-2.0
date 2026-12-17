namespace E_Commerce2._0.Common.Common.Enum
{
    public enum OrderStatus
    {
        PendingPayment, //(待付款),订单已创建,但钱还没付

        Processing,//(已付款/处理中) 钱已付,卖家正在打包

        Shipped,//(已发货)卖家已发货,在路上

        Completed,//(已送达/完成):顾客收到包货

        Cancelled,//(已取消):顾客或卖家取消了订单

        Refunded//(已退款):发生了退款或退货
    }
}