namespace UWB.Control.Models
{
    public enum TurntableState
    {
      Idle,             // 턴테이블 회전 대기 상태 (원점 상태)
      WaitCondition,    // 턴테이블 회전 조건 허가 대기 상태
      Rotating,        // 턴테이블 회전 중
      Error             // 에러발생

    }
}
