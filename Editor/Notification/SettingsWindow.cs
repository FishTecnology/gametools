using System.IO;
using CommonHandler;

using Gley.Common;
using GleyPushNotifications;
using UnityEditor;
using UnityEngine;
using Constants = Gley.Common.Constants;


namespace Editor.Notification
{
    public class SettingsWindow : EditorWindow
    {
        private const string FOLDER_NAME = "Notifications";
        private const string PARENT_FOLDER = "Runtime/Tools";
        private static string rootFolder;

        private Vector2 scrollPosition = Vector2.zero;
        NotificationSettings notificationSettongs;

        string info = "This asset requires Mobile Notifications by Unity \n" +
            "Go to Window -> Package Manager and install Mobile Notifications";
        private bool useForAndroid;
        private bool useForIos;
        private string additionalSettings = "To setup notification images open:\n" +
            "Edit -> Project Settings -> Mobile Notifications";

        private bool usePlaymaker;
        private bool useBolt;
        private bool useGameflow;

        [MenuItem(EditorPath.NT_MENU, false, 70)]
        private static void Init()
        {
            if (!LoadRootFolder())
                return;

            string path = $"{rootFolder}/Scripts/Version.txt";

            StreamReader reader = new StreamReader(path);
            string longVersion = JsonUtility.FromJson<AssetVersion>(reader.ReadToEnd()).longVersion;

            SettingsWindow window = (SettingsWindow)GetWindow(typeof(SettingsWindow));
            window.titleContent = new GUIContent("Notifications - v." + longVersion);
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
            return true;
        }


        private void OnEnable()
        {
            if (!LoadRootFolder())
                return;

            notificationSettongs = Resources.Load<NotificationSettings>("NotificationSettingsData");
            if (notificationSettongs == null)
            {
                CreateNotificationSettings();
                notificationSettongs = Resources.Load<NotificationSettings>("NotificationSettingsData");
            }

            useForAndroid = notificationSettongs.useForAndroid;
            useForIos = notificationSettongs.useForIos;
            usePlaymaker = notificationSettongs.usePlaymaker;
            useBolt = notificationSettongs.useBolt;
            useGameflow = notificationSettongs.useGameflow;
        }

        private void SaveSettings()
        {
            SetPreprocessorDirectives();
            if (useForAndroid)
            {
                PreprocessorDirective.AddToPlatform(Constants.EnableNotificationsAndroid, false, BuildTargetGroup.Android);
            }
            else
            {
                PreprocessorDirective.AddToPlatform(Constants.EnableNotificationsAndroid, true, BuildTargetGroup.Android);
            }
            if (useForIos)
            {
                PreprocessorDirective.AddToPlatform(Constants.EnableNotificationsIos, false, BuildTargetGroup.iOS);
            }
            else
            {
                PreprocessorDirective.AddToPlatform(Constants.EnableNotificationsIos, true, BuildTargetGroup.iOS);
            }

            notificationSettongs.useForAndroid = useForAndroid;
            notificationSettongs.useForIos = useForIos;
            notificationSettongs.usePlaymaker = usePlaymaker;
            notificationSettongs.useBolt = useBolt;
            notificationSettongs.useGameflow = useGameflow;

            EditorUtility.SetDirty(notificationSettongs);
        }

        private void OnGUI()
        {
            EditorStyles.label.wordWrap = true;
            scrollPosition = GUILayout.BeginScrollView(scrollPosition, false, false, GUILayout.Width(position.width), GUILayout.Height(position.height));

            GUILayout.Label("Enable visual scripting tool support:", EditorStyles.boldLabel);
            EditorGUILayout.Space();
            usePlaymaker = EditorGUILayout.Toggle("Playmaker Support", usePlaymaker);
            useBolt = EditorGUILayout.Toggle("Bolt Support", useBolt);
            useGameflow = EditorGUILayout.Toggle("Game Flow Support", useGameflow);
            EditorGUILayout.Space();

            GUILayout.Label("Select your platforms:", EditorStyles.boldLabel);
            useForAndroid = EditorGUILayout.Toggle("Android", useForAndroid);
            useForIos = EditorGUILayout.Toggle("iOS", useForIos);
            EditorGUILayout.Space();


            EditorGUILayout.LabelField(info);
            if (GUILayout.Button("Install Mobile Notifications by Unity"))
            {
                ImportRequiredPackages.ImportPackage("com.unity.mobile.notifications", CompleteMethod);
            }
            EditorGUILayout.Space();
            EditorGUILayout.LabelField(additionalSettings);
            if (GUILayout.Button("Open Mobile Notification Settings"))
            {
                SettingsService.OpenProjectSettings("Project/Mobile Notifications");
            }
            EditorGUILayout.Space();
            if (GUILayout.Button("Save"))
            {
                SaveSettings();
            }


            GUILayout.EndScrollView();
        }

        private void CompleteMethod(string message)
        {
            Debug.Log(message);
        }

        private void SetPreprocessorDirectives()
        {
            if (usePlaymaker)
            {
                PreprocessorDirective.AddToPlatform(GleyPushNotifications.Constants.USE_PLAYMAKER_SUPPORT, false, BuildTargetGroup.Android);
                PreprocessorDirective.AddToPlatform(GleyPushNotifications.Constants.USE_PLAYMAKER_SUPPORT, false, BuildTargetGroup.iOS);
            }
            else
            {
                PreprocessorDirective.AddToPlatform(GleyPushNotifications.Constants.USE_PLAYMAKER_SUPPORT, true, BuildTargetGroup.Android);
                PreprocessorDirective.AddToPlatform(GleyPushNotifications.Constants.USE_PLAYMAKER_SUPPORT, true, BuildTargetGroup.iOS);
            }

            if (useBolt)
            {
                PreprocessorDirective.AddToPlatform(GleyPushNotifications.Constants.USE_BOLT_SUPPORT, false, BuildTargetGroup.Android);
                PreprocessorDirective.AddToPlatform(GleyPushNotifications.Constants.USE_BOLT_SUPPORT, false, BuildTargetGroup.iOS);
            }
            else
            {
                PreprocessorDirective.AddToPlatform(GleyPushNotifications.Constants.USE_BOLT_SUPPORT, true, BuildTargetGroup.Android);
                PreprocessorDirective.AddToPlatform(GleyPushNotifications.Constants.USE_BOLT_SUPPORT, true, BuildTargetGroup.iOS);
            }

            if (useGameflow)
            {
                PreprocessorDirective.AddToPlatform(GleyPushNotifications.Constants.USE_GAMEFLOW_SUPPORT, false, BuildTargetGroup.Android);
                PreprocessorDirective.AddToPlatform(GleyPushNotifications.Constants.USE_GAMEFLOW_SUPPORT, false, BuildTargetGroup.iOS);
            }
            else
            {
                PreprocessorDirective.AddToPlatform(GleyPushNotifications.Constants.USE_GAMEFLOW_SUPPORT, true, BuildTargetGroup.Android);
                PreprocessorDirective.AddToPlatform(GleyPushNotifications.Constants.USE_GAMEFLOW_SUPPORT, true, BuildTargetGroup.iOS);
            }
        }

        private void CreateNotificationSettings()
        {
            NotificationSettings asset = CreateInstance<NotificationSettings>();
            EditorUtilities.CreateFolder($"{rootFolder}/Resources");

            AssetDatabase.CreateAsset(asset, $"{rootFolder}/Resources/NotificationSettingsData.asset");
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }
    }
}