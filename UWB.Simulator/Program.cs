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

        ioA.SetBracketPresent(true);
        Show("2. 브라켓을 놓음", ioA, loadingA);
        Show("2-1. 손이 아직 안에 있음", ioA, loadingA);

        ioA.SetCurtainClear(true);
        Show("3. 손을 뺌", ioA, loadingA);

        ioA.SetBracketPresent(false);
        Show("4. 브라켓이 사라짐", ioA, loadingA);

        Console.WriteLine();

        Console.WriteLine("[시나리오 B] 확인 전에 브라켓을 다시 집어감");
        var ioB = new VirtualIO();
        var loadingB = new LoadingSequence(ioB);

        ioB.SetCurtainClear(false);
        ioB.SetBracketPresent(true);
        Show("1. 손이 안에 있고 브라켓 놓음", ioB, loadingB);
        Show("1-1. 한 번 더 Update", ioB, loadingB);

        ioB.SetBracketPresent(false);
        Show("2. 브라켓을 다시 집어감", ioB, loadingB);
    }

    // Update()를 한 번 호출하고 입력값과 상태를 출력한다.
    static void Show(string label, VirtualIO io, LoadingSequence seq)
    {
        seq.Update();
        Console.WriteLine($"{label,-30} Bracket={io.DI_BracketPresent,-5} CurtainClear={io.DI_CurtainClear,-5} → {seq.State}");
    }
}