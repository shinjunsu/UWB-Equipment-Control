using UWB.Control.IO;
using UWB.Control.Models;

namespace UWB.Control.Sequences;

/// <summary>투입 공정 시퀀스(자동 모드 기준). 주기적으로 Update()를 호출한다.</summary>
public sealed class LoadingSequence
{
    private readonly IMachineInputs _inputs;

    public LoadingState State { get; private set; } = LoadingState.WaitBracket;

    public LoadingSequence(IMachineInputs inputs) => _inputs = inputs;

    public void Update()
    {
        switch (State)
        {
            case LoadingState.WaitBracket:
                if (_inputs.DI_BracketPresent)
                    State = LoadingState.WaitConfirm;
                break;

            case LoadingState.WaitConfirm:
                if (!_inputs.DI_BracketPresent)
                    State = LoadingState.WaitBracket;      // 브라켓이 빠지면 알람 없이 대기로 복귀
                else if (_inputs.DI_CurtainClear)
                    State = LoadingState.Complete;         // 작업자가 밖으로 나감
                break;

            case LoadingState.Complete:
                if (!_inputs.DI_BracketPresent)
                    State = LoadingState.Error;      // 브라켓이 사라지면 완료 해제
                break;

            case LoadingState.Error:
                break;
        }
    }
}