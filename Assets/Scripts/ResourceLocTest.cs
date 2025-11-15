using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceLocations;

public class ResourceLocTest : MonoBehaviour
{
    private List<Sprite> allIconImages = new List<Sprite>();

    private IEnumerator LoadAllIconSprites()
    {
        List<string> keys = new List<string>{"ui","icon"};
        AsyncOperationHandle<IList<IResourceLocation>> locationHandle
            = Addressables.LoadResourceLocationsAsync(keys);

        yield return locationHandle;

        IList<IResourceLocation> locations = locationHandle.Result;

        foreach(var location in locations)
        {
            if(location.ResourceType == typeof(Sprite))
            {
                AsyncOperationHandle<Sprite> loadHandle = Addressables.LoadAssetAsync<Sprite>(location);
                yield return loadHandle;
                allIconImages.Add(loadHandle.Result);
            }
        }
    }
}