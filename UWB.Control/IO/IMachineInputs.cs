namespace UWB.Control.IO;

/// <summary>제어 로직이 읽는 입력 신호. 읽기 전용이다.</summary>
public interface IMachineInputs
{
    bool DI_BracketPresent(int Jig);  // 지그(인덱스)별 브라켓 감지
    bool DI_CurtainClear { get; }     // 안전커튼 정상(감지물 없음)
    bool DI_LoadingDonePB { get; }    // 투입완료 버튼 (수동 모드에서 사용, 이후 단계)

    bool DI_IndexInPosition { get; }  // 인덱스 위치 도달 신호

}