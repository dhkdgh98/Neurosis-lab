using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using Unity.Collections;

public class ARFeedBlitter : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private ARCameraManager cameraManager;      // ARCameraManager
    [SerializeField] private RenderTexture targetRenderTexture;  // AR_Feed_RT

    private Texture2D _tempTexture;

    void OnDisable()
    {
        if (_tempTexture != null)
        {
            Destroy(_tempTexture);
            _tempTexture = null;
        }
    }

    void Update()
    {
        // 참조 없으면 바로 리턴
        if (cameraManager == null || targetRenderTexture == null)
            return;

        // 최신 카메라 CPU 이미지 가져오기 시도
        if (!cameraManager.TryAcquireLatestCpuImage(out XRCpuImage image))
            return;

        // using 블록으로 자동 Dispose
        using (image)
        {
            // 변환 파라미터 설정
            var conversionParams = new XRCpuImage.ConversionParams
            {
                // 전체 이미지
                inputRect = new RectInt(0, 0, image.width, image.height),

                // RenderTexture 크기에 맞게 리사이즈
                outputDimensions = new Vector2Int(targetRenderTexture.width, targetRenderTexture.height),

                // RGBA32 포맷으로 변환
                outputFormat = TextureFormat.RGBA32,

                // Y축 뒤집기 (셀카 반전 같은 거 조정)
                transformation = XRCpuImage.Transformation.MirrorY
            };

            // 필요한 버퍼 크기 계산
            int size = image.GetConvertedDataSize(conversionParams);

            // NativeArray 버퍼 생성
            var buffer = new NativeArray<byte>(size, Allocator.Temp);

            // CPU 이미지 → RGBA 바이트 배열로 변환
            image.Convert(conversionParams, buffer);

            // Texture2D 없거나 사이즈 안 맞으면 재생성
            if (_tempTexture == null ||
                _tempTexture.width != targetRenderTexture.width ||
                _tempTexture.height != targetRenderTexture.height)
            {
                if (_tempTexture != null)
                    Destroy(_tempTexture);

                _tempTexture = new Texture2D(
                    targetRenderTexture.width,
                    targetRenderTexture.height,
                    TextureFormat.RGBA32,
                    false
                );
            }

            // 변환된 데이터 Texture2D에 집어넣기
            _tempTexture.LoadRawTextureData(buffer);
            _tempTexture.Apply();

            // 버퍼 해제
            buffer.Dispose();

            // Texture2D → RenderTexture 로 Blit
            Graphics.Blit(_tempTexture, targetRenderTexture);
        }
    }
}
