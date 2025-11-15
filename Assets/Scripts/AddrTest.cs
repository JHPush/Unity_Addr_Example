using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;


public class AddrTest : MonoBehaviour
{
    public AssetReference weaponPrefabRef;

    void Start()
    {
        StartCoroutine(PlayerMainMusinRoutine());
        PlayMusic();
    }
    IEnumerator PlayerMainMusinRoutine()
    {
        AsyncOperationHandle<AudioClip> operationHandle = Addressables.LoadAssetAsync<AudioClip>("main_music");
        yield return operationHandle;

        AudioClip musicClip = operationHandle.Result;
    }

    private void PlayMusic()
    {
        AsyncOperationHandle<AudioClip> operationHandle = Addressables.LoadAssetAsync<AudioClip>("main_music");
        operationHandle.Completed += (handle) =>
        {
            AudioClip music = handle.Result;
        };
    }

    private IEnumerator LoadAllWeaponsRoutine(bool useHD)
    {
        List<string> keys = new List<string>();
        keys.Add("weapons");

        if(useHD)keys.Add("HD");
        else keys.Add("SD");

        Action<GameObject> callback = (GameObject loadedAsset) =>
        {
            Debug.Log($"로드된 에셋 이름 {loadedAsset.name}");
        };
        AsyncOperationHandle<IList<GameObject>> operationHandle 
        = Addressables.LoadAssetsAsync<GameObject>(keys, callback, Addressables.MergeMode.Intersection);

        yield return operationHandle;

        IList<GameObject> loadedWeaponsPrefabs = operationHandle.Result;
    }

    void CreateMonster()
    {
        var operationHandle = Addressables.InstantiateAsync("monster_red");

        operationHandle.Completed += handle =>
        {
            GameObject obj = handle.Result;
            Debug.Log($"몬스터 생성 ! {obj.name}");
        };
    }

    void RefExample()
    {
        AsyncOperationHandle<GameObject> obj = weaponPrefabRef.LoadAssetAsync<GameObject>();

        obj.Completed += (oper) =>
        {
            Instantiate(oper.Result, Vector3.zero, Quaternion.identity);
        };
    }
}
