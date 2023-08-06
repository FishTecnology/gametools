using System.Collections.Generic;
using EasyIAP_new.Scripts;
using UnityEngine;

namespace _Common.IAP_Replace_AssetID
{
    public class IAPSettings_New:ScriptableObject
    {
        public bool debug;
        public bool useReceiptValidation;
        public bool usePlaymaker;
        public bool useBolt;
        public bool useGameFlow;
        public bool useForGooglePlay;
        public bool useForAmazon;
        public bool useForIos;
        public bool useForMac;
        public bool useForWindows;
        public List<StoreProcut_ID> shopProducts = new List<StoreProcut_ID>();
    }
}