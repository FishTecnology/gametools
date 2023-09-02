using GleyEasyIAP;
using UnityEditor;

namespace Editor.EasyIAP
{
    [CustomEditor(typeof(IAPSettings))]
    public class IAPSettingsEditor : UnityEditor.Editor
    {
        //hide settings in inspector
        public override void OnInspectorGUI()
        {
            //base.OnInspectorGUI();
        }
    }
}
