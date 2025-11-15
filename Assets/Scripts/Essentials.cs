
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.AddressableAssets.ResourceLocators;
using UnityEngine.ResourceManagement.AsyncOperations;

public class Essentials : MonoBehaviour
{
    // 에셋 사전 다운로드
    public IEnumerator PreDownloadEssentialAssetsRoutine()
    {
        // 필수 어드레서블 에셋에 태그된 레이블
        string essentialAssetLable = "essential";

        // 해당 키에 대응하는 에셋과 의존성에 대한 다운로드 크기 가져오기
        AsyncOperationHandle<long> getDownloadSizeOperation
            = Addressables.GetDownloadSizeAsync(essentialAssetLable);
        
        yield return getDownloadSizeOperation;

        long downloadSize = getDownloadSizeOperation.Result;

        // 다운로드 크기를 가져왔으니 사용되지 않는 오퍼레이션 핸들 릴리즈
        Addressables.Release(getDownloadSizeOperation);

        if (downloadSize > 0)
        {
            Debug.Log($"필수 에셋 다운로드 크기 {downloadSize}");
            AsyncOperationHandle downloadDependenciesHandle
                = Addressables.DownloadDependenciesAsync(essentialAssetLable);

            // 다운로드 중 정보 표시
            while (!downloadDependenciesHandle.IsDone)
            {
                DownloadStatus downloadStatus = downloadDependenciesHandle.GetDownloadStatus();
                Debug.Log($"다운로드 할 전체 크기 : {downloadStatus.TotalBytes}");
                Debug.Log($"현재 다운로드 된 크기 : {downloadStatus.DownloadedBytes}");
                Debug.Log($"진행도 : {downloadStatus.Percent}");
                yield return null;
            }

            Addressables.Release(downloadDependenciesHandle);
            Debug.Log("다운로드 끝");
        }
    }

    // 카탈로그 업데이트
    public IEnumerator UpdateCatalog()
    {
        // 원래는 오퍼레이션 핸들이 자동적으로 해지되는데 옵션을 넣어서 자동 해제되지 않도록 할 수도 있다
        // 단, 이후 UpdateCatalogs()나 LoadContentCatalogAsync()가 제대로 작동하지 않을수 있다
        AsyncOperationHandle<List<IResourceLocator>> updateHandle
            = Addressables.UpdateCatalogs(autoReleaseHandle:false);
        
        yield return updateHandle;

        Addressables.Release(updateHandle);
    }

    // 카탈로그 추가
    // 현재 프로젝트와 호환되는 다른 프로젝트에서 어드레서블 콘텐츠와 원격 카탈로그를 빌드했고
    // 해당 콘텐츠를 현재 프로젝트 앱에서 다운로드 하는 경우
    public IEnumerator LoadAdditionalCatalog()
    {
        AsyncOperationHandle<IResourceLocator> loadHandle = 
            Addressables.LoadContentCatalogAsync("https://cdn-rul.com/new_dlc_catalog", false);
        
        yield return loadHandle;

        IResourceLocator resourceLocator = loadHandle.Result;

        Debug.Log($"추가로 사용할 수 있게 된 키들 : {string.Join(",", resourceLocator.Keys)}");
        Addressables.Release(loadHandle);
    }

    // 추가 원격 카탈로그 다운로드 + 추가된 키에 대한 모든 콘텐츠를 미리 다운로드
    public IEnumerator LoadAdditionalContents()
    {
        AsyncOperationHandle<IResourceLocator> loadHandle
            = Addressables.LoadContentCatalogAsync("https://cdn-rul.com/new_dlc_catalog");
        yield return loadHandle;

        IResourceLocator locator = loadHandle.Result;
        Debug.Log($"추가로 사용할 수 있게 된 키들 : {string.Join(",", locator.Keys)}");

        AsyncOperationHandle<long> downloadOper = 
            Addressables.GetDownloadSizeAsync(locator.Keys);
        
        yield return downloadOper;

        Debug.Log($"추가 다운로드 콘텐츠 크기 : {downloadOper.Result}");

        yield return Addressables.DownloadDependenciesAsync(locator.Keys, true);

        Addressables.Release(downloadOper);
        Addressables.Release(loadHandle);
    }
}