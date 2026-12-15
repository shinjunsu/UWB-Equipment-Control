namespace UWB.Control.IO;

/// <summary>가상 I/O. 설계서의 논리 신호명을 사용한다(PLC 실주소 아님).</summary>
public sealed class VirtualIO : IMachineInputs // io를 상속받는 하위클래스를 만들지 못하게함(sealed)
{
    private readonly bool[] _bracketSensors = new bool[6];
    public bool DI_BracketPresent(int jig)
    { 
        return _bracketSensors[jig];
    }
    public bool DI_CurtainClear { get; private set; } = true;   // 처음에는 작업자가 없는 상태
    public bool DI_LoadingDonePB { get; private set; }

    public bool DI_IndexInPosition { get; private set; }

    // 시뮬레이터가 센서·작업자 역할로 입력을 바꿀 때만 호출한다. 가상환경으로 현재 작동형태를 나타냄
    public void SetBracketPresent(int Jig, bool value)
    {
        _bracketSensors[Jig] = value;
    }
    public void SetCurtainClear(bool value) => DI_CurtainClear = value;
    public void SetLoadingDonePB(bool value) => DI_LoadingDonePB = value;

    public void SetIndexInPosition(bool value) => DI_IndexInPosition= value;
}