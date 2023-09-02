#if GleyIAPiOS || GleyIAPGooglePlay || GleyIAPAmazon || GleyIAPMacOS || GleyIAPWindows
#define GleyIAPEnabled
#endif
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using _Common.IAP_Replace_AssetID;
using CommonHandler;
using EasyIAP_new.Scripts;
using Editor.Common;
using Editor.Common.GameService;
using UnityEditor;
using UnityEngine;

namespace Editor.EasyIAP_new
{
    public class IAPSettingsWindowNew : EditorWindow
    {
        private const string FOLDER_NAME = "EasyIAP_new";
      //  private const string PARENT_FOLDER = "GleyPlugins";
        private const string PARENT_FOLDER = "Runtime";
       
        private static string rootFolder;
        private static string rootWithoutAssets;

        private List<StoreProcut_ID> localShopProducts;
        private IAPSettings_New iapSettings;
        private GUIStyle labelStyle;
        private Color labelColor;
        private Vector2 scrollPosition;
        private string errorText = "";
        private bool useForGooglePlay;
        private bool useForAmazon;
        private bool useForIos;
        private bool useForMac;
        private bool useForWindows;
        private bool debug;
        private bool useReceiptValidation;
        private bool usePlaymaker;
        private bool useBolt;
        private bool useGameFlow;


        [MenuItem(EditorPath.IAP_MENU_NEW, false, 30)]
        private static void Init()
        {
            if (!LoadRootFolder())
                return;
            string path = $"{rootFolder}/Scripts/Version.txt";

            StreamReader reader = new StreamReader(path);
            string longVersion = JsonUtility.FromJson<AssetVersion>(reader.ReadToEnd()).longVersion;

            // Get existing open window or if none, make a new one:
            IAPSettingsWindowNew window = (IAPSettingsWindowNew)GetWindow(typeof(IAPSettingsWindowNew));
            window.titleContent = new GUIContent("Easy IAP - v." + longVersion);
            window.minSize = new Vector2(520, 520);
            window.Show();
        }

        static bool LoadRootFolder()
        {
            rootFolder = EditorUtilities.FindFolder(FOLDER_NAME, PARENT_FOLDER);
            if (rootFolder == null)
            {
                Debug.LogError($"Folder Not Found:'{PARENT_FOLDER}/{FOLDER_NAME}'");
                return false;
            }
            rootWithoutAssets = rootFolder.Substring(7, rootFolder.Length - 7);
            return true;
        }


        private void OnEnable()
        {
            if (!LoadRootFolder())
                return;

            try
            {
                labelStyle = new GUIStyle(EditorStyles.label);
            }
            catch { }

            iapSettings = Resources.Load<IAPSettings_New>("IAPData");
            if (iapSettings == null)
            {
                CreateIAPSettings();
                iapSettings = Resources.Load<IAPSettings_New>("IAPData");
            }

            debug = iapSettings.debug;
            useReceiptValidation = iapSettings.useReceiptValidation;
            usePlaymaker = iapSettings.usePlaymaker;
            useBolt = iapSettings.useBolt;
            useGameFlow = iapSettings.useGameFlow;
            useForGooglePlay = iapSettings.useForGooglePlay;
            useForAmazon = iapSettings.useForAmazon;
            useForIos = iapSettings.useForIos;
            useForMac = iapSettings.useForMac;
            useForWindows = iapSettings.useForWindows;

            localShopProducts = new List<StoreProcut_ID>();
            for (int i = 0; i < iapSettings.shopProducts.Count; i++)
            {
                localShopProducts.Add(iapSettings.shopProducts[i]);
            }
        }


        private void SaveSettings()
        {
            if (useForGooglePlay)
            {
                PreprocessorDirective.AddToPlatform(Constants.GleyIAPGooglePlay, false, BuildTargetGroup.Android);
#if GleyIAPEnabled
                UnityEditor.Purchasing.UnityPurchasingEditor.TargetAndroidStore(UnityEngine.Purchasing.AppStore.GooglePlay);
#endif
            }
            else
            {
                PreprocessorDirective.AddToPlatform(Constants.GleyIAPGooglePlay, true, BuildTargetGroup.Android);
            }

            if (useForAmazon)
            {
                PreprocessorDirective.AddToPlatform(Constants.GleyIAPAmazon, false, BuildTargetGroup.Android);
#if GleyIAPEnabled
                UnityEditor.Purchasing.UnityPurchasingEditor.TargetAndroidStore(UnityEngine.Purchasing.AppStore.AmazonAppStore);
#endif
            }
            else
            {
                PreprocessorDirective.AddToPlatform(Constants.GleyIAPAmazon, true, BuildTargetGroup.Android);
            }

            if (useForIos)
            {
                PreprocessorDirective.AddToPlatform(Constants.GleyIAPiOS, false, BuildTargetGroup.iOS);
            }
            else
            {
                PreprocessorDirective.AddToPlatform(Constants.GleyIAPiOS, true, BuildTargetGroup.iOS);
            }

            if (useForMac)
            {
                PreprocessorDirective.AddToPlatform(Constants.GleyIAPMacOS, false, BuildTargetGroup.Standalone);
            }
            else
            {
                PreprocessorDirective.AddToPlatform(Constants.GleyIAPMacOS, true, BuildTargetGroup.Standalone);
            }

            if (useForWindows)
            {
                PreprocessorDirective.AddToPlatform(Constants.GleyIAPWindows, false, BuildTargetGroup.WSA);
            }
            else
            {
                PreprocessorDirective.AddToPlatform(Constants.GleyIAPWindows, true, BuildTargetGroup.WSA);
            }


            if (useReceiptValidation)
            {
                PreprocessorDirective.AddToPlatform(Constants.GleyUseValidation, false, BuildTargetGroup.Android);
                PreprocessorDirective.AddToPlatform(Constants.GleyUseValidation, false, BuildTargetGroup.iOS);
            }
            else
            {
                PreprocessorDirective.AddToPlatform(Constants.GleyUseValidation, true, BuildTargetGroup.Android);
                PreprocessorDirective.AddToPlatform(Constants.GleyUseValidation, true, BuildTargetGroup.iOS);
            }

            if (usePlaymaker)
            {
                PreprocessorDirective.AddToCurrent(Constants.USE_PLAYMAKER_SUPPORT, false);
            }
            else
            {
                PreprocessorDirective.AddToCurrent(Constants.USE_PLAYMAKER_SUPPORT, true);
            }

            if (useBolt)
            {
                PreprocessorDirective.AddToCurrent(Constants.USE_BOLT_SUPPORT, false);
            }
            else
            {
                PreprocessorDirective.AddToCurrent(Constants.USE_BOLT_SUPPORT, true);
            }

            if (useGameFlow)
            {
                PreprocessorDirective.AddToCurrent(Constants.USE_GAMEFLOW_SUPPORT, false);
            }
            else
            {
                PreprocessorDirective.AddToCurrent(Constants.USE_GAMEFLOW_SUPPORT, true);
            }

            iapSettings.debug = debug;
            iapSettings.useReceiptValidation = useReceiptValidation;
            iapSettings.usePlaymaker = usePlaymaker;
            iapSettings.useBolt = useBolt;
            iapSettings.useGameFlow = useGameFlow;
            iapSettings.useForGooglePlay = useForGooglePlay;
            iapSettings.useForIos = useForIos;
            iapSettings.useForAmazon = useForAmazon;
            iapSettings.useForMac = useForMac;
            iapSettings.useForWindows = useForWindows;

            iapSettings.shopProducts = new List<StoreProcut_ID>();
            for (int i = 0; i < localShopProducts.Count; i++)
            {
                iapSettings.shopProducts.Add(localShopProducts[i]);
            }

            //CreateEnumFile();

            EditorUtility.SetDirty(iapSettings);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }

        private void OnGUI()
        {
            scrollPosition = GUILayout.BeginScrollView(scrollPosition, false, false, GUILayout.Width(position.width), GUILayout.Height(position.height));
            GUILayout.Label("Before setting up the plugin enable In-App Purchasing from Unity Services");
            EditorGUILayout.Space();
          
            debug = EditorGUILayout.Toggle("Debug", debug);
            useReceiptValidation = EditorGUILayout.Toggle("Use Receipt Validation", useReceiptValidation);
            
            if (useReceiptValidation)
            {
                GUILayout.Label("Go to Window > Unity IAP > IAP Receipt Validation Obfuscator,\nand paste your GooglePlay public key and click Obfuscate.");
            }
            GUILayout.Label("Enable Visual Scripting Tool:", EditorStyles.boldLabel);
            usePlaymaker = EditorGUILayout.Toggle("Playmaker Support", usePlaymaker);
            useBolt = EditorGUILayout.Toggle("Bolt Support", useBolt);
            useGameFlow = EditorGUILayout.Toggle("Game Flow Support", useGameFlow);
            EditorGUILayout.Space();
            GUILayout.Label("Select your platforms:", EditorStyles.boldLabel);
            useForGooglePlay = EditorGUILayout.Toggle("Google Play", useForGooglePlay);
           
            if (useForGooglePlay == true)
            {
                useForAmazon = false;
            }
            useForAmazon = EditorGUILayout.Toggle("Amazon", useForAmazon);
            if (useForAmazon)
            {
                useForGooglePlay = false;
            }
            useForIos = EditorGUILayout.Toggle("iOS", useForIos);
            useForMac = EditorGUILayout.Toggle("MacOS", useForMac);
            useForWindows = EditorGUILayout.Toggle("Windows Store", useForWindows);
            EditorGUILayout.Space();

            if (GUILayout.Button("Import Unity IAP SDK"))
            {
                ImportRequiredPackages.ImportPackage("com.unity.purchasing", CompleteMethod);
            }
            EditorGUILayout.Space();

            if (useForGooglePlay || useForIos || useForAmazon || useForMac || useForWindows)
            {
                GUILayout.Label("In App Products Setup", EditorStyles.boldLabel);

                for (int i = 0; i < localShopProducts.Count; i++)
                {
                    EditorGUILayout.BeginVertical();
                    labelStyle.alignment = TextAnchor.MiddleCenter;
                    labelStyle.normal.textColor = Color.black;
                    GUILayout.Label(localShopProducts[i].productName, labelStyle);
                    localShopProducts[i].productName = EditorGUILayout.TextField("Product Name:", localShopProducts[i].productName);
                    localShopProducts[i].productName = Regex.Replace(localShopProducts[i].productName, @"^[\d-]*\s*", "");
                    localShopProducts[i].productName = localShopProducts[i].productName.Replace(" ", "");
                    localShopProducts[i].productName = localShopProducts[i].productName.Trim();
                   
                    localShopProducts[i].assetID = EditorGUILayout.IntField("AssetID:", localShopProducts[i].assetID);
                    
                    localShopProducts[i].productType = (global::EasyIAP_new.Scripts.ProductType)EditorGUILayout.EnumPopup("Product Type:", localShopProducts[i].productType);
                    
                    localShopProducts[i].value = EditorGUILayout.IntField("Reward Value:", localShopProducts[i].value);

                    if (useForGooglePlay)
                    {
                        localShopProducts[i].idGooglePlay = EditorGUILayout.TextField("Google Play ID:", localShopProducts[i].idGooglePlay);
                    }

                    if (useForAmazon)
                    {
                        localShopProducts[i].idAmazon = EditorGUILayout.TextField("Amazon SKU:", localShopProducts[i].idAmazon);
                    }

                    if (useForIos)
                    {
                        localShopProducts[i].idIOS = EditorGUILayout.TextField("App Store (iOS) ID:", localShopProducts[i].idIOS);
                    }

                    if (useForMac)
                    {
                        localShopProducts[i].idMac = EditorGUILayout.TextField("Mac Store ID:", localShopProducts[i].idMac);
                    }

                    if (useForWindows)
                    {
                        localShopProducts[i].idWindows = EditorGUILayout.TextField("Windows Store ID:", localShopProducts[i].idWindows);
                    }

                    if (GUILayout.Button("Remove Product"))
                    {
                        localShopProducts.RemoveAt(i);
                    }

                    EditorGUILayout.Space();
                    EditorGUILayout.Space();
                    EditorGUILayout.EndVertical();
                }
                EditorGUILayout.Space();

                if (GUILayout.Button("Add new product"))
                {
                    localShopProducts.Add(new StoreProcut_ID());
                }
            }

            labelStyle.normal.textColor = labelColor;
            GUILayout.Label(errorText, labelStyle);
            if (GUILayout.Button("Save"))
            {
                if (CheckForNull() == false)
                {
                    SaveSettings();
                    labelColor = Color.black;
                    errorText = "Save Success";
                }
            }

            GUILayout.EndScrollView();
        }

        private void CompleteMethod(string message)
        {
            Debug.Log(message);
        }

        private bool CheckForNull()
        {
            for (int i = 0; i < localShopProducts.Count; i++)
            {
                if (String.IsNullOrEmpty(localShopProducts[i].productName))
                {
                    labelColor = Color.red;
                    errorText = "Product name cannot be empty! Please fill all of them";
                    return true;
                }

                if (useForGooglePlay)
                {
                    if (String.IsNullOrEmpty(localShopProducts[i].idGooglePlay))
                    {
                        labelColor = Color.red;
                        errorText = "Google Play ID cannot be empty! Please fill all of them";
                        return true;
                    }
                }

                if (useForAmazon)
                {
                    if (String.IsNullOrEmpty(localShopProducts[i].idAmazon))
                    {
                        labelColor = Color.red;
                        errorText = "Amazon SKU cannot be empty! Please fill all of them";
                        return true;
                    }
                }

                if (useForIos)
                {
                    if (String.IsNullOrEmpty(localShopProducts[i].idIOS))
                    {
                        labelColor = Color.red;
                        errorText = "App Store ID cannot be empty! Please fill all of them";
                        return true;
                    }
                }

                if (useForMac)
                {
                    if (String.IsNullOrEmpty(localShopProducts[i].idMac))
                    {
                        labelColor = Color.red;
                        errorText = "Mac Store ID cannot be empty! Please fill all of them";
                        return true;
                    }
                }

                if (useForWindows)
                {
                    if (String.IsNullOrEmpty(localShopProducts[i].idWindows))
                    {
                        labelColor = Color.red;
                        errorText = "Windows Store ID cannot be empty! Please fill all of them";
                        return true;
                    }
                }
            }
            return false;
        }


        private void CreateIAPSettings()
        {
           // Debug.Log(rootFolder);
            IAPSettings_New asset = CreateInstance<IAPSettings_New>();
            EditorUtilities.CreateFolder($"{rootFolder}/Resources");
            AssetDatabase.CreateAsset(asset, $"{rootFolder}/Resources/IAPData.asset");
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }

        // private void CreateEnumFile()
        // {
        //     string text =
        //     "public enum ShopProductNames\n" +
        //     "{\n";
        //     for (int i = 0; i < localShopProducts.Count; i++)
        //     {
        //         text += localShopProducts[i].productName + ",\n";
        //     }
        //     text += "}";
        //     //File.WriteAllText(Application.dataPath + $"/{rootWithoutAssets}/Scripts/ShopProductNames.cs", text);
        //     File.WriteAllText(Application.dataPath + "ShopProductNames.cs", text);
        // }
    }
}