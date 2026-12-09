using UWB.Control.IO;
using UWB.Control.Models;

namespace UWB.Control.Sequences;

/// <summary>턴테이블 회전 시퀀스(자동 모드 기준). 주기적으로 Update()를 호출한다.</summary>
public sealed class TurntableSequence
{
    private readonly IMachineInputs _inputs;

    public TurntableState State { get; private set; } = TurntableState.Idle;

    public TurntableSequence(IMachineInputs inputs) => _inputs = inputs;

    public void Update()
    {
      
        
    }
}