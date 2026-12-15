using UWB.Control.IO;
using UWB.Control.Models;

namespace UWB.Control.Sequences;

/// <summary>턴테이블 회전 시퀀스(자동 모드 기준). 주기적으로 Update()를 호출한다.</summary>
public sealed class TurntableSequence
{
    private readonly IMachineInputs _inputs;
    private readonly LoadingSequence _loading;
    public TurntableState State { get; private set; } = TurntableState.Idle;
    private const int PositionCount = 6;
    public int Index { get; private set; }   // 확인된 현재 위치 (0~5)
    private const int RotateTimeoutTicks = 30;   // 이 횟수 안에 도착 신호가 없으면 알람
    private int _rotatingTicks;
    public TurntableSequence(IMachineInputs inputs, LoadingSequence loading)
    {
        _inputs = inputs;
        _loading = loading;
    }


    public void Update()
    { 
        switch(State)
        {
            case TurntableState.Idle:
                State = TurntableState.WaitCondition;
                break;

            case TurntableState.WaitCondition:
                if (_loading.State == LoadingBracketState.Complete &&
                    _inputs.DI_BracketPresent(Index) && _inputs.DI_CurtainClear)
                {
                    State = TurntableState.Rotating;
                    _rotatingTicks = 0;
                }
                break;

            case TurntableState.Rotating:
                if (_inputs.DI_IndexInPosition)
                {
                    Index = (Index + 1) % PositionCount;
                    _loading.OnJigArrived(Index);
                    State = TurntableState.WaitCondition;
                }
                else
                {
                    _rotatingTicks += 1;
                    if(_rotatingTicks >= RotateTimeoutTicks)
                        State = TurntableState.Error;
                }
                break;

            case TurntableState.Error:
                break;

        }
    }
}