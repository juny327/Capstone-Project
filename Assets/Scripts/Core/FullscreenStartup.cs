using UnityEngine;

/// <summary>
/// 실행 파일을 켤 때마다 모니터 원래 해상도의 전체 화면(테두리 없는 전체 화면 창)으로 시작한다 (2026-12-01).
/// Unity 실행 파일은 마지막 화면 모드 · 해상도를 레지스트리에 기억했다가 다음 실행에 그대로 쓰므로,
/// 빌드 설정(Fullscreen Window)만 바꾸면 예전에 창 모드로 돌린 PC 에서는 계속 창으로 뜬다 — 그래서 시작할 때 한 번 정한다.
/// 실행 중 Alt + Enter 로 창 모드 전환은 그대로 된다. 편집기 · 배치 모드는 건드리지 않는다.
/// </summary>
static class FullscreenStartup
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Apply()
    {
        if (Application.isEditor || Application.isBatchMode) return;

        int width = Display.main.systemWidth;
        int height = Display.main.systemHeight;
        if (width <= 0 || height <= 0) return;

        if (Screen.fullScreenMode == FullScreenMode.FullScreenWindow && Screen.width == width && Screen.height == height) return;
        Screen.SetResolution(width, height, FullScreenMode.FullScreenWindow);
    }
}
