namespace GleyEasyIAP
{
    using UnityEditor;

    [CustomEditor(typeof(IAPSettings))]
    public class IAPSettingsEditor : Editor
    {
        //hide settings in inspector
        public override void OnInspectorGUI()
        {
            //base.OnInspectorGUI();
        }
    }
}
