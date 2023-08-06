using UnityEngine;
using UnityEngine.UI;

namespace _Common.IAP_Replace_AssetID.Product
{
    /// <summary>
    /// 商品的配置资源
    /// </summary>
    [CreateAssetMenu(menuName = "IAP/Product",fileName = "Product")]
    public class ItemProduct:ItemSO {
        //配置资源
        public Image productIcon;
        public string productionID = "com.lilytec.appName.product";
        public EasyIAP_new.Scripts.ProductType productType = EasyIAP_new.Scripts.ProductType.Consumable;


        public void LoadProductItem (string prudciID = "com.lilytec.appName.product") {
            
        }
    }
}