using UWB.Control.IO;
using UWB.Control.Models;

namespace UWB.Control.Sequences;

/// <summary>투입 공정 시퀀스(자동 모드 기준). 주기적으로 Update()를 호출한다.</summary>
public sealed class LoadingSequence
{
    private readonly IMachineInputs _inputs;

    public int CurrentJig { get; private set; }
    public LoadingBracketState State { get; private set; } = LoadingBracketState.WaitBracket;
    public LoadingSequence(IMachineInputs inputs) => _inputs = inputs;

    public void Update()
    {
        switch (State)
        {
            case LoadingBracketState.WaitBracket:
                if (_inputs.DI_BracketPresent(CurrentJig))
                    State = LoadingBracketState.WaitConfirm;
                break;

            case LoadingBracketState.WaitConfirm:
                if (!_inputs.DI_BracketPresent(CurrentJig))
                    State = LoadingBracketState.WaitBracket;      // 브라켓이 빠지면 알람 없이 대기로 복귀
                else if (_inputs.DI_CurtainClear)
                    State = LoadingBracketState.Complete;         // 작업자가 밖으로 나감
                break;

            case LoadingBracketState.Complete:
                if (!_inputs.DI_BracketPresent(CurrentJig))
                    State = LoadingBracketState.Error;      // 브라켓이 이탈하면 알람 
                break;

            case LoadingBracketState.Error:
                break;
        } 
    }
        public void OnJigArrived(int jig)
        {
            CurrentJig = jig;
                if (_inputs.DI_BracketPresent(CurrentJig) == false)
                    State = LoadingBracketState.WaitBracket;   // 빈 지그 도착
                else
                    State = LoadingBracketState.Error;         // 배출 안 된 브라켓이 남아 있음
        }
    
}