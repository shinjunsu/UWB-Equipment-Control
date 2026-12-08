namespace UWB.Control.Models;

/// <summary>투입(Loading) 공정의 상태.</summary>
public enum LoadingBracketState
{
    WaitBracket,   // 브라켓 투입 대기 (정상 대기, 알람 아님)
    WaitConfirm,   // 브라켓 감지됨, 작업자가 스테이션 밖으로 나가기를 대기
    Complete,      // 투입 완료
    Error          // 완료 후 브라켓 소실 등 예상 밖 상태
}