namespace CommonHandler
{
    /// <summary>
    /// 后台订单验证
    /// </summary>
    // public class BackendReciptValidation
    // {
    //     /// <summary>
    //     /// 安卓交易验证
    //     /// </summary>
    //     /// <param name="andoridPurchaseToken"></param>
    //     /// <param name="assetID"></param>
    //     public void AndroidPurchaseVerification(string andoridPurchaseToken,int assetID) {
    //         LootLockerSDKManager.AndroidPurchaseVerification(andoridPurchaseToken,assetID, (response) => {
    //             if (response.success) {
    //                 Debug.Log("交易验证成功，将发放商品ID："+assetID);
    //             }
    //         });
    //     }
    //     // https://ref.lootlocker.com/game-api/#purchase-call
    //
    //
    //     /// <summary>
    //     /// IOS交易验证
    //     /// </summary>
    //     /// <param name="receipt"></param>
    //     public void IOSPurchaseVerification(string receipt) {
    //         LootLockerSDKManager.IosPurchaseVerification(receipt, (response) => {
    //             if (response.success) {
    //                 Debug.Log("交易验证成功，将发放商品ID："+response.order_id);
    //             }
    //         });
    //     }
    //    
    //    
    //     //https://docs.unity3d.com/Manual/UnityIAPPurchaseReceipts.html 是两者需要回执Receipts的
    //
    //     public void GetOrder(int assetID) {
    //         LootLockerSDKManager.PollOrderStatus(assetID, (response) => {
    //             if (response.success) {
    //                
    //             }
    //         });
    //     }
    //
    //     public void GetOrderDetails() {
    //     }
    //
    //     public void PurchaseNormal(int assetID,int variationID) {
    //         LootLockerSDKManager.NormalPurchaseCall(assetID,variationID, (response) => {
    //            
    //         });
    //     }
    //
    //     public void PurchaseRental(int assetID,int variationID,int rentalOptionID) {
    //         LootLockerSDKManager.RentalPurchaseCall(assetID,variationID,rentalOptionID, (response) => {
    //            
    //            
    //         });
    //     }
    // }
}