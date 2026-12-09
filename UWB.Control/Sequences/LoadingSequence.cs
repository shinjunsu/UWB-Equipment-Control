using UWB.Control.IO;
using UWB.Control.Models;

namespace UWB.Control.Sequences;

/// <summary>투입 공정 시퀀스(자동 모드 기준). 주기적으로 Update()를 호출한다.</summary>
public sealed class LoadingSequence
{
    private readonly IMachineInputs _inputs;

    public LoadingBracketState State { get; private set; } = LoadingBracketState.WaitBracket;

    public LoadingSequence(IMachineInputs inputs) => _inputs = inputs;

    public void Update()
    {
        switch (State)
        {
            case LoadingBracketState.WaitBracket:
                if (_inputs.DI_BracketPresent)
                    State = LoadingBracketState.WaitConfirm;
                break;

            case LoadingBracketState.WaitConfirm:
                if (!_inputs.DI_BracketPresent)
                    State = LoadingBracketState.WaitBracket;      // 브라켓이 빠지면 알람 없이 대기로 복귀
                else if (_inputs.DI_CurtainClear)
                    State = LoadingBracketState.Complete;         // 작업자가 밖으로 나감
                break;

            case LoadingBracketState.Complete:
                if (!_inputs.DI_BracketPresent)
                    State = LoadingBracketState.Error;      // 브라켓이 이탈하면 알람 발생(타이머 설정)
                break;

            case LoadingBracketState.Error:
                break;
        }
    }
}