namespace UWB.Control.IO;

/// <summary>가상 I/O. 설계서의 논리 신호명을 사용한다(PLC 실주소 아님).</summary>
public sealed class VirtualIO : IMachineInputs
{
    public bool BracketPresent { get; private set; }
    public bool CurtainClear { get; private set; } = true;   // 처음에는 작업자가 없는 상태
    public bool LoadingDonePB { get; private set; }

    // 시뮬레이터가 센서·작업자 역할로 입력을 바꿀 때만 호출한다.
    public void SetBracketPresent(bool value) => BracketPresent = value;
    public void SetCurtainClear(bool value) => CurtainClear = value;
    public void SetLoadingDonePB(bool value) => LoadingDonePB = value;
}