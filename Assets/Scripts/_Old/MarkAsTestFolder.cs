
using UnityEngine;
using UnityEditor;
//using UnityEngine.AddressableAssets;

public class MarkAsTestFolder : MonoBehaviour
{
    public string folderPath;
    public string label = "StressTest";
    public string group = "DefaultGroup";

    [MenuItem("Tools/Mark Folder Assets as StressTests")]
    public static void MarkAssets()
    {
        MarkAsTestFolder marker = new MarkAsTestFolder();
        marker.MarkAssetsInternal();
    }

    private void MarkAssetsInternal()
    {
        //string[] assetPaths = AssetDatabase.GetAssetPathsFromAssetBundleAndAssetNames(folderPath, new string[] { });

        //foreach (string assetPath in assetPaths)
        //{
        //    if (AssetDatabase.GetMainAssetTypeAtPath(assetPath) == typeof(StressTest)) // Adjust type as needed
        //    {
        //        AssetReference assetReference = new AssetReference();
        //        assetReference.assetReference = AssetDatabase.LoadAssetAtPath<StressTest>(assetPath);
        //        assetReference.SetLabel(label);
        //        assetReference.SetGroup(group);
        //        AddressableAssetSettings.AddAsset(assetReference);
        //    }
        //}
    }
}
