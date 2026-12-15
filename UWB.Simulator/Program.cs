using UWB.Control;
using UWB.Control.IO;
using UWB.Control.Sequences;

internal class Program
{
    static void Main(string[] args)
    {
        Equipment machine = new Equipment();
        Console.WriteLine(machine.Name);

        Console.WriteLine();
        Console.WriteLine("[시나리오 A] 정상 투입 후 브라켓 소실");
        var ioA = new VirtualIO();
        var loadingA = new LoadingSequence(ioA);

        Show("0. 초기 상태", ioA, loadingA);

        ioA.SetCurtainClear(false);
        Show("1. 작업자가 손을 넣음", ioA, loadingA);

        ioA.SetBracketPresent(0, true);
        Show("2. 브라켓을 놓음", ioA, loadingA);
        Show("2-1. 손이 아직 안에 있음", ioA, loadingA);

        ioA.SetCurtainClear(true);
        Show("3. 손을 뺌", ioA, loadingA);

        ioA.SetBracketPresent(0, false);
        Show("4. 브라켓이 사라짐", ioA, loadingA);

        Console.WriteLine();

        Console.WriteLine("[시나리오 B] 확인 전에 브라켓을 다시 집어감");
        var ioB = new VirtualIO();
        var loadingB = new LoadingSequence(ioB);

        ioB.SetCurtainClear(false);
        ioB.SetBracketPresent(0, true);
        Show("1. 손이 안에 있고 브라켓 놓음", ioB, loadingB);
        Show("1-1. 한 번 더 Update", ioB, loadingB);

        ioB.SetBracketPresent(0, false);
        Show("2. 브라켓을 다시 집어감", ioB, loadingB);

        Console.WriteLine();

        Console.WriteLine("[시나리오 C] 정상 회전");
        var ioC = new VirtualIO();
        var loadingC = new LoadingSequence(ioC);
        var turnC = new TurntableSequence(ioC, loadingC);

        ioC.SetIndexInPosition(true);   // 시작 시 인덱스 위치에 있음
        ShowT("0. 초기 상태", ioC, loadingC, turnC);

        ioC.SetBracketPresent(0, true);
        ShowT("1. 브라켓을 놓음", ioC, loadingC, turnC);
        ShowT("2. 투입 확인", ioC, loadingC, turnC);

        ioC.SetIndexInPosition(false);   // 테이블이 움직이기 시작, 브라켓은 0번 지그에 실려 같이 감
        ShowT("3. 회전 중", ioC, loadingC, turnC);

        ioC.SetIndexInPosition(true);   // 1번 지그(빈 지그)가 로딩 위치에 도착
        ShowT("4. 위치 도달", ioC, loadingC, turnC);

        Console.WriteLine();

        Console.WriteLine("[시나리오 D] 회전 조건 불충족 후 충족");
        var ioD = new VirtualIO();
        var loadingD = new LoadingSequence(ioD);
        var turnD = new TurntableSequence(ioD, loadingD);

        ioD.SetIndexInPosition(true);
        ioD.SetCurtainClear(false);
        ioD.SetBracketPresent(0, true);
        ShowT("1. 손이 안에 있고 브라켓 놓음", ioD, loadingD, turnD);
        ShowT("1-1. 한 번 더 Update", ioD, loadingD, turnD);

        ioD.SetCurtainClear(true);
        ShowT("2. 손을 뺌", ioD, loadingD, turnD);

        Console.WriteLine();

        Console.WriteLine("[시나리오 E] 위치 미도달");
        var ioE = new VirtualIO();
        var loadingE = new LoadingSequence(ioE);
        var turnE = new TurntableSequence(ioE, loadingE);

        ioE.SetIndexInPosition(true);
        ioE.SetBracketPresent(0, true);
        ShowT("1. 브라켓을 놓음", ioE, loadingE, turnE);
        ShowT("2. 투입 확인", ioE, loadingE, turnE);

        ioE.SetIndexInPosition(false);   // 움직이기 시작, 이후 도착 신호가 안 옴
        ShowT("3. 회전 1회째", ioE, loadingE, turnE);

        for (int i = 2; i < 29; i++)
            Step(loadingE, turnE);
        ShowT("4. 회전 29회째", ioE, loadingE, turnE);
        ShowT("5. 회전 30회째", ioE, loadingE, turnE);

        ioE.SetIndexInPosition(true);   // 알람 후 신호가 뒤늦게 들어옴
        ShowT("6. 알람 중 도착 신호", ioE, loadingE, turnE);

        Console.WriteLine();

        Console.WriteLine("[시나리오 F] 연속 2회 투입·회전");
        var ioF = new VirtualIO();
        var loadingF = new LoadingSequence(ioF);
        var turnF = new TurntableSequence(ioF, loadingF);

        ioF.SetIndexInPosition(true);
        ShowT("0. 초기 상태", ioF, loadingF, turnF);

        ioF.SetBracketPresent(0, true);
        ShowT("1. 0번 지그에 브라켓 놓음", ioF, loadingF, turnF);
        ShowT("2. 투입 확인", ioF, loadingF, turnF);

        ioF.SetIndexInPosition(false);
        ShowT("3. 회전 중", ioF, loadingF, turnF);

        ioF.SetIndexInPosition(true);
        ShowT("4. 1번 지그 도착", ioF, loadingF, turnF);
        ShowT("4-1. 한 번 더 Update(재회전 없어야 함)", ioF, loadingF, turnF);

        ioF.SetBracketPresent(1, true);
        ShowT("5. 1번 지그에 브라켓 놓음", ioF, loadingF, turnF);
        ShowT("6. 투입 확인", ioF, loadingF, turnF);

        ioF.SetIndexInPosition(false);
        ShowT("7. 회전 중", ioF, loadingF, turnF);

        ioF.SetIndexInPosition(true);
        ShowT("8. 2번 지그 도착", ioF, loadingF, turnF);

        Console.WriteLine();

        Console.WriteLine("[시나리오 G] 도착한 지그에 브라켓이 남아 있음(배출 실패)");
        var ioG = new VirtualIO();
        var loadingG = new LoadingSequence(ioG);
        var turnG = new TurntableSequence(ioG, loadingG);

        ioG.SetIndexInPosition(true);
        ioG.SetBracketPresent(1, true);   // 1번 지그에 배출 안 된 브라켓이 남아 있다고 가정
        ioG.SetBracketPresent(0, true);
        ShowT("1. 0번 지그에 브라켓 놓음", ioG, loadingG, turnG);
        ShowT("2. 투입 확인", ioG, loadingG, turnG);

        ioG.SetIndexInPosition(false);
        ShowT("3. 회전 중", ioG, loadingG, turnG);

        ioG.SetIndexInPosition(true);
        ShowT("4. 1번 지그 도착", ioG, loadingG, turnG);
        ShowT("4-1. 한 번 더 Update(회전 안 해야 함)", ioG, loadingG, turnG);
    }

    // Update()를 한 번 호출하고 입력값과 상태를 출력한다.
    static void Show(string label, VirtualIO io, LoadingSequence seq)
    {
        seq.Update();
        Console.WriteLine($"{label,-30} Bracket={io.DI_BracketPresent(seq.CurrentJig),-5} CurtainClear={io.DI_CurtainClear,-5} → {seq.State}");
    }

    // 스테이션을 먼저 갱신하고, 턴테이블은 그 결과를 보고 판단한다.
    static void Step(LoadingSequence loading, TurntableSequence turn)
    {
        loading.Update();
        turn.Update();
    }

    static void ShowT(string label, VirtualIO io, LoadingSequence loading, TurntableSequence turn)
    {
        Step(loading, turn);
        Console.WriteLine($"{label,-36} Jig={loading.CurrentJig} Bracket={io.DI_BracketPresent(loading.CurrentJig),-5} Loading={loading.State,-12} Curtain={io.DI_CurtainClear,-5} InPos={io.DI_IndexInPosition,-5} → Turntable={turn.State,-14} Index={turn.Index}");
    }
}