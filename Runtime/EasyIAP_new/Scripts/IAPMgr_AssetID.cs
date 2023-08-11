#if GleyIAPiOS || GleyIAPGooglePlay || GleyIAPAmazon || GleyIAPMacOS || GleyIAPWindows
#define GleyIAPEnabled
#endif
using System.Collections.Generic;
using EasyIAP_new.Scripts;
using UnityEngine.Events;



#if GleyIAPEnabled
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using _Common.Exchange;
using _Common.IAP_Replace_AssetID;
using GleyEasyIAP;
using Unity.Services.Core;
using Unity.Services.Core.Environments;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Purchasing;
using UnityEngine.Purchasing.Security;

namespace EasyIAP_new.Scripts
{
    public class IAPManager :MonoBehaviour, IStoreListener
    {
        [SerializeField] public bool debug;
        public bool DebugMode => debug;

       // internal bool debug;
        
        private static IStoreController m_StoreController;
        private static IExtensionProvider m_StoreExtensionProvider;
        private List<StoreProcut_ID> shopProducts;
        private ConfigurationBuilder builder;
        private UnityAction<_Common.Exchange.IAPOperationStatus, string, List<StoreProcut_ID>> OnInitComplete;
        private UnityAction<_Common.Exchange.IAPOperationStatus, string, StoreProcut_ID> OnCompleteMethod;
        private UnityAction RestoreDone;


        /// <summary>
        /// Static instance of the class for easy access
        /// </summary>
        private static IAPManager instance;
        public static IAPManager Instance
        {
            get
            {
                if (instance == null)
                {
                    GameObject go = new GameObject("GleyIAPManager");
                    instance = go.AddComponent<IAPManager>();
                    DontDestroyOnLoad(go);
                }
                return instance;
            }
        }


        /// <summary>
        /// Initialize store products, Call this method once at the beginning of your game
        /// </summary>
        /// <param name="InitComplete">callback method, returns a list of all store products, use this method for initializations</param>

#if UNITY_2020_3_OR_NEWER
        public async void InitializeIAPManager(UnityAction<_Common.Exchange.IAPOperationStatus, string, List<StoreProcut_ID>> InitComplete)
        {

            var options = new InitializationOptions().SetEnvironmentName("production");
            await UnityServices.InitializeAsync(options);
#else
        public void InitializeIAPManager(UnityAction<_Common.Exchange.IAPOperationStatus, string, List<StoreProcut_ID>> InitComplete)
        {
#endif

            if (IsInitialized())
                return;

            IAPSettings_New settings = Resources.Load<IAPSettings_New>("IAPData");
            if (settings == null)
            {
                Debug.LogError("No products available -> Go to Window->Gley->Easy IAP and define your products");
                return;
            }
            shopProducts = settings.shopProducts;
            debug = settings.debug;
            if (debug)
            {
                Debug.Log(this + "Initialization Started");
                ScreenWriter.Write(this + "Initialization Started");
            }

            if (m_StoreController == null)
            {
                OnInitComplete = InitComplete;
                InitializePurchasing();
            }
        }


        /// <summary>
        /// Checks if shop is initialized 
        /// </summary>
        /// <returns>true if shop was already initialized</returns>
        public bool IsInitialized()
        {
            return m_StoreController != null && m_StoreExtensionProvider != null;
        }


        /// <summary>
        /// call this method to buy a product
        /// </summary>
        /// <param name="assetID">An enum member generated from Settings Window</param>
        /// <param name="OnCompleteMethod">callback method that returns the bought product details for initializations</param>
       // public void BuyProduct(string productName, UnityAction<IAPOperationStatus, string, StoreProduct> OnCompleteMethod)
        public void BuyProduct(int assetID, UnityAction<_Common.Exchange.IAPOperationStatus, string, StoreProcut_ID> OnCompleteMethod)
        {
            //原本是要用Enum来进行直接映射的，但是Package不能跨脚本访问
            if (debug)
            {
                Debug.Log(this + "开始处理交易， id： " + assetID);
                ScreenWriter.Write(this + "开始处理交易， id：" + assetID);//Buy Process Started for 
            }

            this.OnCompleteMethod = OnCompleteMethod;

            for (int i = 0; i < shopProducts.Count; i++)
            {
                if (shopProducts[i].assetID == assetID)
                {
                    BuyProductID(shopProducts[i].GetStoreID());
                }
                else {
                    if (debug) {
                        Debug.LogWarning($"无法从配置资源中找到名为："+assetID+"的交易商品");
                    }
                }
            }
        }


        /// <summary>
        /// Restore previously bought products (Only required on iOS)
        /// </summary>
        /// <param name="OnCompleteMethod">called when the restore process is done</param>
        public void RestorePurchases(UnityAction<_Common.Exchange.IAPOperationStatus, string, StoreProcut_ID> OnCompleteMethod)
        {
            if (!IsInitialized())
            {
                if (debug)
                {
                    Debug.Log(this + "RestorePurchases FAIL. Not initialized.");
                    ScreenWriter.Write(this + "RestorePurchases FAIL. Not initialized.");
                }
                if (RestoreDone != null)
                {
                    RestoreDone();
                }
                return;
            }

            if (Application.platform == RuntimePlatform.IPhonePlayer ||
                Application.platform == RuntimePlatform.OSXPlayer)
            {
                if (debug)
                {
                    Debug.Log(this + "RestorePurchases started ...");
                    ScreenWriter.Write(this + "RestorePurchases started ...");
                }

                this.OnCompleteMethod = OnCompleteMethod;
                var apple = m_StoreExtensionProvider.GetExtension<IAppleExtensions>();
                apple.RestoreTransactions((result) =>
                {
                    if (debug)
                    {
                        Debug.Log(this + "RestorePurchases continuing: " + result + ". If no further messages, no purchases available to restore.");
                        ScreenWriter.Write(this + "RestorePurchases continuing: " + result + ". If no further messages, no purchases available to restore.");
                    }
                    if(RestoreDone!=null)
                    {
                        RestoreDone();
                    }
                });
            }
            else
            {
                if (debug)
                {
                    Debug.Log(this + "RestorePurchases FAIL. Not supported on this platform. Current = " + Application.platform);
                    ScreenWriter.Write(this + "RestorePurchases FAIL. Not supported on this platform. Current = " + Application.platform);
                }
                if (RestoreDone != null)
                {
                    RestoreDone();
                }
                if(OnCompleteMethod!=null)
                {
                    OnCompleteMethod(_Common.Exchange.IAPOperationStatus.Fail, "Not supported on this platform.Current = " + Application.platform, null);
                }
            }
        }


        /// <summary>
        /// Restore previously bought products (Only required on iOS)
        /// </summary>
        /// <param name="OnCompleteMethod">called when a product needs to be restored/param>
        /// <param name="RestoreDone">called when restore process is done/param>
        public void RestorePurchases(UnityAction<_Common.Exchange.IAPOperationStatus, string, StoreProcut_ID> OnCompleteMethod, UnityAction RestoreDone)
        {
            this.RestoreDone = RestoreDone;
            RestorePurchases(OnCompleteMethod);
        }


        /// <summary>
        /// 获取交易商品的类型
        /// </summary>
        /// <param name="product"></param>
        /// <returns>Consumable/NonConsumable/Subscription</returns>
        public _Common.Exchange.ProductType GetProductType(int assetID)
        {
            if (IsInitialized()) {
                return shopProducts.Where(sp => sp.assetID == assetID).Select(sp => sp.productType).FirstOrDefault();
                //  return shopProducts.First(cond => String.Equals(cond.productName, product.ToString())).productType;
            }
            else
            {
                Debug.LogError("Not Initialized -> Call IAPManager.Instance.InitializeIAPManager() before anything else");
               return 0;
            }
           // return 0;
        }


        /// <summary>
        /// 获取交易商品的价值（Value）
        /// </summary>
        /// <param name="product">store product</param>
        /// <returns>the amount of in game currency received</returns>
        public int GetValue(int assetID)
        {
            if (IsInitialized())
            {
                return shopProducts.Where(sp => sp.assetID == assetID).Select(sp => sp.value).FirstOrDefault();
               // return shopProducts.First(cond => String.Equals(cond.productName, product.ToString())).value;
            }
            else
            {
                Debug.LogError("Not Initialized -> Call IAPManager.Instance.InitializeIAPManager() before anything else");
                return 0;
            }
        }


        /// <summary>
        /// Get the price and currency code of the product as a string
        /// </summary>
        /// <param name="product">store product</param>
        /// <returns>the localized price and currency of the product</returns>
        public string GetLocalizedPriceString(int assetID)
        {
            if (IsInitialized())
            {
                if (shopProducts != null)
                {
                    return shopProducts.Where(sp => sp.assetID == assetID).Select(sp => sp.localizedPriceString).FirstOrDefault();
                  //  return shopProducts.First(cond => String.Equals(cond.productName, product.ToString())).localizedPriceString;
                }
                else
                {
                    Debug.LogError("No products available -> Go to Window->Gley->Easy IAP and define your products");
                }
            }
            else
            {
                Debug.LogError("Not Initialized -> Call IAPManager.Instance.InitializeIAPManager() before anything else");
            }
            return "-";
        }


        /// <summary>
        /// Get decimal product price denominated in the local currency
        /// </summary>
        /// <param name="product">store product</param>
        /// <returns></returns>
        public int GetPrice(int assetID)
        {
            if (IsInitialized())
            {
                return shopProducts.Where(sp => sp.assetID == assetID).Select(sp => sp.price).FirstOrDefault();
               // return shopProducts.First(cond => String.Equals(cond.productName, product.ToString())).price;
            }
            else
            {
                Debug.LogError("Not Initialized -> Call IAPManager.Instance.InitializeIAPManager() before anything else");
                return 0;
            }
        }


        /// <summary>
        /// Get product currency in ISO 4217 format; e.g. GBP or USD.
        /// </summary>
        /// <param name="product">store product</param>
        /// <returns></returns>
        public string GetIsoCurrencyCode(int assetID)
        {
            if (IsInitialized())
            {
                return shopProducts.Where(sp => sp.assetID == assetID).Select(sp => sp.isoCurrencyCode).FirstOrDefault();
                //return shopProducts.First(cond => String.Equals(cond.productName, product.ToString())).isoCurrencyCode;
            }
            else
            {
                Debug.LogError("Not Initialized -> Call IAPManager.Instance.InitializeIAPManager() before anything else");
                return "-";
            }
        }


        /// <summary>
        /// Get description from the store
        /// </summary>
        /// <param name="product">store product</param>
        /// <returns></returns>
        public string GetLocalizedDescription(int assetID)
        {
            if (IsInitialized())
            {
                return shopProducts.Where(sp => sp.assetID == assetID).Select(sp => sp.localizedDescription).FirstOrDefault();
             //   return shopProducts.First(cond => String.Equals(cond.productName, product.ToString())).localizedDescription;
            }
            else
            {
                Debug.LogError("Not Initialized -> Call IAPManager.Instance.InitializeIAPManager() before anything else");
                return "-";
            }
        }


        /// <summary>
        /// Get title from the store
        /// </summary>
        /// <param name="product">store product</param>
        /// <returns></returns>
        public string GetLocalizedTitle(int assetID)
        {
            if (IsInitialized())
            {
                return shopProducts.Where(sp => sp.assetID == assetID).Select(sp => sp.LocalizedTitle).FirstOrDefault();
               // return shopProducts.First(cond => String.Equals(cond.productName, product.ToString())).LocalizedTitle;
            }
            else
            {
                Debug.LogError("Not Initialized -> Call IAPManager.Instance.InitializeIAPManager() before anything else");
                return "-";
            }
        }


        /// <summary>
        /// Gets the status of the product
        /// </summary>
        /// <param name="product"></param>
        /// <returns>true if the product was already bought</returns>
        public bool IsActive(int assetID)
        {
            if (IsInitialized())
            {
                return shopProducts.Where(sp => sp.assetID == assetID).Select(sp => sp.Active).FirstOrDefault();
               // return shopProducts.First(cond => String.Equals(cond.productName, product.ToString())).Active;
            }
            else
            {
                Debug.LogError("Not Initialized -> Call IAPManager.Instance.InitializeIAPManager() before anything else");
                return false;
            }
        }


        /// <summary>
        /// Get additional info for subscription
        /// </summary>
        /// <param name="product">the subscription product</param>
        /// <returns>all infos available for the subscription</returns>
        public SubscriptionInfo GetSubscriptionInfo(int assetID)
        {
            if (IsInitialized())
            {
                return shopProducts.Where(sp => sp.assetID == assetID).Select(sp => sp.subscriptionInfo).FirstOrDefault();
               // return shopProducts.First(cond => String.Equals(cond.productName, product.ToString())).subscriptionInfo;
            }
            else
            {
                Debug.LogError("Not Initialized -> Call IAPManager.Instance.InitializeIAPManager() before anything else");
                return null;
            }
        }


        /// <summary>
        /// Converts a given name into enum member 
        /// </summary>
        /// <param name="name">string to convert</param>
        /// <returns>an enum member</returns>
        // public ShopProductNames ConvertNameToShopProduct(string name)
        // {
        //     return (ShopProductNames)Enum.Parse(typeof(ShopProductNames), name);
        // }
        public string ConvertNameToShopProduct(string name)
        {
            return name;
        }

        /// <summary>
        /// initializes the buy product process
        /// </summary>
        /// <param name="productId"></param>
        private void BuyProductID(string productID)
        {
            if (debug)
            {
                Debug.Log(this + "购买的商品id（非assetID）为 " + productID);//Buy product with id:
                ScreenWriter.Write(this + "购买的商品id（非assetID）为 " + productID);
            }

            if (IsInitialized())
            {
                UnityEngine.Purchasing.Product product = m_StoreController.products.WithID(productID);
                if (product != null && product.availableToPurchase)
                {
                    m_StoreController.InitiatePurchase(product);
                }
                else
                {
                    if (debug)
                    {
                        Debug.Log(this + "BuyProductID: FAIL. Not purchasing product, either is not found or is not available for purchase");
                        ScreenWriter.Write(this + "BuyProductID: FAIL. Not purchasing product, either is not found or is not available for purchase");
                    }

                    if (OnCompleteMethod != null)
                    {
                        OnCompleteMethod(_Common.Exchange.IAPOperationStatus.Fail, "Not purchasing product, either is not found or is not available for purchase", null);
                    }
                }
            }
            else
            {
                if (debug)
                {
                    Debug.Log(this + "BuyProductID FAIL. Store not initialized.");
                    ScreenWriter.Write(this + "BuyProductID FAIL. Store not initialized.");
                }

                if (OnCompleteMethod != null)
                {
                    OnCompleteMethod(_Common.Exchange.IAPOperationStatus.Fail, "Store not initialized.", null);
                }
            }
        }


        /// <summary>
        /// Initializes Unity IAP
        /// </summary>
        private void InitializePurchasing()
        {
            if (IsInitialized())
            {
                OnInitComplete(_Common.Exchange.IAPOperationStatus.Success, "Already initialized", null);
                return;
            }

            builder = ConfigurationBuilder.Instance(StandardPurchasingModule.Instance());

            for (int i = 0; i < shopProducts.Count; i++)
            {
                builder.AddProduct(shopProducts[i].GetStoreID(), shopProducts[i].GetProductType());
            }

            if (debug)
            {
                Debug.Log("InitializePurchasing");
                ScreenWriter.Write("InitializePurchasing");
            }
            UnityPurchasing.Initialize(this, builder);
        }


        /// <summary>
        /// IStoreListener event handler called after initialization is done
        /// </summary>
        /// <param name="controller"></param>
        /// <param name="extensions"></param>
        public void OnInitialized(IStoreController controller, IExtensionProvider extensions)
        {
            if (debug)
            {
                Debug.Log("OnInitialized");
                ScreenWriter.Write("OnInitialized");
            }
            m_StoreController = controller;
            m_StoreExtensionProvider = extensions;

            StartCoroutine(InitializeProducts());
        }

        IEnumerator InitializeProducts()
        {
            yield return new WaitForSeconds(1);
            for (int i = 0; i < shopProducts.Count; i++)
            {
                UnityEngine.Purchasing.Product product = m_StoreController.products.WithID(shopProducts[i].GetStoreID());

                if (debug)
                {
                    Debug.Log(this + product.metadata.localizedTitle + " is available " + product.availableToPurchase);
                    ScreenWriter.Write(this + product.metadata.localizedTitle + " is available " + product.availableToPurchase);
                }

                if (shopProducts[i].productType == _Common.Exchange.ProductType.Subscription)
                {
                    if (product != null && product.hasReceipt)
                    {
                        IAPSecurityException exception;
                        if (ReceiptIsValid(shopProducts[i].productName, product.receipt, out exception))
                        {
                            shopProducts[i].Active = true;
                            string introJson = null;
                            SubscriptionManager p = new SubscriptionManager(product, introJson);
                            //shopProducts[i].subscriptionInfo = p.getSubscriptionInfo();
                            shopProducts[i].subscriptionInfo = p.getSubscriptionInfo();
                        }
                    }
                }

                if (shopProducts[i].productType == _Common.Exchange.ProductType.NonConsumable)
                {
                    if (product != null && product.hasReceipt)
                    {
                        IAPSecurityException exception;
                        if (ReceiptIsValid(shopProducts[i].productName, product.receipt, out exception))
                        {
                            shopProducts[i].Active = true;
                        }
                    }
                }

                if (product != null && product.availableToPurchase)
                {
                    shopProducts[i].localizedPriceString = product.metadata.localizedPriceString;
                    shopProducts[i].price = System.Decimal.ToInt32(product.metadata.localizedPrice);
                    shopProducts[i].isoCurrencyCode = product.metadata.isoCurrencyCode;
                    shopProducts[i].localizedDescription = product.metadata.localizedDescription;
                    shopProducts[i].LocalizedTitle = product.metadata.localizedTitle;
                }
            }
            OnInitComplete(_Common.Exchange.IAPOperationStatus.Success, "Success", shopProducts);
        }

    
        /// <summary>
        /// IStoreListener event handler called when initialization fails 
        /// </summary>
        /// <param name="error"></param>
        public void OnInitializeFailed(InitializationFailureReason error) {
            if (debug)
            {
                Debug.Log("OnInitializeFailed");
                ScreenWriter.Write("OnInitializeFailed");
            }
            OnInitComplete(_Common.Exchange.IAPOperationStatus.Fail, error.ToString(), null);
        }

 
        public void OnInitializeFailed(InitializationFailureReason error, string message) {
            if (debug)
            {
                // Debug.Log("OnInitializeFailed");
                Debug.Log(error.ToString()+message);
                // ScreenWriter.Write("OnInitializeFailed");
                ScreenWriter.Write(error.ToString()+message);
            }
            OnInitComplete(_Common.Exchange.IAPOperationStatus.Fail, error.ToString(), null);
        }


        /// <summary>
        /// IStoreListener event  handler called when a purchase fails
        /// </summary>
        /// <param name="product"></param>
        /// <param name="reason"></param>
        public void OnPurchaseFailed(UnityEngine.Purchasing.Product product, PurchaseFailureReason reason)
        {
            if (debug)
            {
                Debug.Log(this + "Buy Product failed for " + product.metadata.localizedTitle + " Failed. Reason: " + reason);
                ScreenWriter.Write(this + "Buy Product failed for " + product.metadata.localizedTitle + " Failed. Reason: " + reason);
            }

            if (OnCompleteMethod != null)
            {
                OnCompleteMethod(_Common.Exchange.IAPOperationStatus.Fail, product.metadata.localizedTitle + " Failed. Reason: " + reason, null);
            }
        }


        /// <summary>
        /// IStoreListener event handler called when a purchase is done
        /// </summary>
        /// <param name="e"></param>
        /// <returns></returns>
        public PurchaseProcessingResult ProcessPurchase(PurchaseEventArgs e)
        {
            if (debug)
            {
                Debug.Log(this + "Product bought " + e.purchasedProduct.definition.id);
                ScreenWriter.Write(this + "Product bought " + e.purchasedProduct.definition.id);
            }

            for (int i = 0; i < shopProducts.Count; i++)
            {
                if (String.Equals(e.purchasedProduct.definition.id, shopProducts[i].GetStoreID(), StringComparison.Ordinal))
                {
                    IAPSecurityException exception;
                    bool validPurchase = ReceiptIsValid(shopProducts[i].productName, e.purchasedProduct.receipt, out exception);
                    if (validPurchase)
                    {
                        if (shopProducts[i].productType == _Common.Exchange.ProductType.Subscription || shopProducts[i].productType == _Common.Exchange.ProductType.NonConsumable)
                        {
                            shopProducts[i].Active = true;
                        }
                        if (OnCompleteMethod != null)
                        {
                            OnCompleteMethod(_Common.Exchange.IAPOperationStatus.Success, "Purchase Successful", shopProducts[i]);
                        }
                    }
                    else
                    {
                        if (OnCompleteMethod != null)
                        {
                            OnCompleteMethod(_Common.Exchange.IAPOperationStatus.Fail, "Invalid Receipt " + exception.Message + exception.Data, null);
                        }
                    }
                    break;
                }
            }
            return PurchaseProcessingResult.Complete;
        }

        /// <summary>
        /// Receipt validation method
        /// </summary>
        /// <param name="productName"></param>
        /// <param name="receipt"></param>
        /// <param name="exception"></param>
        /// <returns>true if receipt is valid</returns>
        bool ReceiptIsValid(string productName, string receipt, out IAPSecurityException exception)
        {
            exception = null;
            bool validPurchase = true;
#if GleyUseValidation
#if UNITY_ANDROID || UNITY_IOS || UNITY_STANDALONE_OSX
    
        CrossPlatformValidator validator = new CrossPlatformValidator(GooglePlayTangle.Data(), AppleTangle.Data(), Application.identifier);

        try
        {
            validator.Validate(receipt);
            if (debug)
            {
                Debug.Log(this + " Receipt is valid for " + productName);
                ScreenWriter.Write(this + " Receipt is valid for " + productName);
            }
        }
        catch (IAPSecurityException ex)
        {
            exception = ex;
            if (debug)
            {
                Debug.Log(this + " Receipt is NOT valid for " + productName);
                ScreenWriter.Write(this + " Receipt is NOT valid for " + productName);

            }
            validPurchase = false;
        }
#endif
#endif
            return validPurchase;
        }
    }


}
#else

public class IAPManager
{
    public bool debug;
    public bool DebugMode => debug;
    private static IAPManager instance;
    public static IAPManager Instance
    {
        get
        {
            if (instance == null)
            {
                instance = new IAPManager();
            }
            return instance;
        }
    }

    public bool IsInitialized()
    {
        return false;
    }

    public void InitializeIAPManager(UnityAction<EasyIAP_new.Scripts.IAPOperationStatus, string, List<StoreProcut_ID>> InitComplete)
    {

    }

    public void BuyProduct(int assetID, UnityAction<EasyIAP_new.Scripts.IAPOperationStatus, string, StoreProcut_ID> OnCompleteMethod)
    {

    }

    public void RestorePurchases(UnityAction<EasyIAP_new.Scripts.IAPOperationStatus, string, StoreProcut_ID> OnCompleteMethod)
    {

    }

    public void RestorePurchases(UnityAction<EasyIAP_new.Scripts. IAPOperationStatus, string, StoreProcut_ID> OnCompleteMethod, UnityAction RestoreDone)
    {
    }
    public int GetValue(int assetID)
    {
        return 0;
    }

    public string GetLocalizedPriceString(int assetID)
    {
        return "";
    }

    public int ConvertAssetIDToAssetID(int assetID) {
   // public int ConvertNameToShopProduct(int assetID) {
   return 0;
    }

    public bool IsActive(int assetID)
    {
        return false;
    }

    internal string GetLocalizedDescription(int assetID)
    {
        return "";
    }

    internal string GetLocalizedTitle(int assetID)
    {
        return "";
    }

    internal string GetIsoCurrencyCode(int assetID)
    {
        return "";
    }

    internal SubscriptionInfo GetSubscriptionInfo(int assetID)
    {
        return null;
    }
}
#endif
